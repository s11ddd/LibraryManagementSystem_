namespace LibraryManagementSystem.Models
{
    public sealed class FineCharge
    {
        internal int Id { get; set; }
        public string MemberId { get; set; }
        public string Description { get; set; }
        public string Assessed { get; set; }
        public decimal Balance { get; internal set; }
    }
}
