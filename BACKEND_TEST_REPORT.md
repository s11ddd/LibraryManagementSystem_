# Backend and database test report

Tested 14 December 2026 against the isolated MariaDB database `lms_test_codex_20261214`. The live `librarymanagementsystem` database was not used for these tests. The `library_app` account received only test-schema privileges. The test database remains available for inspection.

## Results

The Release application build passed. The existing `Screens.cs` suite completed 35 control-level checks, and `Checks.cs` completed 53 service and database checks. Interactive login opened the Librarian Dashboard and Library Staff Circulation page. Sign-out cancellation kept the dashboard open; confirmation returned to login. After the latest upstream UI merge, the Release build passed again, but the full suites were not rerun on a fresh database.

An independent SQL query on the test database found 16 base tables, 2 views, 24 foreign keys, and zero copies with more than one active loan. After transaction testing, the database contained 4 members, 7 accounts, 4 titles, 10 copies, 8 loans, 5 renewals, 2 reservations, 3 charges, 3 payments, and 1 adjustment.

| Test ID | Module | Expected result | Actual result | Status |
| --- | --- | --- | --- | --- |
| TC-001 | Login | Correct role opens | Librarian and Staff opened their expected pages interactively; member page opened in the screen suite | PASS |
| TC-002 | Members | Member saved in MySQL | Registered member was retrieved and edited from the test database | PASS |
| TC-003 | Catalog | Book and copies saved | Test title and unique copy were saved and retrieved; seeded titles had three copies each | PASS |
| TC-004 | Checkout | Loan created | Checkout created one active loan; a simultaneous second checkout was rejected | PASS |
| TC-005 | Renewal | Due date updated | Renewal count and limits were checked; an independent due-date comparison was not made | NOT TESTED |
| TC-006 | Return | Loan completed | On-time return succeeded; a second return was rejected | PASS |
| TC-007 | Fines | Correct fine generated | Overdue return created a fine; the requested exact three-day ₱15 calculation was not checked | NOT TESTED |
| TC-008 | Payment | Balance updated | Partial and final payments succeeded; zero and excessive payments were rejected | PASS |
| TC-009 | Reservation | Reservation recorded | Reservation was retrieved; duplicate reservation and queue bypass were rejected | PASS |
| TC-010 | Dashboard | Accurate statistics | Seven counters rendered, but each was not independently reconciled to SQL | NOT TESTED |

**Totals for TC-001 through TC-010:** 7 PASS, 0 FAIL, 0 BLOCKED, 3 NOT TESTED.

## Remaining demonstration checks

The full interactive workflows, exact fine calculation, all report exports and printing, database failure recovery, restart persistence, and every dashboard query comparison remain open. The automated screen suite constructs controls and invokes handlers; it does not simulate every mouse and keyboard step. The latest upstream UI merge also needs a fresh isolated end-to-end rerun. The system is **not yet confirmed ready** for a strict final demonstration.

## Merge and credential note

The latest upstream commit was merged into `codex/mysql-backend`. The accidental local commit of `App.config` was removed from branch history before completing the merge. The private config remains modified only in the working tree and must not be included in a future `git add .` or push.
