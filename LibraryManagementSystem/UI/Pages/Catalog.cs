using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.UI.Dialogs;
using LibraryManagementSystem.UI.Pages.CatalogPanels;

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Catalog : UserControl
    {
        private readonly List<CatalogTitle> titles = new List<CatalogTitle>();
        private CatalogTitle selected;
        private CatalogTitle draft;
        private List<CatalogTitle> importPreview = new List<CatalogTitle>();

        private readonly EditSnapshot basicFields = new EditSnapshot();
        private readonly EditSnapshot extraFields = new EditSnapshot();
        internal bool HasChanges => draft != null && (basicFields.HasChanges || extraFields.HasChanges ||
            draft.Copies.Count != (selected?.Copies.Count ?? 0));

        private void CancelDraft()
        {
            if (!HasChanges || ConfirmationDialog.Ask(this, "Discard catalog changes",
                "Discard your unsaved catalog changes?", "Discard changes")) ShowCatalog();
        }


        public Catalog()
        {
            DoubleBuffered = true;
            InitializeComponent();
#if UI_PREVIEW
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            {
                InitializeCatalogDesk();
                return;
            }
#endif
            WorkspaceLayout.Attach(this, workspace);
            RoundedCorners.Apply(workspace, 12);
            list.NewTitleButton.BackColor=Surface.Wine;
            list.NewTitleButton.ForeColor=Surface.Cream;
            list.NewTitleButton.Click += delegate { StartNewTitle(); };
            list.ArchivedTitlesButton.Click += delegate { ShowArchives(); };
            list.ImportTitlesButton.Click += delegate {
                importView.CSVOrExcelFileField.Clear();
                SetImportPreview(null);
                ShowPanel(importView, "Import titles");
            };
            list.TitleAuthorISBNOrAccessionField.TextChanged += delegate { RefreshList(); };
            list.CategoryField.TextChanged += delegate { RefreshList(); };
            list.TitlesGrid.Columns[0].FillWeight=160;
            list.TitlesGrid.Columns[1].FillWeight=118;
            list.TitlesGrid.Columns[2].FillWeight=92;
            list.TitlesGrid.Columns[2].HeaderText="Category";
            list.TitlesGrid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Available",MinimumWidth=90,FillWeight=82});
            list.TitlesGrid.Columns.Add(new DataGridViewTextBoxColumn{HeaderText="Total",MinimumWidth=57,FillWeight=50});
            Surface.ChevronColumn(list.TitlesGrid);
            categoryFilter=Surface.SelectField(list.CategoryField,"All categories");
            OnRow(list.TitlesGrid, OpenTitle);
            OnRow(search.TitlesGrid, SelectResult);
            OnRow(archives.TitlesGrid, RestoreTitle);
            search.EditTitleButton.Click += delegate { if (selected != null) StartEdit(); };
            search.ArchiveTitleButton.Click += delegate { if (selected != null) ArchiveTitle(); };
            search.ClearFiltersButton.Click += delegate {
                foreach (var box in new[] { filters.TitleAuthorISBNOrAccessionField, filters.CategoryField,
                    filters.PublisherOrPublicationYearField, filters.CallNumberField }) box.Clear();
                ShowPanel(filters, "Search catalog");
            };
            filters.SearchButton.Click += delegate {
                search.TitleAuthorISBNOrAccessionField.Text = filters.TitleAuthorISBNOrAccessionField.Text;
                search.CategoryField.Text = filters.CategoryField.Text;
                Search(filters.PublisherOrPublicationYearField.Text, filters.CallNumberField.Text);
            };
            search.SearchButton.Click += delegate { Search("", ""); };
            create.SaveTitleButton.Click += delegate { ReadNew(); SaveDraft(); };
            create.MoreDetailsButton.Click += delegate { ReadNew(); OpenDetails(false); };
            create.CancelButton.Click += delegate { CancelDraft(); };
            editor.SaveTitleButton.Click += delegate { ReadEditor(); SaveDraft(); };
            editor.MoreDetailsButton.Click += delegate { ReadEditor(); OpenDetails(false); };
            editor.UploadCoverButton.Click += delegate { ReadEditor(); OpenDetails(true); };
            editor.AddCopyButton.Click += delegate { ReadEditor(); AddCopy(); };
            copyAdded.SaveTitleButton.Click += delegate { ReadCopyAdded(); SaveDraft(); };
            copyAdded.MoreDetailsButton.Click += delegate { ReadCopyAdded(); OpenDetails(false); };
            copyAdded.UploadCoverButton.Click += delegate { ReadCopyAdded(); OpenDetails(true); };
            copyAdded.AddCopyButton.Click += delegate { ReadCopyAdded(); AddCopy(); };
            details.SaveDetailsButton.Click += delegate { ReadDetails(); SaveDraft(); };
            details.BackToCatalogButton.Click += delegate { CancelDraft(); };
            details.CoverImageField.Click += delegate { ChooseCover(); };
            importView.CSVOrExcelFileField.Click += delegate { ChooseImport(); };
            importView.CancelButton.Click += delegate { ShowCatalog(); };
            importView.ImportTitlesButton.Click += async delegate {
                if (importPreview.Count == 0 || !ConfirmationDialog.Ask(this, "Import titles",
                    $"Import the titles shown in the preview into the catalog? ({importPreview.Count})", "Import titles")) return;
                var host = FindForm();
                host.Enabled = false;
                try { await System.Threading.Tasks.Task.Run(()=>Services.App.Catalog.SaveTitles(importPreview)); }
                finally { if (!host.IsDisposed) host.Enabled = true; }
                if (IsDisposed) return;
                Reload();
            };
            archives.ActiveCatalogButton.Click += delegate { ShowCatalog(); };
            archivedResult.BackToCatalogButton.Click += delegate { ShowCatalog(); };
        }

        // The import service supplies the preview after a CSV or workbook is selected.
        public event Action<string> ImportFileSelected;

        public void SetImportPreview(IEnumerable<CatalogTitle> records)
        {
            importPreview = records?.ToList() ?? new List<CatalogTitle>();
            importView.TitlesGrid.Rows.Clear();
            foreach (var title in importPreview) importView.TitlesGrid.Rows.Add(title.Title, title.Author, "Ready");
            importView.ImportTitlesButton.Enabled = importPreview.Count > 0;
            importView.ImportTitlesButton.Text = importPreview.Count == 0 ? "Import titles" : "Import " + importPreview.Count + " titles";
            importView.TitlesGrid.ClearSelection();
        }

        private readonly ComboBox categoryFilter;

        public void SetTitles(IEnumerable<CatalogTitle> records)
        {
            titles.Clear();
            if (records != null) titles.AddRange(records);
#if UI_PREVIEW
            if (catalogCard != null) { ShowTitles(); return; }
#endif
            Surface.Categories(categoryFilter,list.CategoryField,titles);
            ShowCatalog();
        }

        internal void Reload() => SetTitles(Services.App.Catalog.Catalog());

        private async void ChooseImport()
        {
            using (var picker = new OpenFileDialog { Filter = "CSV or Excel files|*.csv;*.xlsx" })
            {
                if (DialogBackdrop.Show(this, picker.ShowDialog) != DialogResult.OK) return;
                SetImportPreview(null);
                importView.CSVOrExcelFileField.Text = picker.FileName;
                ImportFileSelected?.Invoke(picker.FileName);
                var path = picker.FileName;
                var host = FindForm();
                host.Enabled = false;
                try
                {
                    var preview = await System.Threading.Tasks.Task.Run(()=>Services.CatalogImport.Read(path));
                    if (!IsDisposed) SetImportPreview(preview);
                }
                finally { if (!host.IsDisposed) host.Enabled = true; }
            }
        }

        private void ChooseCover()
        {
            using (var picker = new OpenFileDialog { Filter = "Cover images|*.png;*.jpg;*.jpeg" })
                if (DialogBackdrop.Show(this, picker.ShowDialog) == DialogResult.OK) details.CoverImageField.Text = picker.FileName;
        }

        private void ShowPanel(UserControl view, string caption)
        {
            heading.Text = caption;
            foreach (Control child in workspace.Controls) child.Visible = child == view;
        }

        internal void ShowCatalog()
        {
            draft = selected = null;
            basicFields.Capture(null);
            extraFields.Capture(null);
            RefreshList();
            ShowPanel(list, "Catalog");
        }

        private static bool Matches(string value, string query)
        {
            return (value ?? "").IndexOf(query.Trim(), StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private IEnumerable<CatalogTitle> FindTitles(string query, string category)
        {
            return titles.Where(t => !t.Archived && (category.Length==0 || string.Equals(t.Category,category,StringComparison.OrdinalIgnoreCase)) &&
                (Matches(t.Title, query) || Matches(t.Author, query) || Matches(t.ISBN, query) ||
                 t.Copies.Any(copy => Matches(copy.Accession, query))));
        }

        private static void OnRow(DataGridView grid, Action<CatalogTitle> open)
        {
            void SelectRow(int index)
            {
                if (index >= 0 && grid.Rows[index].Tag is CatalogTitle title) open(title);
            }
            grid.CellClick += (sender, e) => SelectRow(e.RowIndex);
            grid.KeyDown += (sender, e) => {
                if (e.KeyCode != Keys.Enter || grid.CurrentRow == null) return;
                e.SuppressKeyPress = true;
                SelectRow(grid.CurrentRow.Index);
            };
        }

        private static void AddTitleRow(DataGridView grid, CatalogTitle title, object lastColumn)
        {
            grid.Rows[grid.Rows.Add(title.Title, title.Author, lastColumn)].Tag = title;
        }

        private void RefreshList()
        {
            list.TitlesGrid.Rows.Clear();
            foreach (var title in FindTitles(list.TitleAuthorISBNOrAccessionField.Text, list.CategoryField.Text))
                list.TitlesGrid.Rows[list.TitlesGrid.Rows.Add(title.Title,title.Author,title.Category,
                    title.Copies.Count(c=>c.Status=="Available"),title.Copies.Count(c=>c.Status!="Withdrawn"))].Tag=title;
            list.TitlesGrid.ClearSelection();
        }

        private void OpenTitle(CatalogTitle title)
        {
            search.TitleAuthorISBNOrAccessionField.Text = title.Title;
            search.CategoryField.Text = list.CategoryField.Text;
            Search("", "");
            SelectResult(title);
        }

        private void Search(string publisherOrYear, string callNumber)
        {
            search.TitlesGrid.Rows.Clear();
            foreach (var title in FindTitles(search.TitleAuthorISBNOrAccessionField.Text, search.CategoryField.Text)
                .Where(t => (Matches(t.Publisher, publisherOrYear) || Matches(t.PublicationYear, publisherOrYear)) && Matches(t.CallNumber, callNumber)))
            {
                int available = title.Copies.Count(copy => string.Equals(copy.Status, "Available", StringComparison.OrdinalIgnoreCase));
                AddTitleRow(search.TitlesGrid, title, available + " of " + title.Copies.Count + " available");
            }
            SelectResult(search.TitlesGrid.Rows.Count == 0 ? null : (CatalogTitle)search.TitlesGrid.Rows[0].Tag);
            ShowPanel(search, "Search catalog");
        }

        private void SelectResult(CatalogTitle title)
        {
            selected = title;
            search.EditTitleButton.Enabled = search.ArchiveTitleButton.Enabled = title != null;
            search.CopiesGrid.Rows.Clear();
            if (title != null)
                foreach (var copy in title.Copies) search.CopiesGrid.Rows.Add(copy.Accession, copy.Shelf, copy.Status);
            search.CopiesGrid.ClearSelection();
        }

        private void StartNewTitle()
        {
            selected = null;
            draft = new CatalogTitle();
            create.TitleField.Text = draft.Title;
            create.ResourceTypeField.Text = draft.ResourceType;
            create.AuthorOrEditorField.Text = draft.Author;
            create.ISBNField.Text = draft.ISBN;
            create.CallNumberField.Text = draft.CallNumber;
            create.SubjectField.Text = draft.Category;
            create.PublisherField.Text = draft.Publisher;
            create.PublicationYearField.Text = draft.PublicationYear;
            basicFields.Capture(create);
            TitleDialog(true);
        }

        private void StartEdit()
        {
            draft = new CatalogTitle();
            draft.Id = selected.Id;
            draft.Title = selected.Title;
            draft.Author = selected.Author;
            draft.ResourceType = selected.ResourceType;
            draft.Category = selected.Category;
            draft.ISBN = selected.ISBN;
            draft.CallNumber = selected.CallNumber;
            draft.Publisher = selected.Publisher;
            draft.PublicationYear = selected.PublicationYear;
            draft.Subtitle = selected.Subtitle;
            draft.Edition = selected.Edition;
            draft.Language = selected.Language;
            draft.Pages = selected.Pages;
            draft.PhysicalDescription = selected.PhysicalDescription;
            draft.CoverImage = selected.CoverImage;
            draft.EbookDownloadURL = selected.EbookDownloadURL;
            draft.Circulation = selected.Circulation;
            draft.Copies.AddRange(selected.Copies);
            editor.TitleField.Text = draft.Title;
            editor.ResourceTypeField.Text = draft.ResourceType;
            editor.AuthorField.Text = draft.Author;
            editor.CategoryField.Text = draft.Category;
            editor.ISBNField.Text = draft.ISBN;
            editor.CallNumberField.Text = draft.CallNumber;
            editor.PublisherField.Text = draft.Publisher;
            editor.PublicationYearField.Text = draft.PublicationYear;
            basicFields.Capture(editor);
            TitleDialog(false);
        }

        private void ReadNew()
        {
            draft.Title = create.TitleField.Text.Trim();
            draft.ResourceType = create.ResourceTypeField.Text.Trim();
            draft.Author = create.AuthorOrEditorField.Text.Trim();
            draft.ISBN = create.ISBNField.Text.Trim();
            draft.CallNumber = create.CallNumberField.Text.Trim();
            draft.Category = create.SubjectField.Text.Trim();
            draft.Publisher = create.PublisherField.Text.Trim();
            draft.PublicationYear = create.PublicationYearField.Text.Trim();
        }

        private void ReadEditor()
        {
            draft.Title = editor.TitleField.Text.Trim();
            draft.ResourceType = editor.ResourceTypeField.Text.Trim();
            draft.Author = editor.AuthorField.Text.Trim();
            draft.Category = editor.CategoryField.Text.Trim();
            draft.ISBN = editor.ISBNField.Text.Trim();
            draft.CallNumber = editor.CallNumberField.Text.Trim();
            draft.Publisher = editor.PublisherField.Text.Trim();
            draft.PublicationYear = editor.PublicationYearField.Text.Trim();
        }

        private void ReadCopyAdded()
        {
            draft.Title = copyAdded.TitleField.Text.Trim();
            draft.ResourceType = copyAdded.ResourceTypeField.Text.Trim();
            draft.Author = copyAdded.AuthorField.Text.Trim();
            draft.Category = copyAdded.CategoryField.Text.Trim();
            draft.ISBN = copyAdded.ISBNField.Text.Trim();
            draft.CallNumber = copyAdded.CallNumberField.Text.Trim();
            draft.Publisher = copyAdded.PublisherField.Text.Trim();
            draft.PublicationYear = copyAdded.PublicationYearField.Text.Trim();
        }

        private void OpenDetails(bool pickCover)
        {
            details.SubtitleField.Text = draft.Subtitle;
            details.EditionField.Text = draft.Edition;
            details.LanguageField.Text = draft.Language;
            details.PagesField.Text = draft.Pages;
            details.PhysicalDescriptionField.Text = draft.PhysicalDescription;
            details.CoverImageField.Text = draft.CoverImage;
            details.EbookDownloadURLField.Text = draft.EbookDownloadURL;
            details.CirculationField.Text = draft.Circulation;
            if (!extraFields.HasChanges) extraFields.Capture(details);
            ShowPanel(details, "Additional title details");
            if (pickCover) ChooseCover();
        }

        private void ReadDetails()
        {
            draft.Subtitle = details.SubtitleField.Text.Trim();
            draft.Edition = details.EditionField.Text.Trim();
            draft.Language = details.LanguageField.Text.Trim();
            draft.Pages = details.PagesField.Text.Trim();
            draft.PhysicalDescription = details.PhysicalDescriptionField.Text.Trim();
            draft.CoverImage = details.CoverImageField.Text.Trim();
            draft.EbookDownloadURL = details.EbookDownloadURLField.Text.Trim();
            draft.Circulation = details.CirculationField.Text.Trim();
        }

        private void SaveDraft()
        {
            if (string.IsNullOrWhiteSpace(draft.Title))
            {
                if (selected == null) { ShowPanel(create, "New catalog title"); create.TitleField.Focus(); }
                else { ShowPanel(editor, "Edit catalog title"); editor.TitleField.Focus(); }
                return;
            }
            if (selected != null && !HasChanges) { ShowCatalog(); return; }
            if (!ConfirmationDialog.Ask(this, selected == null ? "Add title" : "Update title",
                selected == null ? $"Add {draft.Title} to the catalog?" : $"Save changes to {draft.Title}?",
                selected == null ? "Add title" : "Save changes")) return;
            Services.App.Catalog.SaveTitles(new[] { draft });
            Reload();
        }

        private static string Byline(CatalogTitle title) =>
            string.Join(" · ", new[] {title.Title, title.Author}.Where(t => !string.IsNullOrWhiteSpace(t)));

        private void AddCopy()
        {
            using (var dialog = new AddCopyDialog())
            {
                dialog.CopyStatusField.Text = "Available";
                dialog.SelectedTitle.Text = Byline(draft);
                if (DialogBackdrop.Show(this, dialog.ShowDialog) != DialogResult.OK) return;
                var copy = new CatalogCopy { Accession = dialog.AccessionNumberField.Text.Trim(),
                    Shelf = dialog.ShelfOrSectionField.Text.Trim(), Status = dialog.CopyStatusField.Text.Trim() };
                if (copy.Accession.Length == 0) return;
                Services.CatalogService.ValidateCopy(copy.Accession,copy.Shelf,copy.Status);
                if (titles.SelectMany(t=>t.Copies).Concat(draft.Copies).Any(c=>string.Equals(c.Accession,copy.Accession,StringComparison.OrdinalIgnoreCase)))
                    throw new LibraryException("That accession number already exists.");
                draft.Copies.Add(copy);
                copyAdded.Confirmation.Text = "Copy " + copy.Accession + " pending save · " + copy.Shelf + " · " + copy.Status;
            }
            copyAdded.TitleField.Text = draft.Title;
            copyAdded.ResourceTypeField.Text = draft.ResourceType;
            copyAdded.AuthorField.Text = draft.Author;
            copyAdded.CategoryField.Text = draft.Category;
            copyAdded.ISBNField.Text = draft.ISBN;
            copyAdded.CallNumberField.Text = draft.CallNumber;
            copyAdded.PublisherField.Text = draft.Publisher;
            copyAdded.PublicationYearField.Text = draft.PublicationYear;
            ShowPanel(copyAdded, "Edit catalog title");
        }

        private void ArchiveTitle()
        {
            using (var dialog = new ArchiveTitleDialog())
            {
                dialog.SelectedTitle.Text = Byline(selected);
                if (DialogBackdrop.Show(this, dialog.ShowDialog) != DialogResult.OK) return;
            }
            Services.App.Catalog.Archive(selected.Id,true);
            selected.Archived = true;
            archivedResult.Confirmation.Text = selected.Title + " archived · Borrowing history retained";
            archivedResult.TitleAuthorISBNOrAccessionField.Text = selected.Title;
            archivedResult.CategoryField.Text = search.CategoryField.Text;
            ShowPanel(archivedResult, "Catalog");
        }

        private void ShowArchives()
        {
            archives.TitlesGrid.Rows.Clear();
            foreach (var title in titles.Where(t => t.Archived)) AddTitleRow(archives.TitlesGrid, title, "Restore title");
            archives.TitlesGrid.ClearSelection();
            ShowPanel(archives, "Archived titles");
        }

        private void RestoreTitle(CatalogTitle title)
        {
            using (var dialog = new RestoreTitleDialog())
            {
                dialog.SelectedTitle.Text = Byline(title);
                if (DialogBackdrop.Show(this, dialog.ShowDialog) != DialogResult.OK) return;
            }
            Services.App.Catalog.Archive(title.Id,false);
            title.Archived = false;
            ShowCatalog();
        }
    }
}
