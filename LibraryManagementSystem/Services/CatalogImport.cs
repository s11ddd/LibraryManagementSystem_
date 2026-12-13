using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using System.IO;
using System.IO.Compression;
using System.Xml.Linq;
namespace LibraryManagementSystem.Services
{
    internal static class CatalogImport
    {
        internal static List<CatalogTitle> Read(string path)
        {
            try
            {
                if (new FileInfo(path).Length > 10000000) throw new LibraryException("Choose a file under 10 MB.");
                var rows = Path.GetExtension(path).Equals(".csv", StringComparison.OrdinalIgnoreCase) ? Csv(path) : Workbook(path);
                var list = new List<CatalogTitle>();
                var isbns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                int number = 0;
                foreach (var row in rows)
                {
                    if (++number == 1)
                    {
                        if (!row.Take(4).SequenceEqual(new[] { "Title", "Author", "Category", "ResourceType" }, StringComparer.OrdinalIgnoreCase))
                            throw new LibraryException("Expected Title, Author, Category, ResourceType, ISBN, Publisher, Year.");
                        continue;
                    }
                    if (row.All(string.IsNullOrWhiteSpace)) continue;
                    if (row.Length < 4 || row.Length > 7 || number > 5001) throw new LibraryException("Use 4–7 columns and up to 5000 records.");
                    var t = new CatalogTitle
                    {
                        Title = row[0],
                        Author = row[1],
                        Category = row[2],
                        ResourceType = row[3],
                        ISBN = row.ElementAtOrDefault(4),
                        Publisher = row.ElementAtOrDefault(5),
                        PublicationYear = row.ElementAtOrDefault(6)
                    };
                    try { CatalogService.ValidateTitle(t); }
                    catch (LibraryException e) { throw new LibraryException("Row " + number + ": " + e.Message); }
                    if (!string.IsNullOrEmpty(t.ISBN) && !isbns.Add(t.ISBN)) throw new LibraryException("Duplicate ISBN on row " + number);
                    list.Add(t);
                }
                if (list.Count == 0) throw new LibraryException("No titles found.");
                return list;
            }
            catch (Exception e) when (!(e is LibraryException))
            { throw new LibraryException("Cannot read the file. Check its format and close it in Excel.", e); }
        }

        private static IEnumerable<string[]> Csv(string path)
        {
            using (var reader = new Microsoft.VisualBasic.FileIO.TextFieldParser(path))
            {
                reader.SetDelimiters(",");
                while (!reader.EndOfData) yield return reader.ReadFields();
            }
        }

        private static IEnumerable<string[]> Workbook(string path)
        {
            using (var stream = File.OpenRead(path))
            using (var zip = new ZipArchive(stream))
            {
                XNamespace ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
                XDocument Load(string entry)
                {
                    var part = zip.GetEntry(entry);
                    if (part.Length > 20000000) throw new InvalidDataException();
                    using (var input = part.Open())
                    using (var xml = System.Xml.XmlReader.Create(input, new System.Xml.XmlReaderSettings { MaxCharactersInDocument = 20000000 }))
                        return XDocument.Load(xml);
                }
                var shared = zip.GetEntry("xl/sharedStrings.xml") == null ? new string[0] :
                    Load("xl/sharedStrings.xml").Descendants(ns + "si").Select(x => x.Value).ToArray();
                foreach (var row in Load("xl/worksheets/sheet1.xml").Descendants(ns + "row"))
                {
                    var fields = new string[7];
                    foreach (var cell in row.Elements(ns + "c"))
                    {
                        string reference = (string)cell.Attribute("r");
                        int i = reference[0] - 'A';
                        if (cell.Element(ns + "f") != null) throw new LibraryException("Use values instead of spreadsheet formulas.");
                        if (cell.Value == "") continue;
                        if (i < 0 || i >= 7 || !char.IsDigit(reference[1])) throw new InvalidDataException();
                        fields[i] = ((string)cell.Attribute("t") == "s" ? shared[int.Parse(cell.Value)] : cell.Value).Trim();
                    }
                    yield return fields;
                }
            }
        }
    }
}
