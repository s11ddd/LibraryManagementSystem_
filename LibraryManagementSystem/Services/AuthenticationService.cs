using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Services
{
    internal interface IAuthenticationService
    {
        User Current { get; }
        User Login(string email, string password);
        void ChangePassword(string password);
        void Logout();
    }

    internal sealed class AuthenticationService : IAuthenticationService
    {
        private readonly IStore store;
        private string previous;
        public User Current { get; private set; }

        internal AuthenticationService(IStore store) { this.store = store; }

        internal static string Generate()
        {
            var bytes = new byte[12];
            using (var random = System.Security.Cryptography.RandomNumberGenerator.Create()) random.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        internal static string Hash(string password, byte[] salt = null)
        {
            if (password.Length < 10 || string.IsNullOrWhiteSpace(password))
                throw new LibraryException("Use at least 10 characters for the password.");
            if (salt == null)
            {
                salt = new byte[16];
                using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create()) rng.GetBytes(salt);
            }
            using (var key = new System.Security.Cryptography.Rfc2898DeriveBytes(password, salt, 600000, System.Security.Cryptography.HashAlgorithmName.SHA256))
                return Convert.ToBase64String(salt.Concat(key.GetBytes(32)).ToArray());
        }

        private static bool Verify(string password, string hash)
        {
            if (password.Length < 10 || string.IsNullOrWhiteSpace(password)) return false;
            byte[] expected = Convert.FromBase64String(hash);
            var actual = Convert.FromBase64String(Hash(password, expected.Take(16).ToArray()));
            int difference = expected.Length ^ actual.Length;
            for (int i = 0; i < Math.Min(actual.Length, expected.Length); i++) difference |= expected[i] ^ actual[i];
            return difference == 0;
        }

        public User Login(string email, string password)
        {
            Logout();
            var row = store.Run(db => db.Login(email.Trim()));
            if (row == null || !Verify(password, (string)row["password_hash"])) return null;
            previous = Convert.ToBoolean(row["must_change"]) ? (string)row["password_hash"] : null;
            return Current = new User((int)row["account_id"], row["role"].ToString(),
                row.IsNull("member_id") ? 0 : (int)row["member_id"], Convert.ToBoolean(row["must_change"]));
        }

        public void ChangePassword(string password)
        {
            var user = Current;
            if (user == null || !user.Temporary || Verify(password, previous))
                throw new LibraryException("Choose a different password.");
            string hash = Hash(password);
            store.Run(db => { db.ChangePassword(user.Id, hash, previous); return true; });
            Current = new User(user.Id, user.Role, user.MemberId, false);
            previous = null;
        }

        public void Logout() { Current = null; previous = null; }
    }
}
