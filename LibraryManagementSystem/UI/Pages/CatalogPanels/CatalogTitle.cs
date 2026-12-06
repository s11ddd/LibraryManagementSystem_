using System.Collections.Generic;

namespace LibraryManagementSystem.UI.Pages.CatalogPanels
{
    public sealed class CatalogTitle
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public string ISBN { get; set; }
        public string ResourceType { get; set; }
        public string CallNumber { get; set; }
        public string Publisher { get; set; }
        public string PublicationYear { get; set; }
        public string Subtitle { get; set; }
        public string Edition { get; set; }
        public string Language { get; set; }
        public string Pages { get; set; }
        public string PhysicalDescription { get; set; }
        public string CoverImage { get; set; }
        public string EbookDownloadURL { get; set; }
        public string Circulation { get; set; }
        public bool Archived { get; set; }
        public List<CatalogCopy> Copies { get; } = new List<CatalogCopy>();
    }

    public sealed class CatalogCopy
    {
        public string Accession { get; set; }
        public string Shelf { get; set; }
        public string Status { get; set; }
    }
}
