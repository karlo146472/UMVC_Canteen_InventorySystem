using System;
using MySql.Data.MySqlClient;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Repositories
{
    internal static partial class CanteenStore
    {
        internal static User SignIn(string username, string password)
        {
            return Transaction((connection, transaction) =>
            {
                var rows = Read(connection, transaction, @"SELECT UserID,Username,FullName,RoleName,PasswordHash
                    FROM users JOIN roles USING (RoleID) WHERE Username=@p0 AND IsActive=1 FOR SHARE", username);
                if (rows.Rows.Count != 1 || !PasswordHelper.Verify(password, Convert.ToString(rows.Rows[0]["PasswordHash"])))
                    return null;
                var row = rows.Rows[0];
                var account = new User { Id = (int)row["UserID"], Username = (string)row["Username"],
                    Name = (string)row["FullName"], Role = (string)row["RoleName"] };
                Audit(connection, transaction, account.Id, "Sign in", null);
                return account;
            });
        }

        internal static bool NeedsAdministrator() => Read(@"SELECT 1 FROM users JOIN roles USING (RoleID)
            WHERE RoleName=@p0 AND IsActive=1 LIMIT 1", Admin).Rows.Count == 0;

        internal static void CreateAccount(string name, string username, string role, string password, bool firstAdmin = false)
        {
            if (name.Length == 0 || name.Length > 100 || username.Length == 0 || username.Length > 50)
                throw new ArgumentException("Enter a name of up to 100 characters and a username of up to 50 characters.");
            if (password.Length < 12) throw new ArgumentException("Use a password with at least 12 characters.");
            string hash = PasswordHelper.Hash(password);
            Transaction((connection, transaction) =>
            {
                var roles = Read(connection, transaction, "SELECT RoleID FROM roles WHERE RoleName=@p0 FOR UPDATE", role);
                if (roles.Rows.Count != 1) throw new InvalidOperationException("The selected role is missing.");
                int roleId = (int)roles.Rows[0][0];
                int actor = 0;
                if (firstAdmin)
                {
                    if (role != Admin || Read(connection, transaction,
                        "SELECT UserID FROM users WHERE RoleID=@p0 AND IsActive=1 FOR UPDATE", roleId).Rows.Count > 0)
                        throw new InvalidOperationException("An active administrator already exists.");
                }
                else actor = Actor(connection, transaction, Admin);
                int id = Insert(connection, transaction, @"INSERT INTO users (RoleID,FullName,Username,PasswordHash,IsActive)
                    VALUES (@p0,@p1,@p2,@p3,1)", roleId, name, username, hash);
                Audit(connection, transaction, firstAdmin ? id : actor, "User created", username);
                return id;
            });
        }

        internal static void SetManagerPin(string password, string pin)
        {
            if (!PasswordHelper.IsManagerPin(pin))
                throw new ArgumentException("Enter a six-digit PIN.");
            string hash = PasswordHelper.Hash(pin);
            Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin);
                var rows = Read(connection, transaction, "SELECT PasswordHash FROM users WHERE UserID=@p0 FOR UPDATE", actor);
                if (!PasswordHelper.Verify(password, Convert.ToString(rows.Rows[0][0])))
                    throw new InvalidOperationException("The password is incorrect.");
                Execute(connection, transaction, "UPDATE users SET ManagerPinHash=@p0 WHERE UserID=@p1", hash, actor);
                Audit(connection, transaction, actor, "Manager PIN updated", null);
                return actor;
            });
        }

        private static int VerifyManager(MySqlConnection connection, MySqlTransaction transaction, string username, string pin)
        {
            if (string.IsNullOrWhiteSpace(username) || !PasswordHelper.IsManagerPin(pin))
                throw new InvalidOperationException("Enter a manager username and a six-digit PIN.");

            var rows = Read(connection, transaction, @"SELECT UserID,ManagerPinHash FROM users JOIN roles USING (RoleID)
                WHERE Username=@p0 AND RoleName=@p1 AND IsActive=1 FOR SHARE", username, Admin);
            if (rows.Rows.Count != 1 || !PasswordHelper.Verify(pin, Convert.ToString(rows.Rows[0]["ManagerPinHash"])))
                throw new InvalidOperationException("Manager username or PIN is incorrect.");
            return (int)rows.Rows[0]["UserID"];
        }
    }
}
