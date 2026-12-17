using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public sealed class MemberDetails
    {
        internal int Id { get; set; }
        public string MemberId { get; set; }
        public string CardNumber { get; set; }
        public string FullName { get; set; }
        public string MemberType { get; set; }
        public string Status { get; set; }
        public string Email { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public string Registered { get; set; }
        public string Expires { get; set; }
        public string Standing { get; set; }
        internal decimal Outstanding { get; set; }
        public bool CheckoutRestricted { get; set; }
        public List<MemberLoan> BorrowingHistory { get; } = new List<MemberLoan>();
        public List<MemberLoan> OverdueLoans { get; } = new List<MemberLoan>();
        public string DisplayName => string.IsNullOrEmpty(MemberId) ? FullName ?? "" :
            string.IsNullOrEmpty(FullName) ? MemberId : MemberId + " · " + FullName;
    }

    public sealed class MemberLoan
    {
        internal int Id { get; set; }
        public string Title { get; set; }
        internal int CopyId { get; set; }
        public string Accession { get; set; }
        public string CheckedOut { get; set; }
        public string DueDate { get; set; }
        internal string Returned { get; set; }
    }
}
