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

        private ComboBox categories;

        private void InitializeMemberCatalog()
        {
            AddAccountView(titleDetails, "titleDetails");
            AddAccountView(reserveTitle, "reserveTitle");
            AddAccountView(reservationConfirmed, "reservationConfirmed");
            categories=Surface.SelectField(catalogSearch.subjectField,"All categories");
            Surface.ChevronColumn(catalogSearch.records);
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
            catalogTitles = (titles ?? Enumerable.Empty<CatalogTitle>()).ToList();
            Surface.Categories(categories,catalogSearch.subjectField,catalogTitles);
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
                if (title.Archived || (subject.Length>0 && !string.Equals(title.Category,subject,StringComparison.OrdinalIgnoreCase))) continue;
                if (!Matches(title.Title, query) && !Matches(title.Author, query) && !Matches(title.ISBN, query)) continue;
                string state=Availability(title);
                string label=state=="Available"?title.Copies.Count(c=>HasStatus(c,"Available"))+" available":
                    state=="On loan"?"All on loan":state;
                var index = grid.Rows.Add(title.Title, title.Author, label);
                grid.Rows[index].Tag = title;
            }
            grid.ClearSelection();
        }

        private void OpenResult(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= catalogSearch.records.Rows.Count) return;
            selectedTitle = (CatalogTitle)catalogSearch.records.Rows[rowIndex].Tag;
            bool canReserve = Availability(selectedTitle)=="On loan" && !reservedTitles.Contains(selectedTitle.Id);
            using (var details = new Popup(selectedTitle.Title,720,460))
            {
                details.Body.Add(Surface.Caption(string.Join("   ·   ",new[]{selectedTitle.Author,selectedTitle.Category,selectedTitle.ResourceType}.Where(x=>!string.IsNullOrWhiteSpace(x)))),36);
                var copies = details.Body.Add(Surface.Grid("Accession","Shelf","Availability"));
                foreach(var c in selectedTitle.Copies.Where(c=>!HasStatus(c,"Withdrawn")))
                    copies.Rows.Add(c.Accession,c.Shelf,c.Status=="Borrowed"?"On loan":c.Status);
                copies.ClearSelection();
                if(canReserve)
                {
                    var reserve=Surface.Btn("Reserve",()=>details.DialogResult=DialogResult.OK,true);
                    var footer=details.Body.Add(new Panel(),44);
                    var note=Surface.Caption("All copies are on loan. Join the waiting list.");
                    note.Dock=DockStyle.Fill;
                    reserve.Dock=DockStyle.Right;
                    reserve.MinimumSize=new System.Drawing.Size(118,38);
                    footer.Controls.Add(note);
                    footer.Controls.Add(reserve);
                }
                else if(reservedTitles.Contains(selectedTitle.Id))
                    details.Body.Add(Surface.Caption("You already have a reservation for this title."),32);
                details.ShowOver(this);
                if(details.DialogResult!=DialogResult.OK || !canReserve)return;
            }
            ConfirmSelectedReservation(this,EventArgs.Empty);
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
            ShowPanel(reservations,"My reservations");
        }

        private readonly Services.IReservationService reservationService = Services.App.Circulation;

        private void RefreshReservations()
        {
            var list = reservationService.Reservations();
            reservedTitles.Clear();
            reservations.records.Rows.Clear();
            foreach (System.Data.DataRow r in list.Rows)
            {
#if UI_PREVIEW
                if ((bool)r["active"]) reservedTitles.Add((int)r["title_id"]);
                reservations.records.Rows.Add(r["title"],Services.MemberService.Date(r["placed_at"]),r["status"],
                    r.IsNull("pickup_by")?"—":((DateTime)r["pickup_by"]).ToString("dd MMM yyyy, h:mm tt"));
#else
                reservedTitles.Add((int)r["title_id"]);
                reservations.records.Rows.Add(r["title"],Services.MemberService.Date(r["placed_at"]),r["status"]);
#endif
            }
        }
    }
}
