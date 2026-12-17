using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using static LibraryManagementSystem.UI.Surface;

namespace LibraryManagementSystem.Services
{
    internal sealed partial class AdministrationService
    {
        internal void SaveEmployee(int id,string um,string email,string first,string middle,string last,
            string role,string status,string password)
        {
            Require(um.Length>0 && um.All(char.IsDigit),"Enter a numeric ID.");
            Require(first.Length>0 && last.Length>0,"Enter a first and last name.");
            try { Require(new System.Net.Mail.MailAddress(email).Address==email,"Enter a valid email."); }
            catch(FormatException){throw new LibraryException("Enter a valid email.");}
            catch(ArgumentException){throw new LibraryException("Enter a valid email.");}
            Require(role=="Library Staff" || role=="Librarian","Select an employee role.");
            Require(status=="Active" || status=="Inactive","Select a status.");
            Run((db,u)=>{
                Require(id!=u.Id,"You cannot edit your own account.");
                int key=id==0 ? db.CreateAccount(email,AuthenticationService.Hash(password),role,status=="Active")
                              : db.UpdateAccount(id,email,role,status=="Active");
                db.SetEmployee(key,um,first,middle,last);
                return key;
            },Access.Admin);
        }
    }
}

namespace LibraryManagementSystem.UI.Pages
{
    public partial class Administration
    {
        private Sheet adminCard;
        private Button employeeTab,policyTab,createEmployee;
        private Label adminTitle;
        private Panel searchHost,tabDivider;
        private FlowLayoutPanel adminTabs;
        private TextBox employeeSearch;
        private DataGridView adminTable;
        private DataTable employees;
        private bool showingPolicies;

        private void InitializeAdministrationDesk()
        {
            workspace.Dispose();
            heading.Font=Face(37,true);
            Notices.Attach(bell);
            bell.Anchor=AnchorStyles.Left|AnchorStyles.Top;
            employeeTab=Btn("User accounts",()=>ShowAdministration(false),true);
            policyTab=Btn("Borrowing rules",()=>ShowAdministration(true));
            createEmployee=Btn("Add account",()=>EditEmployee(null),true);
            foreach(var tab in new[]{employeeTab,policyTab})
            {
                tab.MinimumSize=new Size(64,40);
                tab.Padding=new Padding(7,0,7,0);
                tab.ForeColor=Cream;
                tab.FlatAppearance.MouseOverBackColor=Wine;
                tab.FlatAppearance.MouseDownBackColor=Wine;
            }
            adminTabs=Buttons(employeeTab,policyTab);
            tabDivider=new Panel{BackColor=Cream};
            createEmployee.MinimumSize=new Size(100,40);
            createEmployee.Padding=new Padding(6,0,6,0);
            Controls.AddRange(new Control[]{adminTabs,tabDivider,createEmployee});
            adminCard=new Sheet{Padding=new Padding(26,22,26,20)};
            Controls.Add(adminCard);
            RoundedCorners.Apply(adminCard,13);
            adminTitle=adminCard.Add(Caption("Employee accounts",19,true),46);
            adminTitle.TextAlign=ContentAlignment.TopLeft;
            employeeSearch=new Circulation.CheckoutInput{Name="employeeSearch",Hint="Search by ID, name or email"};
            searchHost=adminCard.Add(AdminField("Find an employee",employeeSearch),85);
            employeeSearch.TextChanged+=(s,e)=>FilterEmployees();
            SizeChanged+=(s,e)=>ArrangeAdministration();
            ArrangeAdministration();
        }

        private void ArrangeAdministration()
        {
            int pad=ClientSize.Width<850?18:38;
            int width=Math.Max(600,ClientSize.Width-2*pad);
            int x=AutoScrollPosition.X+pad,y=AutoScrollPosition.Y;
            bool tall=ClientSize.Height>=795;
            heading.Location=new Point(x-2,y+(tall?45:28));
            bell.Location=new Point(x+width-60,heading.Top+6);
            adminTabs.Location=new Point(x+6,y+(tall?124:96));
            var size=adminTabs.PreferredSize;
            tabDivider.SetBounds(x,adminTabs.Top+size.Height+9,size.Width+16,2);
            createEmployee.Location=new Point(x+width-createEmployee.Width,adminTabs.Top);
            int top=tabDivider.Bottom+12;
            adminCard.SetBounds(x,top,width,Math.Max(350,ClientSize.Height-(top-y)-(tall?50:24)));
        }

