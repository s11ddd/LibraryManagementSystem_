using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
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
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            foreach (Panel box in new[] { searchBox, stockFilterBox, shelfBox, statusBox })
                RoundedCorners.Apply(box, 6, Color.FromArgb(223, 206, 197));
            RoundedCorners.Apply(verifyButton, 7);
            RoundedCorners.Apply(saveButton, 7);
            searchField.TextChanged += delegate { RefreshCopies(); };
            stockFilterField.TextChanged += delegate { RefreshCopies(); };
            copiesGrid.SelectionChanged += delegate { if (!refreshing) DisplaySelection(); };
            shelfField.TextChanged += delegate { SetConfirmation(null); };
            statusField.TextChanged += delegate { SetConfirmation(null); };
            verifyButton.Click += delegate { SaveSelection(); };
            saveButton.Click += delegate { SaveSelection(); };
        }

        public void SetTitles(IEnumerable<CatalogTitle> records)
        {
            titles = records ?? new CatalogTitle[0];
            RefreshCopies();
        }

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
                            !Matches(copy.Status, status)) continue;
                        var row = copiesGrid.Rows[copiesGrid.Rows.Add(copy.Accession, title.Title, copy.Shelf)];
                        row.Tag = copy;
                        if (copy == preferred) copiesGrid.CurrentCell = row.Cells[0];
                    }
                }
            }
            finally { refreshing = false; }
            DisplaySelection();
        }

        private void DisplaySelection()
        {
            var copy = copiesGrid.CurrentRow?.Tag as CatalogCopy;
            shelfField.Text = copy?.Shelf ?? "";
            statusField.Text = copy?.Status ?? "";
            SetConfirmation(null);
        }

        private void SaveSelection()
        {
            var copy = copiesGrid.CurrentRow?.Tag as CatalogCopy;
            if (copy == null) { searchField.Focus(); return; }
            Services.IInventoryService service = Services.App.Catalog;
            service.Verify(copy.Accession,shelfField.Text.Trim(),statusField.Text.Trim());
            copy.Shelf = shelfField.Text.Trim();
            copy.Status = statusField.Text.Trim();
            RefreshCopies(copy);
            SetConfirmation(copy.Accession + " verified · Shelf and availability updated");
        }

        private void SetConfirmation(string message)
        {
            confirmation.Text = message ?? "";
            confirmation.Visible = message != null;
        }
    }
}
