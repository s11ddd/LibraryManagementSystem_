using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        private readonly List<CatalogTitle> titles = new List<CatalogTitle>();
        private IEnumerable<CatalogCopy> Copies => titles.SelectMany(t=>t.Copies);
        private DataRow CurrentLoan(int copy) => Rows("loans").FirstOrDefault(r=>(int)r["copy_id"]==copy && r.IsNull("returned_at"));
        private CatalogTitle Title(int id) => titles.FirstOrDefault(t=>t.Id==id) ?? throw new LibraryException("Title not found.");

        private static CatalogTitle Metadata(CatalogTitle t) => new CatalogTitle {
            Id=t.Id, Title=t.Title, Author=t.Author, Category=t.Category, ISBN=t.ISBN??"",
            ResourceType=t.ResourceType, CallNumber=t.CallNumber??"", Publisher=t.Publisher??"",
            PublicationYear=t.PublicationYear??"", Subtitle=t.Subtitle??"", Edition=t.Edition??"",
            Language=t.Language??"", Pages=t.Pages??"", PhysicalDescription=t.PhysicalDescription??"",
            CoverImage=t.CoverImage??"", EbookDownloadURL=t.EbookDownloadURL??"",
            Circulation=t.Circulation=="Reference"?"Reference":"Circulating", Archived=t.Archived
        };

        private static CatalogTitle CloneTitle(CatalogTitle title)
        {
            var result=Metadata(title);
            foreach (var c in title.Copies) result.Copies.Add(new CatalogCopy {
                CopyId=c.CopyId, Accession=c.Accession, Shelf=c.Shelf, Status=c.Status });
            return result;
        }

        private void SeedTitle(string title,string author,string shelf,int first,int count,string category="Fiction")
        {
            var book=new CatalogTitle {Title=title,Author=author,Category=category,ResourceType="Book"};
            for (int i=0;i<count;i++) book.Copies.Add(new CatalogCopy {
                Accession="ACC-"+(first+i).ToString("00000"), Shelf=shelf, Status="Available" });
            if (title=="Noli Me Tangere") book.PublicationYear="1887";
            SaveTitle(book);
        }

        internal List<CatalogTitle> Catalog(bool activeOnly)
        {
            var result=titles.Where(t=>!activeOnly||!t.Archived).Select(CloneTitle).ToList();
            foreach (var c in result.SelectMany(t=>t.Copies))
            {
                c.Verified=Find("stock",c.CopyId)["verified"] as DateTime?;
                if (CurrentLoan(c.CopyId)!=null) c.Status="Borrowed";
                else if (HeldCopy(c.CopyId)!=null) c.Status="Reserved";
            }
            return result;
        }

        internal int SaveTitle(CatalogTitle t)
        {
            if (!string.IsNullOrEmpty(t.ISBN) && titles.Any(x=>x.Id!=t.Id && Same(x.ISBN,t.ISBN)))
                throw new LibraryException("ISBN already exists.");
            var book=Metadata(t);
            if (t.Id==0)
            {
                book.Id=titles.Count+1;
                titles.Add(book);
                data.Tables["catalogDates"].Rows.Add(book.Id,Today);
            }
            else
            {
                var old=Title(t.Id);
                book.Copies.AddRange(old.Copies);
                titles[titles.IndexOf(old)]=book;
            }
            foreach (var c in t.Copies.Where(x=>x.CopyId==0))
            {
                if (Copies.Any(x=>Same(x.Accession,c.Accession))) throw new LibraryException("Accession already exists.");
                int id=Copies.Count()+1;
                book.Copies.Add(new CatalogCopy { CopyId=id, Accession=c.Accession, Shelf=c.Shelf, Status=c.Status });
                data.Tables["stock"].Rows.Add(id,Today,null);
            }
            return book.Id;
        }

        internal DataRow LockTitle(int id)
        {
            var t=Title(id);
            return Table("title_id archived_at reference_only").Rows.Add(id,t.Archived?(object)Today:null,t.Circulation=="Reference");
        }

        internal bool InUse(int id) => Title(id).Copies.Any(c=>CurrentLoan(c.CopyId)!=null) || FirstReservation(id)!=null;
        internal int Archive(int id,bool archive) { Title(id).Archived=archive; return id; }

        internal DataRow Copy(string accession)
        {
            var t=titles.FirstOrDefault(x=>x.Copies.Any(c=>Same(c.Accession,accession)))
                ?? throw new LibraryException("Check the accession number.");
            var copy=t.Copies.First(c=>Same(c.Accession,accession));
            return Table("title_id title archived_at reference_only copy_id shelf condition loan_id accession_number").Rows.Add(
                t.Id,t.Title,t.Archived?(object)Today:null,t.Circulation=="Reference",copy.CopyId,copy.Shelf,copy.Status,
                CurrentLoan(copy.CopyId)?["loan_id"],copy.Accession);
        }

        internal int Verify(int id,string shelf,string status,int user)
        {
            if (HeldCopy(id)!=null) throw new LibraryException("This copy is reserved for pickup.");
            var copy=Copies.Single(c=>c.CopyId==id);
            copy.Shelf=shelf;
            copy.Status=status;
            Find("stock",id)["verified"]=DateTime.Now;
            return id;
        }
    }
}
