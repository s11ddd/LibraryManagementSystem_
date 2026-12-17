using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem.Services
{
    // OCP (Open/Closed) - Add reports without editing the menu or dispatcher.
    internal sealed class ReportDefinition
    {
        internal readonly string Section;
        internal readonly string Name;
        internal readonly string[] Columns;
        internal readonly Action<ReportReader> Populate;

        internal ReportDefinition(string section, string name, Action<ReportReader> populate, params string[] columns)
        {
            Section = section;
            Name = name;
            Populate = populate;
            Columns = columns;
        }
    }

    internal static class ReportCatalog
    {
        internal static readonly IReadOnlyList<ReportDefinition> All = Array.AsReadOnly(new[] {
            new ReportDefinition("Circulation", "Borrowed books", r => r.Loans(),
                "Book title", "School ID", "Borrower", "Borrowed", "Due date"),
            new ReportDefinition("Circulation", "Returned books", r => r.Loans(),
                "Book title", "Borrower", "Due date", "Returned", "Status"),
            new ReportDefinition("Circulation", "Overdue books", r => r.Loans(),
                "Book title", "Borrower", "Due date", "Days overdue", "Fine"),
            new ReportDefinition("Circulation", "Renewals", r => r.Renewals(),
                "Book title", "Borrower", "Original due", "New due", "Renewals"),
            new ReportDefinition("Circulation", "Reservations", r => r.Reservations(),
                "Book title", "Borrower", "Reserved", "Queue", "Status"),
            new ReportDefinition("Members", "Registered members", r => r.Members(),
                "School ID", "Name", "Type", "Registration date"),
            new ReportDefinition("Members", "Active members", r => r.Members(),
                "School ID", "Name", "Type", "Expiration", "Status"),
            new ReportDefinition("Members", "Expired memberships", r => r.Members(),
                "School ID", "Name", "Type", "Expiration", "Status"),
            new ReportDefinition("Members", "Member status", r => r.Members(),
                "School ID", "Name", "Type", "On loan", "Overdue", "Balance"),
            new ReportDefinition("Collection", "All books", r => r.Collection(),
                "Title", "Author", "Category", "Total copies"),
            new ReportDefinition("Collection", "Available copies", r => r.Collection(),
                "Accession number", "Title", "Shelf", "Status"),
            new ReportDefinition("Collection", "Borrowed copies", r => r.Collection(),
                "Accession number", "Title", "Borrower", "Due date"),
            new ReportDefinition("Collection", "Damaged books", r => r.Collection(),
                "Accession number", "Title", "Damage description", "Date reported"),
            new ReportDefinition("Collection", "Lost books", r => r.Collection(),
                "Accession number", "Title", "Last borrower", "Date reported"),
            new ReportDefinition("Collection", "Stock verification", r => r.Collection(),
                "Accession number", "Title", "Shelf", "Condition", "Verified"),
            new ReportDefinition("Statistics", "Weekly activity", r => r.Activity(),
                "Period", "Checkouts", "Returns", "Renewals", "Reservations"),
            new ReportDefinition("Statistics", "Daily activity", r => r.Activity(),
                "Date", "Checkouts", "Returns", "Renewals", "Reservations"),
            new ReportDefinition("Statistics", "Monthly activity", r => r.Activity(),
                "Month", "Checkouts", "Returns", "Renewals", "Reservations"),
            new ReportDefinition("Fines and payments", "Collected payments", r => r.Fines(),
                "Receipt", "Borrower", "Amount paid", "Method", "Processed by", "Date"),
            new ReportDefinition("Fines and payments", "Outstanding fines", r => r.Fines(),
                "Borrower", "Original fine", "Adjustment", "Paid", "Balance"),
            new ReportDefinition("Fines and payments", "Fine adjustments", r => r.Fines(),
                "Borrower", "Original", "Adjusted", "Difference", "Reason", "Approved by")
        });

        internal static readonly IReadOnlyDictionary<string, ReportDefinition> ByName =
            All.ToDictionary(report => report.Name);
    }
}
