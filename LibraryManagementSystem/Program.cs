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
            if (args.Contains("--member-preview"))
                Application.Run(UI.MainForm.CreateMemberPreview());
            else if (args.Contains("--staff-preview"))
                Application.Run(new UI.MainForm(staffPreview: true));
            else
                Application.Run(new UI.Authentication.LoginForm());
        }
    }
}
