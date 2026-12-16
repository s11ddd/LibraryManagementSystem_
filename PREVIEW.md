# UM Library UI preview

Open LibraryManagementSystem.slnx in Visual Studio, choose **Preview** in the configuration dropdown and press F5. If Visual Studio has the solution open, reload the project and solution when prompted. The sign-in subtitle should say **Preview · sample data**.

Use the password `Preview123!` for these fictional accounts. Use sample information only.

| Role | Login |
| --- | --- |
| Librarian | librarian@library.test |
| Library Staff | staff@library.test |
| Library Member | member@library.test |

Changes last until the preview process exits. Sign out and switch roles within the same window to see changes. Restart the program to restore the sample data.

- In Circulation → Check out, enter school ID 146096. Add ACC-00831 and ACC-00416, then confirm the cart. Sign in as the member to check both loans.
- In Return or Renew, search by name or school ID, tick the loans and review the selection. Overdue or otherwise restricted loans cannot be renewed. These batch operations run in Preview only.
- In the member catalog, open Po-on to reserve it while all copies are on loan. Sign out without closing the app, then sign in as staff. Check Circulation → Reservations, return ACC-00913 and reopen the queue. Select Po-on, then Process pickup. Confirm to issue the loan.
- Smaller and Smaller Circles starts ready for pickup for Shawn Yuson (146098). Unclaimed holds pass to the next borrower after 24 hours when the queue refreshes. The staff queue and deadlines are Preview-only.
- School ID 146097 has an overdue copy ACC-00912 and an existing fine.
- For a new member, use the generated temporary password in the same session.

Preview uses the existing forms and service validations with a temporary in-memory repository. It excludes the MySQL data layer. Debug and Release still require the team's database setup. Preview payments affect the sample balance only and do not keep an audit trail.

To run the smoke test from Developer PowerShell at the solution root, use:

```powershell
$target = (Resolve-Path Tests/Screens.targets).Path
msbuild LibraryManagementSystem/LibraryManagementSystem.csproj /p:Configuration=Preview /p:OutputPath=bin/PreviewTest/ /p:StartupObject=PreviewSmoke /p:OutputType=Exe "/p:CustomAfterMicrosoftCommonTargets=$target"
if ($LASTEXITCODE -eq 0) { & ./LibraryManagementSystem/bin/PreviewTest/LibraryManagementSystem.exe }
```
