using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Services
{
    internal interface IReportService
    {
        DataTable Generate(string report, string from, string through, string period, string type);
    }

    internal abstract class Report
    {
        internal abstract DataTable Read(Repository db, DateTime start, DateTime end, string type);
    }

    internal sealed class OverdueReport : Report
    {
        internal override DataTable Read(Repository db, DateTime start, DateTime end, string type) => db.Overdue(start, end, type);
    }

    internal sealed class MemberReport : Report
    {
        internal override DataTable Read(Repository db, DateTime start, DateTime end, string type) => db.ActiveMembers(start, end);
    }

    internal sealed class CollectionReport : Report
    {
        internal override DataTable Read(Repository db, DateTime start, DateTime end, string type) => db.Collection(start, end);
    }

    internal sealed class UsageReport : Report
    {
        internal override DataTable Read(Repository db, DateTime start, DateTime end, string type) => db.Usage(start, end);
    }

    // SRP - Authorize and run report requests.
    internal sealed partial class ReportService : LibraryService, IReportService
    {
        internal ReportService(IStore store, IUserSession auth) : base(store, auth) { }

        private static readonly Dictionary<string, Report> Reports = new Dictionary<string, Report> {
            {"Overdue loans",new OverdueReport()}, {"Active members",new MemberReport()},
            {"Stock by status",new CollectionReport()}, {"Library usage",new UsageReport()}
        };

        internal object[] Totals() => Run((db, u) => db.Totals().ItemArray, Access.Admin);

        public DataTable Generate(string report, string from, string through, string period, string type)
        {
            DateTime start = new DateTime(1000, 1, 1), end = new DateTime(9999, 12, 31);
            if (!string.IsNullOrEmpty(period))
            {
                var dates = period.Split(new[] { ".." }, StringSplitOptions.None);
                Require(dates.Length <= 2, "Enter a date or date..date.");
                from = dates[0];
                through = dates.Last();
            }
            if ((!string.IsNullOrEmpty(from) && !DateTime.TryParse(from, out start)) ||
                (!string.IsNullOrEmpty(through) && !DateTime.TryParse(through, out end)) || start > end)
                throw new LibraryException("Check dates (yyyy-MM-dd) and range order.");
            Require(Reports.ContainsKey(report), "Choose a valid report.");
            return Run((db, u) => Reports[report].Read(db, start.Date, end.Date, string.IsNullOrEmpty(type) ? "All types" : type), Access.Admin);
        }
    }
}
