using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Data;

namespace LibraryManagementSystem.Services
{
    internal static class App
    {
#if UI_PREVIEW
        private static readonly IStore Store = new PreviewStore();
#else
        private static readonly IStore Store = new MySqlHelper();
#endif
#if UI_PREVIEW && !TEST_FIXTURES
        internal static readonly IAuthenticationService Auth = new AuthenticationService(new MySqlHelper());
#else
        internal static readonly IAuthenticationService Auth = new AuthenticationService(Store);
#endif
        internal static readonly AdministrationService Administration = new AdministrationService(Store, Auth);
        internal static readonly CatalogService Catalog = new CatalogService(Store, Auth);
        internal static readonly CirculationService Circulation = new CirculationService(Store, Auth);
        internal static readonly FineService Fine = new FineService(Store, Auth);
        internal static readonly MemberService Member = new MemberService(Store, Auth);
        internal static readonly ReportService Report = new ReportService(Store, Auth);
    }

    internal abstract class LibraryService
    {
        private readonly IStore store;
        private readonly IUserSession auth;

        // DIP (Dependency Inversion) - Receive storage and session interfaces.
        internal LibraryService(IStore store, IUserSession auth)
        {
            this.store = store;
            this.auth = auth;
        }

        protected enum Access { Employee, Admin, Member, Everyone }
        // Check role and account status before running a transaction.
        protected T Run<T>(Func<Repository, User, T> action, Access access = Access.Employee)
        {
            var user = auth.Current;
            if (user == null || user.Temporary ||
                (access == Access.Admin && user.Role != "Librarian") ||
                (access == Access.Member && user.MemberId == 0) ||
                (access == Access.Employee && user.Role != "Library Staff" && user.Role != "Librarian"))
                throw new LibraryException("You do not have permission for this action.");
            return store.Run(db =>
            {
                if (!db.Active(user)) throw new LibraryException("Account changed. Sign in again.");
                return action(db, user);
            });
        }

        protected static void Require(bool condition, string message)
        {
            if (!condition) throw new LibraryException(message);
        }
    }
}
