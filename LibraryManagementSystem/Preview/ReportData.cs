using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Services
{
    internal sealed class ReportRows
    {
        internal static readonly IReadOnlyDictionary<string, string[]> Headers =
            ReportCatalog.All.ToDictionary(report => report.Name, report => report.Columns);
        internal readonly List<string[]> Lines=new List<string[]>();
        internal readonly Dictionary<int,string[]> Details=new Dictionary<int,string[]>();
        internal int TotalRow=-1;
        internal void Add(params string[] cells)=>Lines.Add(cells);
        internal void Detail(params string[] fields)=>Details.Add(Lines.Count-1,fields);
        internal void Total(params string[] cells){ TotalRow=Lines.Count; Add(cells); }
    }

    internal sealed partial class ReportService : IReportReader
    {
        public ReportRows ReadPreview(string report,DateTime from,DateTime to)
        {
            Require(report != null && ReportRows.Headers.ContainsKey(report) && from.Date<=to.Date,"Check the report type and date range.");
            return Run((db,u)=>db.ReadReport(report,from.Date,to.Date),Access.Admin);
        }
    }
}

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository : IReportSource
    {
        private static string Cash(decimal value) => ReportReader.Cash(value);
        private DataRow Person(DataRow row)=>Find("people",(int)row["member_id"]);

        IEnumerable<DataRow> IReportSource.Rows(string table) => Rows(table);
        DataRow IReportSource.Find(string table, int id) => Find(table, id);
        CatalogTitle IReportSource.Title(int id) => Title(id);
        IEnumerable<CatalogTitle> IReportSource.ActiveCatalog() => Catalog(true);
        DataRow IReportSource.CurrentLoan(int copy) => CurrentLoan(copy);
        int IReportSource.LoanLimit(string type) => (int)Rule(type)["max_loans"];
        decimal IReportSource.Balance(int member) => Charges(member).Sum(c => c.Balance);

        internal ReportRows ReadReport(string report, DateTime from, DateTime to) =>
            ReportReader.Build(this, ReportCatalog.ByName[report], from, to);
    }
}
