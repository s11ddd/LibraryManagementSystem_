using System;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        private int WriteTitle(CatalogTitle t)
        {
            Execute("INSERT INTO Category(name) VALUES(@p0) ON DUPLICATE KEY UPDATE name=name", t.Category);
            if (!string.IsNullOrWhiteSpace(t.Publisher))
                Execute("INSERT INTO Publisher(name) VALUES(@p0) ON DUPLICATE KEY UPDATE name=name", t.Publisher);
            const string fields = @"title=@p0, subtitle=@p1, isbn=NULLIF(@p2,''), call_number=@p3,
                publisher_id=(SELECT publisher_id FROM Publisher WHERE name=@p4),
                category_id=(SELECT category_id FROM Category WHERE name=@p5), published_year=NULLIF(@p6,''),
                edition=@p7,language=@p8,page_count=NULLIF(@p9,''),description=@p10,resource_type=@p11,
                reference_only=@p12,cover_uri=@p13,download_uri=@p14";
            int inserted = Execute(t.Id == 0 ? "INSERT INTO Title SET " + fields : "UPDATE Title SET " + fields + " WHERE title_id=@p15",
                t.Title, t.Subtitle, t.ISBN, t.CallNumber, t.Publisher ?? "", t.Category, t.PublicationYear, t.Edition, t.Language, t.Pages,
                t.PhysicalDescription, t.ResourceType, t.Circulation == "Reference", t.CoverImage, t.EbookDownloadURL, t.Id);
            int id = t.Id == 0 ? inserted : t.Id;
            Execute("DELETE FROM TitleCredit WHERE title_id=@p0 AND credit_role='Author'", id);
            int order = 0;
            foreach (string author in t.Author.Split(';').Select(x => x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                if(Query("SELECT contributor_id FROM Contributor WHERE display_name=@p0 LIMIT 1",author).Rows.Count==0)
                    Execute("INSERT INTO Contributor(display_name) VALUES(@p0)", author);
                Execute(@"INSERT INTO TitleCredit SELECT @p0,contributor_id,'Author',@p1 FROM Contributor WHERE display_name=@p2 ORDER BY contributor_id LIMIT 1", id, ++order, author);
            }

            return id;
        }

        private int InsertCopy(int title,string accession,string shelf,string status)
        {
            return Execute(@"INSERT INTO BookCopy(title_id,accession_number,shelf,`condition`,acquired_on,withdrawn_at)
                VALUES(@p0,@p1,@p2,@p3,CURDATE(),IF(@p3='Withdrawn',NOW(),NULL))",
                title,accession,shelf??"",status=="Pending verification"?"Pending":status);
        }
    }
}
