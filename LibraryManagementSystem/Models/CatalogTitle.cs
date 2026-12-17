using System.Collections.Generic;

namespace LibraryManagementSystem.Models
{
    public sealed class CatalogTitle
    {
        internal int Id { get; set; }
        internal int ImportedCopies { get; set; }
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
#if UI_PREVIEW
        internal System.DateTime? Verified { get; set; }
#endif
        internal int CopyId { get; set; }
        public string Accession { get; set; }
        public string Shelf { get; set; }
        public string Status { get; set; }
    }
}
