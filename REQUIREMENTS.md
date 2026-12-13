# Implementation evidence

Paths below are relative to LibraryManagementSystem. The project retains the existing UI and targets .NET Framework 4.7.2. See [testing](TESTING.md) for the scope of runtime evidence.

| Principle or pattern | File and implementation | Purpose and verification |
|---|---|---|
| Encapsulation | Models/User.cs, User constructor and read-only properties. Services/AuthenticationService.cs, Login, ChangePassword, Logout | Only authentication publishes the session. Temporary users fail protected operations. Password retirement, sign-out and disabled login passed. |
| Inheritance | Services/LibraryService.cs, LibraryService.Run and Services/CirculationService.cs, CirculationService.Checkout | Shared session and transaction handling applies to each derived service. Unauthorized checkout-related actions and duplicate issues were rejected. |
| Polymorphism | Services/ReportService.cs, Report.Read overrides | Each report implements the same date-range contract with a distinct query. All four returned three-column results. |
| Abstraction | Data/MySqlHelper.cs, IStore.Run. Services/AuthenticationService.cs, IAuthenticationService | Hides connection lifetime and session implementation. Rollback and authentication tests passed. |
| Single responsibility | Models/CatalogTitle.cs, Services/CatalogService.cs ValidateTitle, Data/CatalogData.cs SaveTitle, UI/Pages/Catalog.cs SaveDraft | Separates form fields, validation and persistence. Title creation, edits, credits, archive and rollback passed. |
| Open/closed | Services/ReportService.cs, Reports dictionary and Generate | Extend the registry with a Report subclass without changing date parsing or permission checks. Four strategies exercised. |
| Liskov substitution | Services/ReportService.cs, OverdueReport, MemberReport, CollectionReport, UsageReport | All implement Read with the same inputs and a three-column result consumable by the preview. Verified through Generate. |
| Interface segregation | Services/CirculationService.cs ICirculationService and IReservationService, Services/CatalogService.cs IInventoryService, Services/MemberService.cs IMemberService | Checkout, reservations, inventory and member controls use focused operations. Service tests and control construction passed. |
| Dependency inversion | Services/LibraryService.cs, App and LibraryService constructor. Data/MySqlHelper.cs, IStore | Constructor injection centralizes dependencies and keeps forms constructible in the Designer. Runtime composition passed. Repository callbacks still use the concrete SQL repository. |
| Repository and service layer | Data/CirculationData.cs, Repository.Issue and Receive. Services/CirculationService.cs, Checkout and Return | Locks and database writes stay in Data. Services enforce eligibility and compute fines. Concurrent checkout, return and balance tests passed. |
| Strategy and composition | Services/ReportService.cs Generate, Services/LibraryService.cs App | The registry selects existing report objects by report name. App constructs dependencies without a container. Reports and screen smoke tests passed. |

## Database and review decisions

- The preview maps to MemberType, Member, UserAccount, Publisher, Category, Contributor, Title, TitleCredit, BookCopy, StockCheck, Loan, Renewal, Reservation, Charge, Payment and Adjustment. SQL Server-style types were translated to MySQL equivalents. Added a first-login flag, generated unique keys for open loans and pending reservations, and two views for derived loan details and balances.
- The UI shares record models and uses DataTable for projections. CatalogService handles inventory, and CirculationService handles reservations, since these operations share locks and rules. The repository is split by topic across partial files.
- The stock condition is independent of borrowing. Renewal history extends the due date without overwriting the original. Payments and downward adjustments append records. Archive, withdrawal and deactivation preserve transaction history. Editing contributors replaces author links.
- Reservation priority is FIFO by title. Members can reserve fully borrowed titles. Only librarians may reduce charges or manage users. The guide did not supply exact rates, so the development seed defines example Student and Faculty rules.
- No separate report factory was necessary. The registry selects a reusable strategy. No role subclasses were inferred without an approved class diagram.
- Work occurred on a local Git branch. Remote collaboration, pull requests, reviews and merges are outside the verified results.
