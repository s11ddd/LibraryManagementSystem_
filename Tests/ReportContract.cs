using System;
using System.Linq;
using System.IO;
using System.Security.Cryptography;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Services;

// Compare headers, rows, totals and detail fields across implementations.
static class ReportContract
{
    private static void Write(BinaryWriter writer, string[] fields)
    {
        writer.Write(fields.Length);
        foreach (var field in fields) writer.Write(field ?? "");
    }

    static int Main()
    {
        Environment.SetEnvironmentVariable("LIBRARY_MYSQL", "InvalidFixtureOption=true");
        var db = new Repository();
        var today = DateTime.Today;
        // OCP - Exercise a new definition without adding a production menu item.
        var sample = new ReportDefinition("Members", "Member count",
            reader => reader.Add(reader.Rows("people").Count().ToString()), "Members");
        var count = ReportReader.Build(db, sample, today, today).Lines.Single().Single();
        if (count != db.Members().Rows.Count.ToString()) throw new Exception("Custom report failed.");

        foreach (var item in ReportRows.Headers.OrderBy(h => h.Key))
        using (var stream = new MemoryStream())
        using (var writer = new BinaryWriter(stream))
        using (var hash = SHA256.Create())
        {
            Write(writer, item.Value);
            foreach (var start in new[] { today.AddYears(-2), today, today.AddDays(1) })
            {
                var rows = db.ReadReport(item.Key, start, start > today ? start : today);
                writer.Write(rows.TotalRow);
                writer.Write(rows.Lines.Count);
                foreach (var line in rows.Lines)
                {
                    if (line.Length != item.Value.Length) throw new Exception(item.Key);
                    Write(writer, line);
                }
                foreach (var detail in rows.Details.OrderBy(d => d.Key))
                {
                    writer.Write(detail.Key);
                    Write(writer, detail.Value);
                }
            }
            writer.Flush();
            Console.WriteLine(item.Key + " " + Convert.ToBase64String(hash.ComputeHash(stream.ToArray())));
        }
        return 0;
    }
}
