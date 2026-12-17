using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Services
{
    internal interface IInventoryService
    {
        void Verify(string accession, string shelf, string status);
    }

    // SRP - Manage titles and their physical copies.
    internal sealed partial class CatalogService : LibraryService, IInventoryService
    {
        internal CatalogService(IStore store, IUserSession auth) : base(store, auth) { }

        internal List<CatalogTitle> Catalog() => Run((db, u) => db.Catalog(u.MemberId > 0), Access.Everyone);

        internal static void ValidateCopy(string accession, string shelf, string status)
        {
            Require(!string.IsNullOrWhiteSpace(accession) && !string.IsNullOrWhiteSpace(shelf), "Enter accession and shelf.");
            Require(new[] { "Available", "Lost", "Damaged", "Repair", "Withdrawn", "Missing" }.Contains(status),
                "Use Available, Lost, Damaged, Repair, Withdrawn or Missing.");
        }

        public void Verify(string accession, string shelf, string status)
        {
            ValidateCopy(accession, shelf, status);
            Run((db, u) =>
            {
                var c = db.Copy(accession);
                Require(c.IsNull("loan_id") && c.IsNull("archived_at"), "Cannot update a borrowed or archived copy.");
                return db.Verify((int)c["copy_id"], shelf, status, u.Id);
            });
        }

        internal static void ValidateTitle(CatalogTitle t)
        {
            Require(!string.IsNullOrWhiteSpace(t.Title) && !string.IsNullOrWhiteSpace(t.Author)
                && !t.Author.Split(';').Any(string.IsNullOrWhiteSpace) && !string.IsNullOrWhiteSpace(t.Category)
                && !string.IsNullOrWhiteSpace(t.ResourceType), "Enter title, author, category and resource type.");
            Require(string.IsNullOrEmpty(t.PublicationYear) || (int.TryParse(t.PublicationYear, out int year) && year > 0 && year <= 9999), "Check publication year.");
            Require(string.IsNullOrEmpty(t.Pages) || (int.TryParse(t.Pages, out int pages) && pages > 0), "Check page count.");
            Require(string.IsNullOrEmpty(t.Circulation) || t.Circulation == "Reference" || t.Circulation == "Circulating", "Use Reference or Circulating.");
            foreach (var c in t.Copies.Where(c => c.CopyId == 0)) ValidateCopy(c.Accession, c.Shelf, c.Status);
        }

        internal void SaveTitles(IEnumerable<CatalogTitle> titles) => Run((db, u) =>
        {
            foreach (var t in titles)
            {
                ValidateTitle(t);
                if (t.Id != 0)
                {
                    Require(db.LockTitle(t.Id).IsNull("archived_at"), "Restore this title first.");
                    Require(t.Circulation != "Reference" || !db.InUse(t.Id), "Resolve loans and reservations first.");
                }
#if UI_PREVIEW
                // Save imported stock in the same transaction as its title.
                int id = db.SaveTitle(t);
                if (t.ImportedCopies > 0) db.AddPendingCopies(id, t.ImportedCopies);
#else
                db.SaveTitle(t);
#endif
            }
            return true;
        });

        internal void Archive(int id, bool archive) => Run((db, u) =>
        {
            db.LockTitle(id);
            Require(!archive || !db.InUse(id), "Resolve loans and reservations first.");
            return db.Archive(id, archive);
        });
    }
}
