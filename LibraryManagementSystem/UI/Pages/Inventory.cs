using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Pages.CatalogPanels;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Inventory : UserControl
    {
        private IEnumerable<CatalogTitle> titles = new CatalogTitle[0];
        private bool refreshing;

        public Inventory()
        {
            DoubleBuffered = true;
            InitializeComponent();
#if UI_PREVIEW
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                InitializeInventoryDesk();
                return;
            }
#endif
            accessionColumn.FillWeight=110;
            shelfColumn.FillWeight=100;
            shelfColumn.HeaderText="Shelf";
            selectedCopyLabel.Text="Select a copy to check its shelf and condition";
            copiesGrid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Status",FillWeight=75});
            Surface.SelectField(stockFilterField,"All statuses","Available","Borrowed",
#if UI_PREVIEW
                "Reserved","Pending verification",
#endif
                "Damaged","Repair","Missing","Lost","Withdrawn");
            Surface.SelectField(statusField,"Available","Damaged","Repair","Missing","Lost","Withdrawn");
            editRow.Visible=actions.Visible=false;
            Surface.ChevronColumn(copiesGrid);
            copiesGrid.CellClick+=(sender,e)=>{
                if(e.RowIndex>=0) CheckCopy(copiesGrid.Rows[e.RowIndex].Tag as CatalogCopy);
            };
            copiesGrid.KeyDown+=(sender,e)=>{
                if(e.KeyCode!=Keys.Enter)return;
                e.SuppressKeyPress=true;
                CheckCopy(copiesGrid.CurrentRow?.Tag as CatalogCopy);
            };
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            RoundedCorners.ApplyInput(searchBox);
            foreach (Panel box in new[] { stockFilterBox, shelfBox, statusBox })
                RoundedCorners.Apply(box, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(verifyButton, 7);
            RoundedCorners.Apply(saveButton, 7);
            searchField.TextChanged += FilterChanged;
            stockFilterField.TextChanged += FilterChanged;
            EditSnapshot.WatchSelection(copiesGrid, () => !refreshing && HasChanges,
                () => { if (!refreshing) DisplaySelection(); });
            shelfField.TextChanged += delegate { SetConfirmation(null); };
            statusField.TextChanged += delegate { SetConfirmation(null); };
            verifyButton.Click += delegate { SaveSelection(true); };
            saveButton.Click += delegate { SaveSelection(false); };
        }

        public void SetTitles(IEnumerable<CatalogTitle> records)
        {
            titles = records ?? new CatalogTitle[0];
#if UI_PREVIEW
            if (stockCard!=null) { LoadStock(); return; }
#endif
            RefreshCopies();
        }

#if UI_PREVIEW
        internal void FindTitle(string title)
        {
            statusFilter.SelectedIndex=0;
            stockQuery.Text=title;
        }
#endif
        private static bool Matches(string value, string query)
        {
            return (value ?? "").IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private void RefreshCopies(CatalogCopy preferred = null)
        {
            string query = searchField.Text.Trim();
            string status = stockFilterField.Text.Trim();
            refreshing = true;
            try
            {
                copiesGrid.Rows.Clear();
                foreach (var title in titles)
                {
                    if (title.Archived) continue;
                    foreach (var copy in title.Copies)
                    {
                        if (!(Matches(copy.Accession, query) || Matches(title.Title, query)) ||
                            status.Length>0 && !string.Equals(copy.Status,status,StringComparison.OrdinalIgnoreCase)) continue;
                        var row = copiesGrid.Rows[copiesGrid.Rows.Add(copy.Accession, title.Title, copy.Shelf, copy.Status)];
                        row.Tag = copy;
                        if (copy == preferred) copiesGrid.CurrentCell = row.Cells[0];
                    }
                }
            }
            finally { refreshing = false; }
            DisplaySelection();
        }

        private CatalogCopy displayed;
        private string lastSearch = "", lastFilter = "";
        internal bool HasChanges => displayed != null &&
            (shelfField.Text != (displayed.Shelf ?? "") || statusField.Text != (displayed.Status ?? ""));

        private void FilterChanged(object sender, EventArgs e)
        {
            if (refreshing) return;
            if (HasChanges && !EditSnapshot.ConfirmLeave(this))
            {
                refreshing = true;
                searchField.Text = lastSearch;
                stockFilterField.Text = lastFilter;
                refreshing = false;
                return;
            }
            lastSearch = searchField.Text;
            lastFilter = stockFilterField.Text;
            RefreshCopies();
        }

        private void DisplaySelection()
        {
            var copy = copiesGrid.CurrentRow?.Tag as CatalogCopy;
            shelfField.Text = copy?.Shelf ?? "";
            statusField.Text = copy?.Status ?? "";
            displayed = copy;
            bool editable=copy!=null && copy.Status!="Borrowed" && copy.Status!="Reserved";
            saveButton.Enabled=verifyButton.Enabled=shelfBox.Enabled=statusBox.Enabled=editable;
            statusBox.Controls.OfType<ComboBox>().Single().Visible=editable;
            statusField.Visible=!editable;
            SetConfirmation(null);
        }

        private void CheckCopy(CatalogCopy copy)
        {
            if(copy==null)return;
#if UI_PREVIEW
            if (stockCard!=null) { InspectStock(copy); return; }
#endif
            bool locked=copy.Status=="Borrowed" || copy.Status=="Reserved";
            var shelf=Surface.Input(copy.Shelf,locked);
            var state=Surface.Options(new[]{"Available","Damaged","Repair","Missing","Lost","Withdrawn"},copy.Status);
            Popup dialog=null;
            void Save()
            {
                if (string.IsNullOrWhiteSpace(shelf.Text))
                {
                    MessageBox.Show(dialog,"Enter a shelf or section.","Check copy");
                    shelf.Focus();
                    return;
                }
                if (!Dialogs.ConfirmationDialog.Ask(dialog,"Verify stock?",
                    copy.Accession+"   ·   "+shelf.Text.Trim()+"   ·   "+state.Text,"Verify and save"))return;
                Services.App.Catalog.Verify(copy.Accession,shelf.Text.Trim(),state.Text);
                copy.Shelf=shelf.Text.Trim();
                copy.Status=state.Text;
                dialog.DialogResult=DialogResult.OK;
            }
            using(dialog=new Popup(locked?copy.Status+" copy":"Check copy",locked?425:575,locked?232:318,
                locked?new Button[0]:new[]{Surface.Btn("Verify and save",Save,true)}))
            {
                dialog.Body.Heading(titles.First(t=>t.Copies.Contains(copy)).Title);
                dialog.Body.Add(Surface.Caption("Accession   "+copy.Accession+"    ·    "+copy.Status),32);
                if(locked)dialog.Body.Add(Surface.Caption("Shelf   "+copy.Shelf+"\n"+
                    (copy.Status=="Reserved"?"Held for pickup. See Circulation → Reservations.":"Return this copy before changing its condition.")),54);
                else dialog.Body.Fields(Surface.Field("Shelf or section",shelf),Surface.Field("Copy status",state));
                dialog.ShowOver(this);
                if(dialog.DialogResult!=DialogResult.OK)return;
            }
            RefreshCopies(copy);
            SetConfirmation(copy.Accession+" verified");
        }

        private void SaveSelection(bool verify)
        {
            var copy = copiesGrid.CurrentRow?.Tag as CatalogCopy;
            if (copy == null) { searchField.Focus(); return; }
            if (!verify && !HasChanges) return;
            string question = verify ? $"Have you physically checked {copy.Accession}?" : $"Save changes to {copy.Accession}?";
            string details = $"\nShelf: {shelfField.Text.Trim()}   •   Status: {statusField.Text.Trim()}";
            if (!Dialogs.ConfirmationDialog.Ask(this, verify ? "Verify stock" : "Update copy",
                question + details, verify ? "Verify stock" : "Save changes")) return;
            Services.IInventoryService service = Services.App.Catalog;
            service.Verify(copy.Accession,shelfField.Text.Trim(),statusField.Text.Trim());
            copy.Shelf = shelfField.Text.Trim();
            copy.Status = statusField.Text.Trim();
            RefreshCopies(copy);
            SetConfirmation(copy.Accession + (verify ? " verified · Shelf and availability updated" : " updated"));
        }

        private void SetConfirmation(string message)
        {
            confirmation.Text = message ?? "";
            confirmation.Visible = message != null;
        }
    }
}
