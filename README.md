# Library Management System

The existing Windows Forms application now uses MySQL for cataloging, circulation, membership, inventory, payments, reservations, reports and administration. The goal is a shared record of physical copies and member activity across the three role menus.

## UM account setup (schema v2)

Follow [the MySQL sign-in instructions](PREVIEW.md) for Debug, Preview and Release. Skip the legacy scripts below if using schema v2.

## Legacy development setup (schema v1 only)

1. Install Visual Studio 2026 with the .NET desktop development workload, the .NET Framework 4.7.2 targeting pack, and MySQL Server 8.0.16 or later. The tested version is 8.0.43. Use the MySQL client with UTF-8 support.
2. Start with an empty development instance. From the repository root, open the client with `mysql --default-character-set=utf8mb4 -u root -p`. Execute the two commands below in order. Stop on any error. These are one-time scripts for a new installation. They do not migrate existing tables.

```sql
SOURCE LibraryManagementSystem/Database/schema.sql
SOURCE LibraryManagementSystem/Database/seed.sql
```

3. Create a local application user with a unique password. Run the following in the MySQL client, replacing the placeholder privately. The only delete operation the app needs is replacing title credits.

```sql
CREATE USER 'library_app'@'localhost' IDENTIFIED BY 'REPLACE_WITH_LOCAL_SECRET';
GRANT SELECT, INSERT, UPDATE ON librarymanagementsystem.* TO 'library_app'@'localhost';
GRANT DELETE ON librarymanagementsystem.TitleCredit TO 'library_app'@'localhost';
```

4. Set the **LIBRARY_MYSQL** environment variable for the process that starts Visual Studio or the executable. For example, in a local PowerShell session, use the following commands. The credential dialog asks for the MySQL application password. Keep credentials out of source control.

```powershell
$credential = Get-Credential -UserName library_app -Message 'MySQL account'
$settings = New-Object System.Data.Common.DbConnectionStringBuilder
$settings.set_ConnectionString('Server=127.0.0.1;Port=3306;Database=librarymanagementsystem;Uid=library_app;SslMode=Required;Connection Timeout=5')
$settings['Password'] = $credential.GetNetworkCredential().Password
$env:LIBRARY_MYSQL = $settings.ConnectionString
```

5. Open `LibraryManagementSystem.slnx` in Visual Studio from that session or set the variable in Windows and restart Visual Studio. Restore NuGet packages (MySql.Data 9.5.0), build and press F5. Alternatively run these commands from a VS Developer PowerShell with the variable set.

```powershell
MSBuild.exe LibraryManagementSystem.slnx /restore /p:Configuration=Release
& ./LibraryManagementSystem/bin/Release/LibraryManagementSystem.exe
```

The example assumes a TLS-enabled server. For remote servers use a trusted certificate and VerifyFull. The app reads the process environment directly. It does not parse .env. This desktop design assumes trusted workstations with direct database access. Application role checks cannot protect against someone independently using the database credential.

## Development accounts

Use **Library123!** for the seeded accounts only. Never install the demonstration seed on a production server. Password hashes use PBKDF2-HMAC-SHA256, 600,000 iterations, a random 16-byte salt and a 32-byte result. Newly created users must replace their temporary password before entering the application.

| Login | Start page | Access |
|---|---|---|
| librarian@library.test | Dashboard | All employee functions, reports, waivers and administration |
| staff@library.test | Circulation | Checkout, return, renewal, members, inventory, catalog and payments |
| member@library.test | My account | Joe Loja, M-1042 |
| qian@library.test | My account | Qian Jedmar, M-1180 |
| shawn@library.test | My account | Shawn Yuson, M-1201 |

## Operating notes

- **Circulation** — Enter a card and accession, then press Enter in the accession field for a preview. M-1042 and ACC-003 work on fresh data. Confirm once. Return an item by entering a card or accession and selecting its row. ACC-004 starts overdue. Only employees can approve in-person renewals.
- **Members** — Register with a configured type, a unique email and valid dates. The app generates a card and displays the temporary password once. The member signs in by email. Click the restriction banner on an overdue account to view or edit its record.
- **Catalog** — Separate contributors with semicolons. Use Circulating or Reference. Save the title after adding copies. Cover images are stored by path and must be accessible to each workstation. Archive and restore preserve loans. Use withdrawal or deactivation for records with history.
- **Import** — Use a UTF-8 CSV or an XLSX workbook with values in sheet1.xml. The first four headers below are required in order. The final three fields are optional and positional. Use text cells for ISBNs. The limit is 5,000 data rows and 10 MB. Formulas, legacy XLS, and arbitrary workbook layouts are unsupported. Preview checks structure and fields. Database conflicts roll back the entire batch at save.

```csv
Title,Author,Category,ResourceType,ISBN,Publisher,Year
Example Book,Sample Author,Fiction,Book,,Example Press,2025
```

- **Inventory** — Both verification and save record a stock check. Valid conditions are Available, Lost, Damaged, Missing, Repair and Withdrawn. Borrowed is derived from open loans.
- **Reservations** — The member catalog offers reservations when all active copies are on loan. The earliest pending reservation has checkout priority. Checkout by that member fulfills it. There is no automatic hold expiration.
- **Payments** — Enter the exact card, choose a charge, specify the amount and method, and confirm. The receipt includes a unique payment number. Librarians can record full or partial reductions with a reason. The fine uses calendar days and the rate and cap at issue.
- **Administration** — Enter Student or Faculty to load seeded rules. Use Yes or No for reservation privilege. Account roles use the exact labels Librarian, Library Staff and Library Member. Edit Active or Inactive directly in the status column and save the account. Member logins stay linked to member records.
- **Reports** — Leave dates empty for all dates. Use yyyy-MM-dd or a period like `2026-01-01..2026-12-31`. The reports filter currently overdue loans by due date, active members by registration date, stock by acquisition date and usage by transaction date. Generated rows support CSV export and print preview.

## Architecture and team workflow

The WinForms controls use services composed in `Services/LibraryService.cs`. Services check permissions and policies. The transaction-scoped repository under Data holds parameterized SQL. Models contain records shared with the UI. Database holds the installation scripts. The existing WPF login fields and WinForms Designer files remain in place.

See [academic mapping](REQUIREMENTS.md) and [test instructions and results](TESTING.md). The library ERD preview informed the schema. A confirmed class diagram and the professor's exact helper source were unavailable. The helper uses short-lived connections, parameterized commands and explicit transactions. Confirm naming and policy assumptions with the course team.

Use Git history for recorded contributors. No team roster was supplied. Work on a local feature branch, review the diff, run both suites against a disposable instance, then request review through a pull request when authorized. Keep local database secrets, build output and development logs out of commits.
