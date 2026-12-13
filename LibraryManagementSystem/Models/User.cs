using System;

namespace LibraryManagementSystem.Models
{
    internal sealed class LibraryException : Exception
    {
        internal LibraryException(string message, Exception inner = null) : base(message, inner) { }
    }

    internal sealed class User
    {
        internal int Id { get; }
        internal string Role { get; }
        internal int MemberId { get; }
        internal bool Temporary { get; }

        internal User(int id, string role, int memberId, bool temporary)
        {
            Id = id;
            Role = role;
            MemberId = memberId;
            Temporary = temporary;
        }
    }
}
