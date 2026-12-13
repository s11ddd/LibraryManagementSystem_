# Verification record

Tested on 13 December 2026 with Visual Studio 2026 Community MSBuild, .NET Framework 4.7.2, MySql.Data 9.5.0 and MySQL Community Server 8.0.43 on Windows. Both Debug and Release builds passed. The server was a disposable loopback instance. The existing service and databases were left alone.

## Automated results

- **Checks.cs** completed with 53 PASS entries. It exercises the actual database, models and services. This includes invalid login, registration and edit, first-login enforcement and replacement, inactive accounts, session clearing, role restrictions and member-only results.
- Catalog and circulation checks include CSV quoting, invalid CSV, inline XLSX cells, multiple authors, title edits, copy verification, archive and restore, duplicate accession rollback, simultaneous checkout of one copy, stale renewals, limits, holds, FIFO checkout, on-time and overdue returns, and duplicate returns.
- Payments and administration checks include rejecting zero and excessive amounts, partial and final payments, librarian adjustments, policy saving, disabled logins, all seven dashboard counters, four report shapes and invalid periods.
- **Screens.cs** completed with 35 PASS entries. It constructs WinForms controls on an STA thread, signs in through the authentication service for each role and invokes page handlers. It checks populated grids on dashboard, administration, reports, members, catalog, inventory, fines, checkout, returns, renewals, account and member search. This is a control-level smoke test. It does not simulate keyboard or mouse input on displayed windows.
- The first rollback test exposed a collation mismatch. Setting the connection collation and handling absent publishers fixed it. The first report-button smoke test failed on a missing parent during rounded-corner setup. Attaching the controls first fixed it. Both suites passed after those changes.
- Both suites also passed using a restricted application account with TLS required. Windows could not acquire TLS credentials in the sandbox. The successful TLS run used the same isolated server outside that sandbox. The disposable server was shut down after verification.

## Repeat the tests

Build and restore the application first. From the repository root, use PowerShell with a disposable local MySQL 8 server and a test user allowed to create databases, tables and views. Use the README credential example with Server=127.0.0.1, explicit Port, Uid and Password, omitting Database for the test runner. Set LIBRARY_MYSQL in that shell. Then run the following, adjusting installation paths if needed.

```powershell
./Tests/Run.ps1 -MySql 'C:/Program Files/MySQL/MySQL Server 8.0/bin/mysql.exe' -MSBuild 'C:/Program Files/Microsoft Visual Studio/18/Community/MSBuild/Current/Bin/MSBuild.exe'
```

The runner builds two console entry points using Screens.targets under separate bin directories. Each receives a fresh database with an lms_test_ prefix. The runner prints the names and leaves these databases for inspection. Dispose of the test instance after use. Checks.cs changes records. Never launch the test entry points against a live database.

## Manual checks still open

- [ ] Launch the interactive app, exercise keyboard focus and first-login cancellation, and verify sign-out and role navigation at multiple display scales.
- [ ] Open forms in Visual Studio Designer. Check dialog overlays, resizing and click targets including the overdue member banner and account status cell.
- [ ] Import a workbook exported from Excel, inspect cover paths on a second workstation and confirm duplicate imports show a useful message.
- [ ] Check report date boundaries and CSV output in a spreadsheet. Preview and physically print a borrowing slip, payment receipt and multi-page report.
- [ ] Disconnect MySQL during a workflow and check operator recovery. Benchmark large catalogs and slow connections. Several lookups still run synchronously.
- [ ] Compare the final schema, permissions and service names with the approved class diagram, course helper and grading rubric when available.
