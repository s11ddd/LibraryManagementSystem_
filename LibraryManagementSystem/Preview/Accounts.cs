using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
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

        private void UniqueEmail(string email,int except)
        {
            if (Rows("users").Any(r => (int)r[0]!=except && Same((string)r[1],email)))
                throw new LibraryException("This email is already registered.");
        }

        internal int CreateAccount(string name,string hash,string role,bool enabled,int? member=null,string display=null)
        {
            UniqueEmail(name,0);
            int id = Rows("users").Count()+1;
            data.Tables["users"].Rows.Add(id,name,role,enabled?"Active":"Inactive",hash,member,true);
            return id;
        }

        internal DataTable Accounts() => data.Tables["users"].DefaultView.ToTable(false,
            "account_id","login_email","role","status","um_id","first_name","middle_name","last_name");

        internal void SetEmployee(int id,string um,string first,string middle,string last)
        {
            if(Rows("users").Any(r=>(int)r[0]!=id && Same(r["um_id"].ToString(),um)))
                throw new LibraryException("This employee UM ID is already registered.");
            var row=Find("users",id);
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
            var row=Rule(type) ?? data.Tables["rules"].Rows.Add();
            row.ItemArray=new object[]{max,days,renew,rate,cap,reserve?"Yes":"No",limit,type,pickupDays ?? (row["pickup_days"] as int? ?? 1)};
            return 1;
        }

        internal int SaveMember(MemberDetails m,DateTime registered,DateTime expires)
        {
            if (Rule(m.MemberType)==null) throw new LibraryException("Choose a valid member type.");
            if (Rows("people").Any(r=>(int)r[0]!=m.Id && Same((string)r["card_number"],m.MemberId)))
                throw new LibraryException("This school ID is already registered.");
            int id=m.Id==0 ? Rows("people").Count()+1 : m.Id;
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
