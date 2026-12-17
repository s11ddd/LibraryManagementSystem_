using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    internal sealed partial class CirculationService
    {
        internal sealed class Terms
        {
            internal int Count, Limit, Days, Renewals;
            internal string Blocked;
            internal DateTime Today;
        }

        internal Terms TermsFor(string card, bool checkout) => Run((db,user) =>
        {
            var m=db.Borrower(card);
            var terms=new Terms {
                Count=(int)m["borrowed"], Limit=(int)m["max_loans"], Days=(int)m["loan_days"],
                Renewals=(int)m["max_renewals"], Today=(DateTime)m["today"]
            };
            try { Eligible(m,checkout); }
            catch (LibraryException ex) { terms.Blocked=ex.Message; }
            return terms;
        });

        // PreviewStore commits the whole request only after every selected copy passes.
        // Validate and issue every copy in one transaction.
        internal List<Loan> IssueCart(string card, string[] accessions, DateTime due) => Run((db,user) =>
        {
            Require(accessions.Length>0,"Add a book first.");
            var loans=new List<Loan>();
            foreach (var accession in accessions)
            {
                var m=db.Borrower(card);
                Eligible(m,true);
                var copy=db.Copy(accession);
                Require(copy.IsNull("archived_at") && !(bool)copy["reference_only"] &&
                    copy.IsNull("loan_id") && (string)copy["condition"]=="Available" &&
                    db.Pickup((int)copy["copy_id"],null)==null,accession+" is no longer available.");
                var today=(DateTime)m["today"];
                Require(due==today.AddDays((int)m["loan_days"]),"The due date changed. Refresh the borrower.");
                loans.Add(new Loan { Id=db.Issue(m,copy,due,user.Id,null), Card=card, Title=(string)copy["title"],
                    Accession=accession, Shelf=(string)copy["shelf"], Due=due, Proposed=due.AddDays((int)m["loan_days"]), Today=today });
            }
            return loans;
        });

        internal List<FineCharge> ProcessLoans(string card, Loan[] selected, bool renew) => Run((db,user) =>
        {
            Require(selected.Length>0 && selected.All(l=>l.Card==card),"Select this member’s loans.");
            var person=db.Borrower(card);
            if (renew) Eligible(person,false);
            var charges=new List<FineCharge>();
            foreach (var item in selected)
            {
                var loan=Recheck(db,item);
                if (renew)
                {
                    Require(loan.Restriction==null,loan.Restriction);
                    db.Renew(loan.Id,user.Id,loan.Proposed);
                }
                else
                {
                    int id=db.Receive(loan.Id,user.Id,loan.Fine);
                    if (id!=0) charges.Add(new FineCharge { Id=id,MemberId=card,Balance=loan.Fine,
                        Description="Overdue · "+loan.Accession,Assessed=MemberService.Date(loan.Today) });
                }
            }
            return charges;
        });
    }
}
