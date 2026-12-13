namespace LibraryManagementSystem.Models
{
    internal sealed class BorrowerPreview
    {
        internal string FullName { get; set; }
        internal string MemberType { get; set; }
        internal string Status { get; set; }
        internal int Borrowed { get; set; }
        internal int MaximumBooks { get; set; }
        internal string Restriction { get; set; }
        internal bool Eligible => Restriction == null;
    }
}
