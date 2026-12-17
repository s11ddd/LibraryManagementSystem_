using System;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    internal sealed partial class CatalogService
    {
        internal int SaveCatalogEntry(CatalogTitle entry, int quantity) => Run((db,user) =>
        {
            ValidateTitle(entry);
            Require(quantity >= (entry.Id == 0 ? 1 : 0), "Add at least one copy for a new title.");
            if (entry.Id != 0)
            {
                Require(db.LockTitle(entry.Id).IsNull("archived_at"), "Restore this title first.");
                Require(entry.Circulation != "Reference" || !db.InUse(entry.Id), "Resolve loans and reservations first.");
            }
            int id = db.SaveTitle(entry);
            db.AddPendingCopies(id, quantity);
            return id;
        });

        internal void WithdrawCopies(int id, int[] copies, string reason) => Run((db,user) =>
        {
            Require(copies.Length > 0 && !string.IsNullOrWhiteSpace(reason), "Select copies and enter a reason.");
            Require(db.LockTitle(id).IsNull("archived_at"), "Restore this title first.");
            db.WithdrawCopies(id, copies, reason);
            return true;
        });
    }
}

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        internal void AddPendingCopies(int id, int quantity)
        {
            if (quantity == 0) return;
            if (Title(id).Archived) throw new LibraryException("Restore the title before adding copies.");
            var title = Title(id);
            int nextId = Copies.Select(c => c.CopyId).DefaultIfEmpty().Max();
            int last = Copies.Select(c => c.Accession.StartsWith("ACC-", StringComparison.OrdinalIgnoreCase)
                && int.TryParse(c.Accession.Substring(4), out int n) ? n : 0).DefaultIfEmpty().Max();
            if (quantity > 9999 || last > int.MaxValue - quantity)
                throw new LibraryException("Add up to 9,999 copies at a time.");
            for (int i = 0; i < quantity; i++)
            {
                string accession="ACC-" + (++last).ToString("00000");
                nextId=connection==null?checked(nextId+1):InsertCopy(id,accession,"","Pending verification");
                title.Copies.Add(new CatalogCopy { CopyId = nextId, Accession = accession,
                    Shelf = "", Status = "Pending verification" });
                data.Tables["stock"].Rows.Add(nextId, DateTime.Now, null);
            }
        }

        internal void WithdrawCopies(int id, int[] ids, string reason)
        {
            var title = Title(id);
            foreach (int number in ids)
            {
                var copy = title.Copies.SingleOrDefault(c => c.CopyId == number);
                if (copy == null || copy.Status == "Withdrawn" || CurrentLoan(number) != null || HeldCopy(number) != null)
                    throw new LibraryException("This copy cannot be withdrawn. Refresh the catalog.");
                if(connection!=null)Execute(@"UPDATE BookCopy SET withdrawn_at=NOW(),withdrawal_reason=@p1
                    WHERE copy_id=@p0",number,reason.Trim());
                copy.Status = "Withdrawn";
                Find("stock",number)["withdrawal_reason"] = reason.Trim();
            }
        }
    }
}
