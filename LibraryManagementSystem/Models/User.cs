using System;

namespace LibraryManagementSystem.Models
{
    internal sealed class LibraryException : Exception
    {
        internal LibraryException(string message, Exception inner = null) : base(message, inner) { }
    }

    internal static class DiagnosticLog
    {
        internal static string Path => System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LibraryManagementSystem", "diagnostics.log");

        internal static void Write(Exception error)
        {
            try
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path));
                System.IO.File.AppendAllText(Path,
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + Environment.NewLine +
                    error + Environment.NewLine + Environment.NewLine);
            }
            catch { }
        }
    }

    internal sealed class User
    {
        internal int Id { get; }
        internal string Role { get; }
        internal int MemberId { get; }
        internal bool Temporary { get; }

        internal User(int id, string role, int memberId, bool temporary)
        {
            Id = id;
            Role = role;
            MemberId = memberId;
            Temporary = temporary;
        }
    }
}
