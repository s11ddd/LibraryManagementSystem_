using System;

namespace LibraryManagementSystem.Models
{
    internal sealed class Loan
    {
        internal int Id { get; set; }
        internal string Card { get; set; }
        internal string Title { get; set; }
        internal string Accession { get; set; }
        internal string Shelf { get; set; }
        internal DateTime Today { get; set; }
        internal DateTime Due { get; set; }
        internal DateTime Proposed { get; set; }
        internal int Renewals { get; set; }
        internal string Restriction { get; set; }
        internal decimal Fine { get; set; }
    }
}
