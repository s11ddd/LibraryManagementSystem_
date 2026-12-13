using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Dialogs;
using LibraryManagementSystem.UI.Pages.CatalogPanels;
using LibraryManagementSystem.UI.Pages.MemberCatalogPanels;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class MyAccount
    {
        private readonly MemberTitleDetailsView titleDetails = new MemberTitleDetailsView();
        private readonly MemberReservationView reserveTitle = new MemberReservationView();
        private readonly MemberReservationConfirmedView reservationConfirmed = new MemberReservationConfirmedView();
        private readonly HashSet<int> reservedTitles = new HashSet<int>();
        private IEnumerable<CatalogTitle> catalogTitles = Enumerable.Empty<CatalogTitle>();
        private CatalogTitle selectedTitle;

        private void InitializeMemberCatalog()
        {
            AddAccountView(titleDetails, "titleDetails");
            AddAccountView(reserveTitle, "reserveTitle");
            AddAccountView(reservationConfirmed, "reservationConfirmed");
            catalogSearch.queryField.TextChanged += delegate { RefreshResults(); };
            catalogSearch.subjectField.TextChanged += delegate { RefreshResults(); };
            catalogSearch.records.CellClick += delegate(object sender, DataGridViewCellEventArgs e) { OpenResult(e.RowIndex); };
            catalogSearch.records.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                OpenResult(catalogSearch.records.CurrentCell?.RowIndex ?? -1);
            };
            titleDetails.backButton.Click += delegate { OpenCatalog(); };
            reserveTitle.backButton.Click += delegate { OpenCatalog(); };
            reservationConfirmed.backButton.Click += delegate { OpenCatalog(); };
            reservationConfirmed.reservationsButton.Click += delegate { ShowPanel(reservations, "My reservations"); };
            reserveTitle.reserveButton.Click += ConfirmSelectedReservation;
        }

        internal void SetCatalogTitles(IEnumerable<CatalogTitle> titles)
        {
            catalogTitles = titles ?? Enumerable.Empty<CatalogTitle>();
            RefreshResults();
        }

        private static bool Matches(string value, string term)
        {
            return (value ?? "").IndexOf(term, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private static bool HasStatus(CatalogCopy copy, string value)
        {
            return string.Equals(copy.Status?.Trim(), value, StringComparison.OrdinalIgnoreCase);
        }

        private static string Availability(CatalogTitle title)
        {
            if (title.Copies.Any(copy => HasStatus(copy, "Available"))) return "Available";
            var active = title.Copies.Where(c=>!HasStatus(c,"Withdrawn")).ToList();
            if (title.Circulation!="Reference" && active.Count > 0 && active.All(copy => HasStatus(copy, "Borrowed") ||
                HasStatus(copy, "On loan") || HasStatus(copy, "Checked out"))) return "On loan";
            return "Unavailable";
        }

        private void RefreshResults()
        {
            string query = catalogSearch.queryField.Text.Trim();
            string subject = catalogSearch.subjectField.Text.Trim();
            var grid = catalogSearch.records;
            grid.Rows.Clear();
            foreach (var title in catalogTitles)
            {
                if (title.Archived || !Matches(title.Category, subject)) continue;
                if (!Matches(title.Title, query) && !Matches(title.Author, query) && !Matches(title.ISBN, query)) continue;
                var index = grid.Rows.Add(title.Title, title.Author, Availability(title));
                grid.Rows[index].Tag = title;
            }
            grid.ClearSelection();
        }

        private void OpenResult(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= catalogSearch.records.Rows.Count) return;
            selectedTitle = (CatalogTitle)catalogSearch.records.Rows[rowIndex].Tag;
            if (Availability(selectedTitle) == "On loan")
            {
                ShowReservationPanel(reservedTitles.Contains(selectedTitle.Id));
                return;
            }
            titleDetails.titleField.Text = selectedTitle.Title;
            titleDetails.authorField.Text = selectedTitle.Author;
            titleDetails.records.Rows.Clear();
            foreach (var copy in selectedTitle.Copies)
                titleDetails.records.Rows.Add(copy.Accession, copy.Shelf, copy.Status);
            titleDetails.records.ClearSelection();
            ShowPanel(titleDetails, "Title details");
        }

        private void ShowReservationPanel(bool confirmed)
        {
            var field = confirmed ? reservationConfirmed.queryField : reserveTitle.queryField;
            var grid = confirmed ? reservationConfirmed.records : reserveTitle.records;
            field.Text = selectedTitle.Title;
            grid.Rows.Clear();
            grid.Rows.Add(selectedTitle.Title, selectedTitle.Author, "All copies on loan");
            grid.ClearSelection();
            ShowPanel(confirmed ? (Control)reservationConfirmed : reserveTitle, "Catalog");
        }

        private void ConfirmSelectedReservation(object sender, EventArgs e)
        {
            if (selectedTitle == null || selectedTitle.Archived || Availability(selectedTitle) != "On loan")
            {
                OpenCatalog();
                return;
            }
            using (var dialog = new ConfirmReservation())
            {
                dialog.SelectedTitle.Text = selectedTitle.Title + " \u00b7 " + selectedTitle.Author;
                if (DialogBackdrop.Show(this, dialog.ShowDialog) != DialogResult.OK) return;
            }
            reservationService.Reserve(selectedTitle.Id);
            RefreshReservations();
            ShowReservationPanel(true);
        }

        private readonly Services.IReservationService reservationService = Services.App.Circulation;

        private void RefreshReservations()
        {
            var list = reservationService.Reservations();
            reservedTitles.Clear();
            reservations.records.Rows.Clear();
            foreach (System.Data.DataRow r in list.Rows)
            {
                reservedTitles.Add((int)r["title_id"]);
                reservations.records.Rows.Add(r["title"],Services.MemberService.Date(r["placed_at"]),r["status"]);
            }
        }
    }
}
