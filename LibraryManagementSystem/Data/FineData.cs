using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        internal List<FineCharge> Charges(int member) =>
            Query(@"SELECT b.*,card_number FROM Balances b JOIN Member USING(member_id)
                WHERE (@p0=0 OR member_id=@p0) AND balance>0 ORDER BY assessed_at", member)
            .AsEnumerable().Select(r => new FineCharge
            {
                Id = (int)r["charge_id"],
                MemberId = (string)r["card_number"],
                Description = r["charge_type"] + " · " + r["accession_number"],
                Assessed = ((DateTime)r["assessed_at"]).ToString("yyyy-MM-dd"),
                Balance = Convert.ToDecimal(r["balance"])
            }).ToList();

        internal decimal Balance(int id)
        {
            One("SELECT charge_id FROM Charge WHERE charge_id=@p0 FOR UPDATE", id);
            return Convert.ToDecimal(One("SELECT balance FROM Balances WHERE charge_id=@p0", id)[0]);
        }

        internal int Pay(int id, decimal amount, string method, string receipt, int user) =>
            Execute("INSERT INTO Payment(charge_id,amount,method,receipt_number,received_by) VALUES(@p0,@p1,@p2,@p3,@p4)", id, amount, method, receipt, user);

        internal int Adjust(int id, decimal amount, string reason, int user) =>
            Execute("INSERT INTO Adjustment(charge_id,amount_delta,reason,approved_by) VALUES(@p0,@p1,@p2,@p3)", id, -amount, reason, user);
    }
}
