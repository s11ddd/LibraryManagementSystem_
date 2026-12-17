# UM Library with MySQL

Debug, Release and Preview use the same v2 database. Library changes save to MySQL on confirmation. Each operation reads current data in a transaction. Reopen the screen to see edits made elsewhere. Only the isolated fixture tests use temporary in-memory data.

For an existing v2 installation, check for the pickup period with `SHOW COLUMNS FROM librarymanagementsystem.MemberType LIKE 'pickup_days';`. Only if it is missing, run [the pickup period upgrade](LibraryManagementSystem/Database/upgrade_pickup_days.sql) once as administrator. Existing policies default to one day. Skip setup and seeding on configured installations.

## Fresh installation

Use MySQL 8 on 127.0.0.1 port 3306 with the librarymanagementsystem database. For a fresh, empty schema run Database/schema_v2.sql once. Skip this step if the 18 tables and two views already exist. Do not run the legacy schema.sql or seed.sql.

1. Build Preview in Visual Studio. From PowerShell in the solution folder run the following once.

   ```powershell
   .\LibraryManagementSystem\bin\Preview\LibraryManagementSystem.exe --setup
   ```

2. Enter the local MySQL root password and three distinct temporary passwords of at least 10 characters. Keep them private. The setup refuses to replace existing accounts or members. It creates a local MySQL application user and protects its connection settings with Windows DPAPI for the current Windows user. An existing LIBRARY_MYSQL or LibraryDatabase setting takes precedence, so check the target before running setup.
3. Press F5 with Preview selected. Use the UM email and the corresponding temporary password. Choose a new password on first sign-in.

| Role | Login |
| --- | --- |
| Librarian | s.ochavillo.146096.tc@umindanao.edu.ph |
| Library Staff | j.landim.146068.tc@umindanao.edu.ph |
| Faculty member | r.torres.146134.tc@umindanao.edu.ph |

The Faculty account links to member 146134 for one year. A missing Faculty policy defaults to 10 loans, 30 days, three renewals, reservations allowed, PHP 2 per overdue day, a PHP 500 cap and zero allowed balance.

## Optional local sample data

After setup succeeds, open [seed_v2.sql](LibraryManagementSystem/Database/seed_v2.sql) in a connected MySQL Workbench tab and run the whole file once. Use a local development database only. It requires the original three UM accounts and an unused catalog. It adds five sample members with generated UM-format emails. Their initial password is `Preview123!` and each must change it at first sign-in. These are fictional addresses. The script leaves employee credentials and the original Faculty login unchanged.

Expect six members including R. Torres, eight titles, sixteen copies, seven open loans and PHP 125 outstanding. Sign-in and first-login password changes use MySQL.

## Persistence tests

Run `./Tests/RunPersistence.ps1` from PowerShell 7 with MySQL Server 8.0 and Visual Studio installed. The script builds a test executable, starts a disposable MySQL server on a separate loopback port, exercises the services, and verifies saved records in a second process. It never seeds the installed database.
