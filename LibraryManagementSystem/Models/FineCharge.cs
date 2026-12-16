namespace LibraryManagementSystem.Models
{
    public sealed class FineCharge
    {
        internal int Id { get; set; }
        public string MemberId { get; set; }
        public string Description { get; set; }
        public string Assessed { get; set; }
#if UI_PREVIEW
        internal System.DateTime? DueDate { get; set; }
        internal decimal? DailyFine { get; set; }
        internal int? DaysOverdue { get; set; }
        internal decimal OriginalAmount { get; set; }
        internal string AdjustmentReason { get; set; }
#endif
        public decimal Balance { get; internal set; }
    }
}
