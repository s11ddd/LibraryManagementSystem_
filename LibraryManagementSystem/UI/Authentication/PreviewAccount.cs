using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace LibraryManagementSystem.UI.Authentication
{
    // Session-only accounts for the UI preview until the database service is connected.
    internal sealed class PreviewAccount
    {
        internal const string Member = "Library Member";
        internal const string Staff = "Library Staff";
        internal const string Librarian = "Librarian";
        internal static readonly string[] Roles = { Member, Staff, Librarian };
        private static readonly List<PreviewAccount> accounts = new List<PreviewAccount>();
        private byte[] salt, hash;
        internal string Username { get; set; }
        internal string Role { get; set; }
        internal string Status { get; private set; }
        internal bool RequiresChange { get; private set; }
        internal static IEnumerable<PreviewAccount> Created => accounts.Skip(3);

        static PreviewAccount()
        {
            Create("member@library.test", Member, "Library123!");
            Create("staff@library.test", Staff, "Library123!").RequiresChange = false;
            Create("librarian@library.test", Librarian, "Library123!").RequiresChange = false;
        }

        internal static PreviewAccount Find(string username) =>
            accounts.FirstOrDefault(a => string.Equals(a.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));

        internal static PreviewAccount Create(string username, string role, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || Find(username) != null || !Roles.Contains(role))
                throw new ArgumentException("Enter a unique username and select a role.");
            var account = new PreviewAccount { Username = username.Trim(), Role = role, Status = "Active" };
            account.SetPassword(password);
            account.RequiresChange = true;
            accounts.Add(account);
            return account;
        }

        internal static string GeneratePassword()
        {
            var bytes = new byte[12];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes).Replace('+', '-').Replace('/', '_');
        }

        private byte[] Derive(string password)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
                return kdf.GetBytes(32);
        }

        internal bool Matches(string value) => hash.SequenceEqual(Derive(value));

        internal void SetPassword(string value)
        {
            salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            hash = Derive(value);
            RequiresChange = false;
        }
    }
}
