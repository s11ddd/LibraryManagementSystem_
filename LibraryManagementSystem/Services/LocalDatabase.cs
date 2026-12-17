using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using MySql.Data.MySqlClient;

namespace LibraryManagementSystem.Services
{
    internal static class LocalDatabase
    {
        private static readonly string Folder = Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), "LibraryManagementSystem");
        private static readonly string FileName = Path.Combine(Folder, "mysql-v2.bin");

        internal static string Settings()
        {
            if (!File.Exists(FileName))
                throw new LibraryException("Run the local database setup (--setup) before signing in.");
            try {
                return Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(FileName),
                    null, DataProtectionScope.CurrentUser));
            } catch (Exception e) when (e is CryptographicException || e is IOException) {
                throw new LibraryException("Unable to read the MySQL settings for this Windows account.", e);
            }
        }

        private static string Connection(string user, string password)
        {
            return new MySqlConnectionStringBuilder {
                Server="127.0.0.1", Port=3306, Database="librarymanagementsystem",
                UserID=user, Password=password, SslMode=MySqlSslMode.Required,
                ConnectionTimeout=5, Pooling=false
            }.ConnectionString;
        }

        private static void Execute(MySqlConnection db, string text)
        {
            using (var cmd = new MySqlCommand(text, db)) cmd.ExecuteNonQuery();
        }

        // No root password is saved. Use a separate local principal with schema-scoped grants.
        internal static void Configure(string password)
        {
            if (File.Exists(FileName)) return;
            Directory.CreateDirectory(Folder);
            using (var db = new MySqlConnection(Connection("root",password)))
            {
                db.Open();
                using (var cmd = new MySqlCommand(@"SELECT u.um_id,p.cash_received,a.amount
                    FROM UserAccount u, Payment p, PaymentAllocation a LIMIT 0",db)) cmd.ExecuteNonQuery();
                var user="lms_"+Guid.NewGuid().ToString("N").Substring(0,12);
                var principal="'"+user+"'@'localhost'";
                var secret=AuthenticationService.Generate()+AuthenticationService.Generate()+"aA1!";
                // Only generated hex and Base64 characters are used in these account statements.
                Execute(db,"CREATE USER "+principal+" IDENTIFIED BY '"+secret+"' REQUIRE SSL");
                try {
                    Execute(db,"GRANT SELECT, INSERT, UPDATE ON librarymanagementsystem.* TO "+principal);
                    Execute(db,"GRANT DELETE ON librarymanagementsystem.TitleCredit TO "+principal);
                    var settings=Connection(user,secret);
                    using(var test=new MySqlConnection(settings)) test.Open();
                    var bytes=ProtectedData.Protect(Encoding.UTF8.GetBytes(settings),null,DataProtectionScope.CurrentUser);
                    using(var file=new FileStream(FileName,FileMode.CreateNew,FileAccess.Write)) file.Write(bytes,0,bytes.Length);
                } catch {
                    Execute(db,"DROP USER "+principal);
                    throw;
                }
            }
        }
    }

    internal sealed class DatabaseSetup : Form
    {
        private static readonly string[] Emails={
            "s.ochavillo.146096.tc@umindanao.edu.ph",
            "j.landim.146068.tc@umindanao.edu.ph",
            "r.torres.146134.tc@umindanao.edu.ph"
        };
        private readonly TextBox[] inputs=new TextBox[4];
        private readonly Button save=new Button();
        private readonly Label status=new Label();

        internal DatabaseSetup()
        {
            Text="Library Management System — Local MySQL setup";
            Font=new Font("Segoe UI",10);
            BackColor=Color.FloralWhite;
            StartPosition=FormStartPosition.CenterScreen;
            FormBorderStyle=FormBorderStyle.FixedDialog;
            MaximizeBox=false;
            ClientSize=new Size(590,475);
            Controls.Add(new Label {Text="MySQL 8  ·  127.0.0.1:3306  ·  librarymanagementsystem",
                Left=24,Top=16,Width=550,Height=26,Font=new Font(Font,FontStyle.Bold)});
            var labels=new[]{"MySQL root password (used once, never saved)",
                "Librarian    "+Emails[0],"Library Staff    "+Emails[1],"Faculty    "+Emails[2]};
            for(int i=0;i<inputs.Length;i++){
                Controls.Add(new Label{Text=labels[i],Left=24,Top=54+i*70,Width=540,Height=23});
                inputs[i]=new TextBox{Left=24,Top=79+i*70,Width=540,UseSystemPasswordChar=true};
                Controls.Add(inputs[i]);
            }
            status.SetBounds(24,336,540,70);
            status.Text="Choose three different temporary passwords (10+ characters). Each account must change its password on first sign-in. No sample data will be imported.";
            save.SetBounds(274,415,290,40);
            save.Text="Connect and create three accounts";
            save.BackColor=Color.FromArgb(112,31,56);
            save.ForeColor=Color.White;
            save.Click+=Save;
            Controls.AddRange(new Control[]{status,save});
            FormClosing+=(s,e)=>{if(!save.Enabled && DialogResult!=DialogResult.OK)e.Cancel=true;};
        }

        private async void Save(object sender,EventArgs args)
        {
            var values=inputs.Select(t=>t.Text).ToArray();
            var fields=new[]{"MySQL root","Librarian","Library Staff","Faculty"};
            for(int i=0;i<values.Length;i++){
                int duplicate=Array.IndexOf(values,values[i],0,i);
                if(string.IsNullOrWhiteSpace(values[i]))
                    status.Text="Enter the "+fields[i]+" password.";
                else if(i>0 && values[i].Length<10)
                    status.Text=fields[i]+" password is too short. Use at least 10 characters.";
                else if(duplicate>=0)
                    status.Text="Choose a different "+fields[i]+" password. It matches the "+fields[duplicate]+" password.";
                else continue;
                inputs[i].Focus();
                return;
            }
            save.Enabled=false;
            status.Text="Checking MySQL and creating the accounts…";
            try {
                await System.Threading.Tasks.Task.Run(()=>{
                    var hashes=values.Skip(1).Select(p=>AuthenticationService.Hash(p)).ToArray();
                    if(string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("LIBRARY_MYSQL")) && string.IsNullOrWhiteSpace(System.Configuration.ConfigurationManager.ConnectionStrings["LibraryDatabase"]?.ConnectionString)) LocalDatabase.Configure(values[0]);
                    new Data.MySqlHelper().Run(db=>db.SetupAccounts(Emails,hashes));
                });
                foreach(var input in inputs) input.Clear();
                MessageBox.Show(this,"Connected. Three UM sign-ins verified. Use your temporary passwords at first login.","Setup complete");
                DialogResult=DialogResult.OK;
            } catch(MySqlException ex) {
                status.Text="MySQL error "+ex.Number+". Check the root password, server and schema_v2 installation.";
            } catch(LibraryException ex) {
                status.Text=ex.Message;
            } catch(Exception) {
                status.Text="Setup failed. Check the local Windows profile and MySQL settings.";
            } finally { save.Enabled=true; }
        }
    }
}

