using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Services
{
    internal sealed class AdministrationService : LibraryService
    {
        internal AdministrationService(IStore store, IAuthenticationService auth) : base(store, auth) { }

        internal DataTable Accounts() => Run((db, u) => db.Accounts(), Access.Admin);
        internal DataTable Policy(string type) => Run((db, u) => db.Policy(type), Access.Admin);

        internal void SavePolicy(string type, string[] v)
        {
            if (string.IsNullOrWhiteSpace(type) || !int.TryParse(v[0], out int max) || max < 0 ||
                !int.TryParse(v[1], out int days) || days < 1 || days > 3650 ||
                !int.TryParse(v[2], out int renew) || renew < 0 ||
                !decimal.TryParse(v[3], out decimal rate) || rate < 0 ||
                !decimal.TryParse(v[4], out decimal cap) || cap < 0 ||
                !decimal.TryParse(v[6], out decimal limit) || limit < 0 ||
                !new[] { "yes", "no" }.Contains(v[5].ToLowerInvariant()))
                throw new LibraryException("Check borrowing limits and enter Yes or No for reservation privilege.");
            Run((db, u) => db.SavePolicy(type, max, days, renew, rate, cap, v[5].ToLowerInvariant() == "yes", limit), Access.Admin);
        }

        internal void SaveAccount(int id, string name, string role, string status, string password = null)
        {
            Require(name.Length > 0 && (role == "Library Staff" || role == "Librarian" || (id > 0 && role == "Library Member")),
                "Enter a login and role (Library Staff or Librarian).");
            Require(status == "Active" || status == "Inactive", "Enter Active or Inactive.");
            string hash = id == 0 ? AuthenticationService.Hash(password) : null;
            Run((db, u) =>
            {
                Require(u.Id != id, "You cannot edit your own account.");
                return id == 0 ? db.CreateAccount(name, hash, role, status == "Active") : db.UpdateAccount(id, name, role, status == "Active");
            }, Access.Admin);
        }
    }
}