        private void ShowAdministration(bool policies)
        {
            showingPolicies=policies;
            foreach(var b in new[]{employeeTab,policyTab})
            {
                bool active=b==(policies?policyTab:employeeTab);
                b.BackColor=active?Wine:Color.Transparent;
            }
            createEmployee.Visible=searchHost.Visible=!policies;
            adminCard.RowStyles[1].Height=policies?0:95;
            adminTitle.Text=policies?"Borrowing rules":"Employee accounts";
            if(adminTable!=null)
            {
                adminTable.Dispose();
                adminCard.RowStyles.RemoveAt(2);
                adminCard.RowCount=2;
            }
            adminTable=policies?Catalog.CatalogGrid("Member type","Max books","Loan days","Renewals","Daily fine")
                               :Catalog.CatalogGrid("ID","Name","Email","Role","Status");
            var table=adminTable;
            table.RowTemplate.MinimumHeight=58;
            table.DefaultCellStyle.Font=Face(14);
            table.ColumnHeadersDefaultCellStyle.Padding=new Padding(6,10,4,10);
            table.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;
            var weights=policies?new[]{140,100,100,100,115}:new[]{85,125,176,115,92};
            for(int i=0;i<5;i++){
                table.Columns[i].FillWeight=weights[i];
                table.Columns[i].SortMode=DataGridViewColumnSortMode.NotSortable;
            }
            table.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            ChevronColumn(table);
            if(policies)
            {
                foreach(var type in new[]{"Student","Faculty"}){
                    var rules=App.Administration.Policy(type);
                    if(rules.Rows.Count==0)continue;
                    var rule=rules.Rows[0];
                    table.Rows[table.Rows.Add(type,rule[0],rule[1],rule[2],"₱"+((decimal)rule[3]).ToString("N2"))].Tag=rule;
                }
            }
            else
            {
                table.CellFormatting+=(s,e)=>{
                    if(e.ColumnIndex==4 && e.Value as string=="Active")
                        e.CellStyle.ForeColor=e.CellStyle.SelectionForeColor=Color.FromArgb(0,113,72);
                };
                employees=App.Administration.Accounts();
                FilterEmployees();
            }
            void Open(int index)
            {
                if(index<0)return;
                var row=table.Rows[index];
                if(policies)EditPolicy(row.Cells[0].Value.ToString(),(DataRow)row.Tag);
                else EditEmployee((DataRow)row.Tag);
            }
            table.CellClick+=(s,e)=>Open(e.RowIndex);
            table.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Open(table.CurrentCell?.RowIndex??-1);}};
            adminCard.Add(table);
            table.ClearSelection();
            ArrangeAdministration();
        }

        private void FilterEmployees()
        {
            if(employees==null || adminTable==null || showingPolicies)return;
            adminTable.Rows.Clear();
            string query=employeeSearch.Text.Trim();
            foreach(DataRow r in employees.Rows)
            {
                if((string)r["role"]=="Library Member")continue;
                string name=(r["first_name"]+" "+r["last_name"]).Trim();
                string[] keys={r["um_id"].ToString(),name,(string)r["login_email"],
                    r["first_name"]+" "+r["middle_name"]+" "+r["last_name"]};
                if(!keys.Any(k=>k.IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0))continue;
                int i=adminTable.Rows.Add(keys[0],name,keys[2],r["role"],r["status"]);
                adminTable.Rows[i].Tag=r;
            }
            adminTable.ClearSelection();
        }

        private static Panel AdminField(string label,Control input)
        {
            var panel=Field(label,input,6);
            input.Parent.BackColor=input.BackColor;
            panel.Margin=Padding.Empty;
            input.Parent.Height=44;
            return panel;
        }

        private static void AdminRow(Popup dialog,params Panel[] fields)
        {
            for(int i=0;i<fields.Length-1;i++)fields[i].Margin=new Padding(0,0,16,0);
            dialog.Body.Add(Line(fields),74);
        }

        private static Popup Editor(string title,int width,int height)
        {
            var dialog=new Popup(title,width,height);
            dialog.Body.Padding=new Padding(26,0,26,8);
            dialog.Body.Add(new Panel{BackColor=Color.FromArgb(235,207,195)},1);
            return dialog;
        }

        private void SubmitEditor(Popup dialog,string action,Action save,bool policy,Label message=null)
        {
            var feedback=message??Caption("",13);
            dialog.Body.Add(feedback,message==null?20:30);
            void Submit()
            {
                try { save(); }
                catch(LibraryException ex){feedback.ForeColor=Wine;feedback.Text=ex.Message;return;}
                dialog.DialogResult=DialogResult.OK;
            }
            var commit=Btn(action,Submit,true);
            dialog.Shown+=(s,e)=>dialog.ActiveControl=dialog.CancelButton as Control;
            var cancel=Btn("Cancel",dialog.Close);
            if(!policy && dialog.Tag is int key && key==App.Auth.Current.Id)
            {
                commit.Enabled=false;
                feedback.Text="You cannot edit your own account.";
                foreach(var row in dialog.Body.Controls.OfType<TableLayoutPanel>())row.Enabled=false;
            }
            commit.MinimumSize=cancel.MinimumSize=new Size(74,40);
            var footer=Buttons(commit,cancel);
            footer.AutoSize=false;
            footer.FlowDirection=FlowDirection.RightToLeft;
            dialog.Body.Add(footer,40);
            if(DialogBackdrop.Show(this,dialog.ShowDialog,.25)!=DialogResult.OK)return;
            if(!policy)employeeSearch.Clear();
            ShowAdministration(policy);
        }

        private void EditEmployee(DataRow row)
        {
            bool add=row==null;
            int id=add?0:(int)row["account_id"];
            using(var dialog=Editor(add?"Add employee account":"Edit account",712,add?501:417))
            {
                dialog.Tag=id;
                string Value(string key)=>add?"":row[key].ToString();
                TextBox Box(string key,string hint)=>new Circulation.CheckoutInput{Name=key,Hint=hint,Text=Value(key)};
                var um=Box("um_id","Enter student or employee ID");
                var email=Box("login_email","Enter email");
                var first=Box("first_name","Enter first name");
                var middle=Box("middle_name","Optional");
                var last=Box("last_name","Enter last name");
                var role=Options(new[]{"Library Staff","Librarian"},add?"Library Staff":Value("role"));
                var status=Options(new[]{"Active","Inactive"},add?"Active":Value("status"));
                AdminRow(dialog,AdminField("ID",um),AdminField("Email",email));
                AdminRow(dialog,AdminField("First name",first),AdminField("Middle name",middle),AdminField("Last name",last));
                AdminRow(dialog,AdminField("Role",role),AdminField("Status",status));
                TextBox password=null;
                if(add){
                    password=Input();
                    password.Name="temporaryPassword";
                    password.UseSystemPasswordChar=true;
                    AdminRow(dialog,AdminField("Temporary password",password));
                }
                SubmitEditor(dialog,add?"Create account":"Save changes",()=>
                    App.Administration.SaveEmployee(id,um.Text.Trim(),email.Text.Trim(),first.Text.Trim(),middle.Text.Trim(),
                        last.Text.Trim(),role.Text,status.Text,password?.Text),false);
            }
        }

        private void EditPolicy(string type,DataRow rule)
        {
            using(var dialog=Editor(type+" borrowing rules",498,679))
            {
                var fields=new TextBox[5];
                string[] labels={"Maximum books","Loan days","Renewal limit","Daily fine","Maximum fine"};
                for(int i=0;i<5;i++){
                    fields[i]=Input(i<3?rule[i].ToString():"₱"+((decimal)rule[i]).ToString("0.00"));
                    fields[i].Name=rule.Table.Columns[i].ColumnName;
                    AdminRow(dialog,AdminField(labels[i],fields[i]));
                }
                var reserve=Options(new[]{"Allowed","Not allowed"},rule[5].ToString()=="Yes"?"Allowed":"Not allowed");
                var days=Input(rule["pickup_days"].ToString());
                days.Name="pickup_days";
                AdminRow(dialog,AdminField("Reservations",reserve),AdminField("Pickup period (days)",days));
                var hint=Caption("",13);
                void UpdateHint(){
                    hint.ForeColor=Ink;
                    hint.Text=int.TryParse(days.Text,out int n) && n>0 && n<=3650
                        ? "The "+(24*n)+" hours start when the copy is ready for pickup."
                        : "Enter a pickup period of 1 to 3650 days.";
                }
                days.TextChanged+=(s,e)=>UpdateHint();
                UpdateHint();
                SubmitEditor(dialog,"Update rules",()=>{
                    var values=fields.Select(f=>f.Text.Trim().TrimStart('₱')).ToList();
                    values.Add(reserve.Text=="Allowed"?"Yes":"No");
                    values.Add(rule["allowed_balance"].ToString());
                    values.Add(days.Text.Trim());
                    App.Administration.SavePolicy(type,values.ToArray());
                },true,hint);
            }
        }
    }
}
