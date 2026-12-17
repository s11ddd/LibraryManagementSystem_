using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using LibraryManagementSystem.Models;
using MySql.Data.MySqlClient;
namespace LibraryManagementSystem.Data
{
#if !UI_PREVIEW
    internal interface IStore
    {
        T Run<T>(Func<Repository, T> action);
    }

#endif
    internal sealed class MySqlHelper : IStore
    {
        public T Run<T>(Func<Repository, T> action) => Run(action, IsolationLevel.ReadCommitted);
        internal T ReadSnapshot<T>(Func<Repository, T> action) => Run(action, IsolationLevel.RepeatableRead);

        private T Run<T>(Func<Repository, T> action, IsolationLevel isolation)
        {
            var settings = Environment.GetEnvironmentVariable("LIBRARY_MYSQL");
            if (string.IsNullOrWhiteSpace(settings))
                settings = System.Configuration.ConfigurationManager.ConnectionStrings["LibraryDatabase"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(settings))
                settings = Services.LocalDatabase.Settings();
            try
            {
                using (var connection = new MySqlConnection(settings))
                {
                    connection.Open();
                    using (var setup = new MySqlCommand("SET NAMES utf8mb4 COLLATE utf8mb4_unicode_ci", connection))
                        setup.ExecuteNonQuery();
                    using (var transaction = connection.BeginTransaction(isolation))
                    {
                        var result = action(new Repository(connection, transaction));
                        transaction.Commit();
                        return result;
                    } // Disposing an uncommitted transaction rolls back all changes.
                }
            }
            catch (MySqlException ex)
            {
                throw new LibraryException(ex.Number == 1062 ? "That login, card, ISBN, accession or reservation already exists." :
                    ex.Number == 1406 || ex.Number == 1264 ? "A field exceeds its allowed length or range." :
                    "Database operation failed. Check the connection and installation, then retry.", ex);
            }
            catch (ArgumentException ex) { throw new LibraryException("Check database configuration and input values.", ex); }
        }
    }

    internal sealed partial class Repository
    {
        private readonly MySqlConnection connection;
        private readonly MySqlTransaction transaction;

        internal Repository(MySqlConnection connection, MySqlTransaction transaction)
        {
            this.connection = connection;
            this.transaction = transaction;
        }

        private MySqlCommand Command(string sql, object[] values)
        {
            var cmd = new MySqlCommand(sql, connection, transaction);
            for (int i = 0; i < values.Length; i++)
                cmd.Parameters.AddWithValue("@p" + i, values[i] ?? DBNull.Value);
            return cmd;
        }

        private DataTable Query(string sql, params object[] values)
        {
            using (var cmd = Command(sql, values))
            using (var adapter = new MySqlDataAdapter(cmd))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        private int Execute(string sql, params object[] values)
        {
            using (var cmd = Command(sql, values))
            {
                cmd.ExecuteNonQuery();
                return checked((int)cmd.LastInsertedId);
            }
        }

        private DataRow One(string sql, params object[] values)
        {
            var rows = Query(sql, values).Rows;
            if (rows.Count == 0) throw new LibraryException("Record unavailable. Check the identifier and refresh.");
            return rows[0];
        }
    }
}
