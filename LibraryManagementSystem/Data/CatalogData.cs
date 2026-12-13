using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        internal List<CatalogTitle> Catalog(bool activeOnly)
        {
            var records = Query(@"SELECT t.*,p.name publisher,g.name category,
                (SELECT GROUP_CONCAT(display_name ORDER BY credit_order SEPARATOR '; ') FROM TitleCredit
                 JOIN Contributor USING(contributor_id) WHERE title_id=t.title_id) author
                FROM Title t JOIN Category g USING(category_id) LEFT JOIN Publisher p USING(publisher_id)
                WHERE @p0=0 OR archived_at IS NULL ORDER BY t.title", activeOnly);
            var titles = records.AsEnumerable().ToDictionary(r => (int)r["title_id"], r => new CatalogTitle
            {
                Id = (int)r["title_id"],
                Title = (string)r["title"],
                Author = r["author"].ToString(),
                Category = (string)r["category"],
                Publisher = r["publisher"].ToString(),
                ISBN = r["isbn"].ToString(),
                CallNumber = r["call_number"].ToString(),
                ResourceType = (string)r["resource_type"],
                PublicationYear = r["published_year"].ToString(),
                Subtitle = r["subtitle"].ToString(),
                Edition = r["edition"].ToString(),
                Language = r["language"].ToString(),
                Pages = r["page_count"].ToString(),
                PhysicalDescription = r["description"].ToString(),
                CoverImage = r["cover_uri"].ToString(),
                EbookDownloadURL = r["download_uri"].ToString(),
                Circulation = Convert.ToBoolean(r["reference_only"]) ? "Reference" : "Circulating",
                Archived = !r.IsNull("archived_at")
            });
            foreach (DataRow r in Query(@"SELECT c.*,IF(l.loan_id IS NULL,c.condition,'Borrowed') availability
                FROM BookCopy c LEFT JOIN Loan l ON l.open_copy=c.copy_id ORDER BY accession_number").Rows)
                if (titles.TryGetValue((int)r["title_id"], out var t))
                    t.Copies.Add(new CatalogCopy
                    {
                        CopyId = (int)r["copy_id"],
                        Accession = (string)r["accession_number"],
                        Shelf = (string)r["shelf"],
                        Status = (string)r["availability"]
                    });
            return titles.Values.ToList();
        }

        internal DataRow LockTitle(int id) => One(@"SELECT * FROM Title WHERE title_id=@p0 FOR UPDATE", id);

        internal bool InUse(int id) => Query(@"SELECT BookCopy.copy_id FROM BookCopy JOIN Loan ON BookCopy.copy_id=open_copy
            WHERE title_id=@p0 UNION ALL SELECT reservation_id FROM Reservation WHERE pending_title=@p0", id).Rows.Count > 0;

        internal int Archive(int id, bool archive) =>
            Execute("UPDATE Title SET archived_at=IF(@p1,NOW(),NULL) WHERE title_id=@p0", id, archive);

        internal int SaveTitle(CatalogTitle t)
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
                Execute("INSERT INTO Contributor(display_name) VALUES(@p0) ON DUPLICATE KEY UPDATE display_name=display_name", author);
                Execute(@"INSERT INTO TitleCredit SELECT @p0,contributor_id,'Author',@p1 FROM Contributor WHERE display_name=@p2", id, ++order, author);
            }
            foreach (var copy in t.Copies.Where(x => x.CopyId == 0))
                Execute(@"INSERT INTO BookCopy(title_id,accession_number,shelf,`condition`,acquired_on,withdrawn_at)
                    VALUES(@p0,@p1,@p2,@p3,CURDATE(),IF(@p3='Withdrawn',NOW(),NULL))", id, copy.Accession, copy.Shelf, copy.Status);
            return id;
        }

        internal DataRow Copy(string accession)
        {
            var title = One("SELECT title_id FROM BookCopy WHERE accession_number=@p0", accession);
            LockTitle((int)title[0]);
            return One(@"SELECT c.*,t.title,t.archived_at,t.reference_only,l.loan_id FROM BookCopy c JOIN Title t USING(title_id)
                LEFT JOIN Loan l ON l.open_copy=c.copy_id WHERE c.accession_number=@p0 FOR UPDATE", accession);
        }

        internal int Verify(int id, string shelf, string status, int user)
        {
            Execute(@"UPDATE BookCopy SET shelf=@p1,`condition`=@p2,withdrawn_at=IF(@p2='Withdrawn',NOW(),NULL) WHERE copy_id=@p0", id, shelf, status);
            return Execute(@"INSERT INTO StockCheck(copy_id,verified_by,observed_shelf,observed_condition) VALUES(@p0,@p1,@p2,@p3)", id, user, shelf, status);
        }
    }
}
