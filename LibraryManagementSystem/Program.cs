using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (Array.IndexOf(args, "--setup") >= 0)
            {
                using (var setup = new Services.DatabaseSetup())
                    Environment.ExitCode = setup.ShowDialog() == DialogResult.OK ? 0 : 1;
                return;
            }
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) => MessageBox.Show(
                e.Exception is Models.LibraryException ? e.Exception.Message : "Unable to complete the operation. Refresh and try again.",
                "Library", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Application.Run(new UI.Authentication.LoginForm());
        }
    }
}
