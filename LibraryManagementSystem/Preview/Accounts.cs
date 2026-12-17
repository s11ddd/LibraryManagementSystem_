using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
#if TEST_FIXTURES
        internal DataRow Login(string email) => Rows("users").FirstOrDefault(r =>
            Same((string)r["login_email"],email) && (string)r["status"]=="Active");

        internal bool Active(User user)
        {
            var row = Find("users",user.Id);
            return (string)row["status"]=="Active" && !(bool)row["must_change"]
                && (string)row["role"]==user.Role && (row.IsNull("member_id") ? 0 : (int)row["member_id"])==user.MemberId;
        }

        internal void ChangePassword(int id,string hash,string previous)
        {
            var row = Find("users",id);
            if (!(bool)row["must_change"] || (string)row["password_hash"]!=previous)
                throw new LibraryException("Sign in again.");
            row["password_hash"] = hash;
            row["must_change"] = false;
        }

#else
        internal bool Active(User user)
        {
            var account=Find("users",user.Id);
            return (string)account["status"]=="Active" && (string)account["role"]==user.Role &&
                !(bool)account["must_change"] && (account.IsNull("member_id")?0:(int)account["member_id"])==user.MemberId;
        }

#endif

        private void UniqueEmail(string email,int except)
        {
#if !TEST_FIXTURES
            if (!Services.AuthenticationService.IsUniversityEmail(email))
                throw new LibraryException(Services.AuthenticationService.EmailGuidance);
#endif
            if (Rows("users").Any(r => (int)r[0]!=except && Same((string)r[1],email)))
                throw new LibraryException("This email is already registered.");
        }

        internal int CreateAccount(string name,string hash,string role,bool enabled,int? member=null,string display=null)
        {
            UniqueEmail(name,0);
            int id = connection==null ? NextId("users") : Execute(@"INSERT INTO UserAccount
                (login_email,display_name,password_hash,role,enabled,member_id,must_change,um_id)
                VALUES(@p0,@p1,@p2,@p3,@p4,@p5,1,@p6)",name,display??name,hash,role,enabled,member,
                member.HasValue?Find("people",member.Value)["card_number"]:null);
            data.Tables["users"].Rows.Add(id,name,role,enabled?"Active":"Inactive",hash,member,true);
            return id;
        }

        internal DataTable Accounts() => data.Tables["users"].DefaultView.ToTable(false,
            "account_id","login_email","role","status","um_id","first_name","middle_name","last_name");

        internal void SetEmployee(int id,string um,string first,string middle,string last)
        {
            if(Rows("users").Any(r=>(int)r[0]!=id && Same(r["um_id"].ToString(),um)))
                throw new LibraryException("This ID is already registered.");
            var row=Find("users",id);
            if(connection!=null)Execute("UPDATE UserAccount SET um_id=@p1,display_name=@p2 WHERE account_id=@p0",
                id,um,string.Join(" ",new[]{first,middle,last}.Where(s=>!string.IsNullOrWhiteSpace(s))));
            row["um_id"]=um;
            row["first_name"]=first;
            row["middle_name"]=middle;
            row["last_name"]=last;
        }

        internal int UpdateAccount(int id,string email,string role,bool enabled)
        {
            var row = Find("users",id);
            if (row.IsNull("member_id") != (role!="Library Member")) throw new LibraryException("Keep the member login linked.");
            UniqueEmail(email,id);
            if (!row.IsNull("member_id")) Find("people",(int)row["member_id"])["email"]=email;
            if(connection!=null){
                Execute("UPDATE UserAccount SET login_email=@p1,role=@p2,enabled=@p3 WHERE account_id=@p0",id,email,role,enabled);
                if(!row.IsNull("member_id")) Execute("UPDATE Member SET email=@p1 WHERE member_id=@p0",row["member_id"],email);
            }
            row["login_email"]=email;
            row["role"]=role;
            row["status"]=enabled?"Active":"Inactive";
            return id;
        }

        private DataRow Rule(string type) => Rows("rules").FirstOrDefault(r=>Same((string)r["type_name"],type));
        internal DataTable Policy(string type)
        {
            var result=data.Tables["rules"].Clone();
            var row=Rule(type);
            if (row!=null) result.Rows.Add(row.ItemArray);
            result.Columns.Remove("type_name");
            return result;
        }

        internal int SavePolicy(string type,int max,int days,int renew,decimal rate,decimal cap,bool reserve,decimal limit,int? pickupDays=null)
        {
            if(connection!=null)
            {
                if(!hasPickupDays && pickupDays.GetValueOrDefault(1)!=1)
                    throw new LibraryException("Run Database/upgrade_pickup_days.sql before changing the pickup period.");
                var sql=@"UPDATE MemberType SET max_loans=@p1, loan_days=@p2,max_renewals=@p3,
                    daily_fine=@p4,fine_cap=@p5,can_reserve=@p6,allowed_balance=@p7";
                if(hasPickupDays)sql+=", pickup_days=COALESCE(@p8,pickup_days)";
                if(Rule(type)==null)throw new LibraryException("Member type not found.");
                Execute(sql+" WHERE type_name=@p0",type,max,days,renew,rate,cap,reserve,limit,pickupDays);
            }
            return LoadPolicy(type,max,days,renew,rate,cap,reserve,limit,pickupDays);
        }

        private int LoadPolicy(string type,int max,int days,int renew,decimal rate,decimal cap,bool reserve,decimal limit,int? pickupDays)
        {
            var row=Rule(type) ?? data.Tables["rules"].Rows.Add();
            row.ItemArray=new object[]{max,days,renew,rate,cap,reserve?"Yes":"No",limit,type,pickupDays ?? (row["pickup_days"] as int? ?? 1)};
            return 1;
        }

        // Check both member records and staff logins before writing either table.
        internal string MemberConflict(MemberDetails m)
        {
            var others = Rows("people").Where(r => (int)r[0] != m.Id);
            var accounts = Rows("users").Where(r => r.IsNull("member_id") || (int)r["member_id"] != m.Id);
            bool idUsed = others.Any(r => Same(r["card_number"].ToString(), m.MemberId))
                || accounts.Any(r => Same(r["um_id"].ToString(), m.MemberId));
            bool emailUsed = others.Any(r => Same(r["email"].ToString(), m.Email))
                || accounts.Any(r => Same(r["login_email"].ToString(), m.Email));
            if (idUsed && emailUsed) return "This school ID and email address are already in use.";
            if (idUsed) return "This school ID is already in use. Enter a different school ID.";
            if (emailUsed) return "This email address is already in use. Enter a different UM email.";
            return null;
        }

        internal int SaveMember(MemberDetails m,DateTime registered,DateTime expires)
        {
            if (Rule(m.MemberType)==null) throw new LibraryException("Choose a valid member type.");
            if (Rows("people").Any(r=>(int)r[0]!=m.Id && Same((string)r["card_number"],m.MemberId)))
                throw new LibraryException("This school ID is already registered.");
            int id=m.Id==0 ? NextId("people") : m.Id;
            if(connection!=null){
                const string fields=@"card_number=@p0,full_name=@p1,member_type_id=(SELECT member_type_id FROM MemberType WHERE type_name=@p2),
                    email=@p3,phone=@p4,address=@p5,registered_on=@p6,expires_on=@p7,status=@p8";
                int inserted=Execute(m.Id==0?"INSERT INTO Member SET "+fields:"UPDATE Member SET "+fields+" WHERE member_id=@p9",
                    m.MemberId,m.FullName,m.MemberType,m.Email,m.ContactNumber,m.Address,registered,expires,m.Id==0?"Active":m.Status,m.Id);
                if(m.Id==0)id=inserted;
                else Execute("UPDATE UserAccount SET login_email=@p1,um_id=@p2,display_name=@p3 WHERE member_id=@p0",id,m.Email,m.MemberId,m.FullName);
            }
            var row=m.Id==0 ? data.Tables["people"].Rows.Add() : Find("people",id);
            row.ItemArray=new object[]{id,m.MemberId,m.FullName,m.MemberType,m.Email,m.ContactNumber??"",m.Address??"",
                registered,expires,m.Id==0?"Active":m.Status,0m};
            var user=Rows("users").FirstOrDefault(u=>Equals(u["member_id"],id));
            UniqueEmail(m.Email,user==null?0:(int)user[0]);
            if (user!=null) user["login_email"]=m.Email;
            return id;
        }

        internal DataTable Members(int? id=null)
        {
            var result=data.Tables["people"].Clone();
            foreach (var row in Rows("people").Where(r=>!id.HasValue || (int)r[0]==id))
            {
                var person=result.Rows.Add(row.ItemArray);
                person["outstanding"]=Charges((int)row[0]).Sum(c=>c.Balance);
            }
            return result;
        }

        internal DataRow Borrower(string card,int id=0)
        {
            var people=Members();
            var m=people.AsEnumerable().FirstOrDefault(r=>(int)r[0]==id || Same((string)r["card_number"],card))
                ?? throw new LibraryException("Member not found. Check the school ID.");
            var policy=Rule((string)m["type_name"]);
            foreach (DataColumn column in policy.Table.Columns)
            {
                if (people.Columns.Contains(column.ColumnName)) continue;
                people.Columns.Add(column.ColumnName,typeof(object));
                m[column.ColumnName]=policy[column];
            }
            m["can_reserve"]=(string)policy["can_reserve"]=="Yes";
            var open=Rows("loans").Where(r=>Equals(r["member_id"],m[0]) && r.IsNull("returned_at"));
            foreach (var key in new[]{"today","borrowed","overdue"}) people.Columns.Add(key,typeof(object));
            m["today"]=Today;
            m["borrowed"]=open.Count();
            m["overdue"]=open.Any(r=>(DateTime)r["due_on"]<Today);
            return m;
        }
    }
}

