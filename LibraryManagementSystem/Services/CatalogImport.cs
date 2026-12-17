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
        // Match the catalog form labels and the original compact headers.
        private static Dictionary<string, int> Columns(string[] header)
        {
            var columns = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var required = new[] { "Title", "Author", "Category", "ResourceType" };
            var allowed = new HashSet<string>(required, StringComparer.OrdinalIgnoreCase)
                { "ISBN", "CallNumber", "Publisher", "Year", "NumberOfCopies" };
            for (int i = 0; i < header.Length; i++)
            {
                string key = (header[i] ?? "").Trim().Replace(" ", "");
                if (key.Length == 0) continue;
                if (key.Equals("PublicationYear", StringComparison.OrdinalIgnoreCase)) key = "Year";
                if (key.Equals("Copies", StringComparison.OrdinalIgnoreCase)) key = "NumberOfCopies";
                if (!allowed.Contains(key)) throw new LibraryException("Unknown column: " + header[i]);
                if (columns.ContainsKey(key)) throw new LibraryException("Duplicate column: " + header[i]);
                columns.Add(key, i);
            }
            if (!required.All(columns.ContainsKey))
                throw new LibraryException("Include Title, Author, Category and Resource type in the first row.");
            return columns;
        }

        internal static List<CatalogTitle> Read(string path)
        {
            try
            {
                if (new FileInfo(path).Length > 10000000) throw new LibraryException("Choose a file under 10 MB.");
                var rows = Path.GetExtension(path).Equals(".csv", StringComparison.OrdinalIgnoreCase) ? Csv(path) : Workbook(path);
                var list = new List<CatalogTitle>();
                var isbns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                Dictionary<string, int> columns = null;
                int number = 0;
                foreach (var row in rows)
                {
                    if (++number == 1)
                    {
                        columns = Columns(row);
                        continue;
                    }
                    if (row.All(string.IsNullOrWhiteSpace)) continue;
                    if (list.Count >= 5000) throw new LibraryException("Import up to 5,000 titles at a time.");
                    for (int i = 0; i < row.Length; i++)
                        if (!string.IsNullOrWhiteSpace(row[i]) && !columns.ContainsValue(i))
                            throw new LibraryException("Row " + number + ": A value has no column heading.");

                    string Field(string key) => columns.TryGetValue(key, out int index)
                        ? row.ElementAtOrDefault(index)?.Trim() : null;
                    int copies = 0;
                    if (columns.ContainsKey("NumberOfCopies") &&
                        (!int.TryParse(Field("NumberOfCopies"), out copies) || copies < 0 || copies > 9999))
                        throw new LibraryException("Row " + number + ": Enter a whole number of copies from 0 to 9,999.");
                    var t = new CatalogTitle
                    {
                        Title = Field("Title"),
                        Author = Field("Author"),
                        Category = Field("Category"),
                        ResourceType = Field("ResourceType"),
                        ISBN = Field("ISBN"),
                        CallNumber = Field("CallNumber"),
                        Publisher = Field("Publisher"),
                        PublicationYear = Field("Year"),
                        ImportedCopies = copies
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
                    var fields = new string[9];
                    foreach (var cell in row.Elements(ns + "c"))
                    {
                        string reference = (string)cell.Attribute("r");
                        int i = reference[0] - 'A';
                        if (cell.Element(ns + "f") != null) throw new LibraryException("Use values instead of spreadsheet formulas.");
                        if (cell.Value == "") continue;
                        if (i < 0 || i >= fields.Length || !char.IsDigit(reference[1])) throw new InvalidDataException();
                        fields[i] = ((string)cell.Attribute("t") == "s" ? shared[int.Parse(cell.Value)] : cell.Value).Trim();
                    }
                    yield return fields;
                }
            }
        }
    }
}
