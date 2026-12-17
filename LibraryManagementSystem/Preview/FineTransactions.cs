using System;
using System.Linq;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    internal sealed partial class FineService
    {
        // Reject changes to a balance the cashier already reviewed.
        private static FineCharge[] ReviewedCharges(Repository db, string card, FineCharge[] reviewed)
        {
            var current = db.Charges(0).Where(c => c.MemberId == card).OrderBy(c => c.Id).ToArray();
            Require(current.Length > 0 && current.Select(c => new { c.Id, c.Balance })
                .SequenceEqual(reviewed.OrderBy(c => c.Id).Select(c => new { c.Id, c.Balance })),
                "The balance changed. Look up the member again before continuing.");
            return current;
        }

        // Record one cash receipt for the reviewed charges.
        internal string Settle(string card, FineCharge[] reviewed, decimal received) => Run((db,user) =>
        {
            var items = ReviewedCharges(db, card, reviewed);
            decimal due = items.Sum(c => c.Balance);
            Require(received >= due && decimal.Round(received, 2) == received,
                "Collect the full balance in cash.");
            string code = "P-" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpperInvariant();
            db.SettleCash(items,received,code,user.Id);
            return code;
        });

        internal void AdjustTotal(string card, FineCharge[] reviewed, decimal total, string reason) => Run((db,user) =>
        {
            var items = ReviewedCharges(db, card, reviewed);
            decimal difference = total - items.Sum(c => c.Balance);
            Require(total >= 0 && total == decimal.Truncate(total) && difference != 0, "Enter a different total in whole pesos.");
            Require(ValidReason(reason), "Enter a reason using letters and spaces.");
            db.AdjustTotal(items, difference, reason.Trim(), user.Id);
            return true;
        }, Access.Admin);

        internal static bool ValidReason(string reason) => !string.IsNullOrWhiteSpace(reason)
            && reason.All(c => char.IsLetter(c) || c == ' ');
    }
}
