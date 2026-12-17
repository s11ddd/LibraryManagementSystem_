using System;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    internal sealed partial class Repository
    {
        private void LoadTestFixtures()
        {
            SavePolicy("Student",5,14,2,5m,500m,true,0m);
            SavePolicy("Faculty",10,30,3,2m,500m,true,0m);

            string hash = Services.AuthenticationService.Hash("Preview123!");
            CreateAccount("librarian@library.test",hash,"Librarian",true);
            CreateAccount("staff@library.test",hash,"Library Staff",true);
            SetEmployee(1,"162804","Mara","","Santos");
            SetEmployee(2,"146205","Luis","Cruz","Garcia");
            int inactive=CreateAccount("desk03@library.test",hash,"Library Staff",false);
            SetEmployee(inactive,"146318","Bea","","Ramos");
            SeedMember("146096","Joe Loja","member@library.test","Student",hash);
            SeedMember("146097","Qian Jedmar","qian@library.test","Student",hash);
            SeedMember("146098","Shawn Yuson","faculty@library.test","Faculty",hash);
            SeedMember("146099","Mark Benido Mellejor","mark@library.test","Student",hash);
            SeedMember("146100","Nikki Mar Keshi","nikki@library.test","Student",hash);
            foreach (var user in Rows("users")) user["must_change"] = false;

            SeedTitle("Noli Me Tangere","José Rizal","A3",831,3);
            SeedTitle("Dekada ’70","Lualhati Bautista","B2",416,3);
            SeedTitle("Po-on","F. Sionil José","C1",912,2);
            SeedTitle("El Filibusterismo","José Rizal","A3",725,3);
            SeedTitle("Florante at Laura","Francisco Balagtas","D1",539,2,"Poetry");
            SeedTitle("Ibong Adarna","Anonymous","D1",642,1,"Poetry");
            SeedTitle("Smaller and Smaller Circles","F. H. Batacan","C4",305,1);
            int sample=SeedLoan(1,"ACC-00305",2);
            Reserve(3,titles.Count);
            Receive(sample,1,0m);
            SeedTitle("The Woman Who Had Two Navels","Nick Joaquin","C3",386,1);
            SeedLoan(1,"ACC-00725",5);
            SeedLoan(1,"ACC-00539",8);
            SeedLoan(2,"ACC-00912",-4);
            SeedLoan(3,"ACC-00913",7);
            SeedLoan(3,"ACC-00832",10);
            Receive(SeedLoan(2,"ACC-00416",-10),1,50m);
            Receive(SeedLoan(1,"ACC-00417",1),1,0m);

            // Each sample borrower has a current overdue loan and a separate late return.
            SeedLoan(4,"ACC-00727",-3);
            SeedLoan(5,"ACC-00418",-5);
            Receive(SeedLoan(4,"ACC-00540",-6),1,30m);
            Receive(SeedLoan(5,"ACC-00833",-9),1,45m);
        }

        private void SeedMember(string card,string name,string email,string type,string hash)
        {
            int id = SaveMember(new MemberDetails { MemberId=card, FullName=name, Email=email,
                MemberType=type, Address="Davao City", ContactNumber="0900 000 0000" },
                Today.AddMonths(-1),Today.AddMonths(11));
            CreateAccount(email,hash,"Library Member",true,id);
        }

        private int SeedLoan(int id,string accession,int days)
        {
            var member = Borrower(null,id);
            var due = Today.AddDays(days);
            int loan = Issue(member,Copy(accession),due,1,null);
            Find("loans",loan)["checked_out_at"] = due.AddDays(-(int)member["loan_days"]);
            return loan;
        }
    }
}

