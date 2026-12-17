using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Services
{
    // SRP - Validate payments and fine adjustments.
    internal sealed partial class FineService : LibraryService
    {
        internal FineService(IStore store, IUserSession auth) : base(store, auth) { }

        internal List<FineCharge> Charges() => Run((db, u) => db.Charges(u.MemberId), Access.Everyone);

        private static void ValidateAmount(decimal amount, decimal balance)
        {
            Require(amount > 0 && decimal.Round(amount, 2) == amount && amount <= balance,
                "Enter an amount above zero and no more than the current balance.");
        }

        internal string Pay(int id, decimal amount, string method) => Run((db, u) =>
        {
            Require(!string.IsNullOrWhiteSpace(method) && method.Length <= 12, "Enter a payment method of up to 12 characters.");
            ValidateAmount(amount, db.Balance(id));
            var receipt = "P-" + Guid.NewGuid().ToString("N").Substring(0, 16).ToUpperInvariant();
            db.Pay(id, amount, method, receipt, u.Id);
            return receipt;
        });

        internal void Waive(int id, decimal amount, string reason) => Run((db, u) =>
        {
            Require(!string.IsNullOrWhiteSpace(reason), "Provide a reason for the waiver.");
            ValidateAmount(amount, db.Balance(id));
            return db.Adjust(id, amount, reason, u.Id);
        }, Access.Admin);
    }
}
