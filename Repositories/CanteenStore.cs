using System;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Services;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Repositories
{
    internal static partial class CanteenStore
    {
        internal const string Admin = "Admin";
        internal const string Cashier = "Cashier";
        internal const string Clerk = "InventoryClerk";
        internal static User CurrentUser { get; set; }
        internal static readonly ProductService Catalog = new ProductService(
            new ProductRepository(new Database()), new CategoryRepository(new Database()));

        private static MySqlConnection Open()
        {
            var connection = (MySqlConnection)new Database().GetConnection();
            try
            {
                connection.Open();
                Execute(connection, null, "SET SESSION time_zone = '+00:00'");
                return connection;
            }
            catch { connection.Dispose(); throw; }
        }

        private static MySqlCommand Command(MySqlConnection connection, MySqlTransaction transaction,
            string sql, params object[] values)
        {
            var command = new MySqlCommand(sql, connection, transaction);
            for (int index = 0; index < values.Length; index++)
                command.Parameters.AddWithValue("@p" + index, values[index] ?? DBNull.Value);
            return command;
        }

        internal static DataTable Read(string sql, params object[] values)
        {
            using (var connection = Open()) return Read(connection, null, sql, values);
        }

        private static DataTable Read(MySqlConnection connection, MySqlTransaction transaction,
            string sql, params object[] values)
        {
            using (var command = Command(connection, transaction, sql, values))
            using (var reader = command.ExecuteReader())
            {
                var table = new DataTable();
                table.Load(reader);
                return table;
            }
        }

        private static int Execute(MySqlConnection connection, MySqlTransaction transaction,
            string sql, params object[] values)
        {
            using (var command = Command(connection, transaction, sql, values))
                return command.ExecuteNonQuery();
        }

        private static int Insert(MySqlConnection connection, MySqlTransaction transaction,
            string sql, params object[] values)
        {
            using (var command = Command(connection, transaction, sql, values))
            {
                command.ExecuteNonQuery();
                return checked((int)command.LastInsertedId);
            }
        }

        private static T Transaction<T>(Func<MySqlConnection, MySqlTransaction, T> work)
        {
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                T result = work(connection, transaction);
                transaction.Commit();
                return result;
            }
        }

        private static int Actor(MySqlConnection connection, MySqlTransaction transaction, params string[] roles)
        {
            var user = CurrentUser;
            if (user == null) throw new InvalidOperationException("Sign in to continue.");
            var rows = Read(connection, transaction, @"SELECT RoleName FROM users JOIN roles USING (RoleID)
                WHERE UserID=@p0 AND IsActive=1 FOR SHARE", user.Id);
            string currentRole = rows.Rows.Count == 1 ? Convert.ToString(rows.Rows[0][0]) : null;
            if (!roles.Contains(currentRole))
                throw new InvalidOperationException("Your account does not have permission for this operation.");
            user.Role = currentRole;
            return user.Id;
        }

        private static void Audit(MySqlConnection connection, MySqlTransaction transaction,
            int actor, string action, string detail)
        {
            Execute(connection, transaction, @"INSERT INTO audit_logs (ActorUserID,Action,Details)
                VALUES (@p0,@p1,IF(@p2 IS NULL,NULL,JSON_OBJECT('message',@p2)))", actor, action, detail);
        }

        internal static string NewReference(string prefix) =>
            prefix + "-" + Guid.NewGuid().ToString("N").Substring(0, 22).ToUpperInvariant();

        internal static DateTime LocalDate(object date) =>
            DateTime.SpecifyKind(Convert.ToDateTime(date), DateTimeKind.Utc).ToLocalTime();
    }
}
