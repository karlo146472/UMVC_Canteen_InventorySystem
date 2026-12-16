using System;
using System.Data;
using System.Linq;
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

        internal static bool TryCreateAccount(string firstName, string middleName, string lastName,
            string username, string role, string password, bool firstAdmin = false)
        {
            string name = FormatUserName(firstName, middleName, lastName);
            if (username.Length == 0 || username.Length > 50)
                throw new ArgumentException("Enter a name of up to 100 characters and a username of up to 50 characters.");
            if (password.Length < 12) throw new ArgumentException("Use a password with at least 12 characters.");
            string hash = PasswordHelper.Hash(password);
            return Transaction((connection, transaction) =>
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
                if (Read(connection, transaction, "SELECT UserID FROM users WHERE Username=@p0", username).Rows.Count != 0)
                    return false;

                int id;
                try
                {
                    id = Insert(connection, transaction, @"INSERT INTO users (RoleID,FullName,FirstName,MiddleName,LastName,Username,PasswordHash,IsActive)
                        VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6,1)", roleId, name, firstName, middleName, lastName, username, hash);
                }
                catch (MySqlException exception) when (exception.Number == 1062 &&
                    exception.Message.IndexOf("uq_users_Username", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return false;
                }

                Audit(connection, transaction, firstAdmin ? id : actor, "User created", username);
                return true;
            });
        }

        internal static void UpdateUserName(int userId, string firstName, string middleName, string lastName)
        {
            string fullName = FormatUserName(firstName, middleName, lastName);

            Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin);
                var users = Read(connection, transaction,
                    "SELECT Username,FirstName,MiddleName,LastName FROM users WHERE UserID=@p0 FOR UPDATE", userId);
                if (users.Rows.Count == 0)
                    throw new InvalidOperationException("This user account no longer exists.");
                var user = users.Rows[0];
                if (string.Equals(user.Field<string>("FirstName"), firstName, StringComparison.Ordinal) &&
                    string.Equals(user.Field<string>("MiddleName"), middleName, StringComparison.Ordinal) &&
                    string.Equals(user.Field<string>("LastName"), lastName, StringComparison.Ordinal))
                    return userId;

                Execute(connection, transaction, @"UPDATE users SET FullName=@p0,FirstName=@p1,MiddleName=@p2,LastName=@p3
                    WHERE UserID=@p4", fullName, firstName, middleName, lastName, userId);
                Audit(connection, transaction, actor, "User name updated", (string)users.Rows[0]["Username"]);
                return userId;
            });
        }

        private static string FormatUserName(string firstName, string middleName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Enter a first name and last name.");

            string name = firstName + (string.IsNullOrEmpty(middleName) ? " " : " " + middleName + " ") + lastName;
            if (name.Length > 100)
                throw new ArgumentException("Use 100 characters or fewer for the combined name.");
            return name;
        }

        internal enum ManagerPinUpdateResult
        {
            Saved,
            IncorrectPassword,
            SamePin
        }

        internal static ManagerPinUpdateResult UpdateManagerPin(string password, string pin)
        {
            if (!PasswordHelper.IsManagerPin(pin))
                throw new ArgumentException("Enter a six-digit PIN.");
            return Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin);
                var credentials = Read(connection, transaction,
                    "SELECT PasswordHash,ManagerPinHash FROM users WHERE UserID=@p0 FOR UPDATE", actor).Rows[0];
                if (!PasswordHelper.Verify(password, credentials.Field<string>("PasswordHash")))
                    return ManagerPinUpdateResult.IncorrectPassword;
                if (PasswordHelper.Verify(pin, credentials.Field<string>("ManagerPinHash")))
                    return ManagerPinUpdateResult.SamePin;
                string hash = PasswordHelper.Hash(pin);
                Execute(connection, transaction, "UPDATE users SET ManagerPinHash=@p0 WHERE UserID=@p1", hash, actor);
                Audit(connection, transaction, actor, "Manager PIN updated", null);
                return ManagerPinUpdateResult.Saved;
            });
        }

        internal sealed class ManagerIdentity
        {
            internal ManagerIdentity(int userId, string username)
            {
                UserId = userId;
                Username = username;
            }

            internal int UserId { get; }
            internal string Username { get; }
        }

        internal static ManagerIdentity[] ActiveManagers() => Read(@"SELECT UserID,Username FROM users JOIN roles USING (RoleID)
            WHERE RoleName=@p0 AND IsActive=1 ORDER BY Username", Admin)
            .AsEnumerable().Select(row => new ManagerIdentity(row.Field<int>("UserID"), row.Field<string>("Username"))).ToArray();

        internal static ManagerIdentity FindManager(string input)
        {
            string identifier = input?.Trim();
            if (string.IsNullOrEmpty(identifier) || identifier.Length > 80 || identifier.Any(char.IsControl))
                return null;
            var managers = Read(@"SELECT UserID,Username FROM users JOIN roles USING (RoleID)
                WHERE Username=@p0 AND RoleName=@p1 AND IsActive=1", identifier, Admin);
            if (managers.Rows.Count == 0)
                return null;
            var manager = managers.Rows[0];
            return new ManagerIdentity((int)manager["UserID"], (string)manager["Username"]);
        }

        private static string ManagerApprovalError(MySqlConnection connection, MySqlTransaction transaction,
            ManagerIdentity manager, string pin, out int approver)
        {
            approver = 0;
            if (manager == null || !PasswordHelper.IsManagerPin(pin))
                return "Choose a manager and enter a six-digit PIN.";

            var rows = Read(connection, transaction, @"SELECT UserID,ManagerPinHash FROM users JOIN roles USING (RoleID)
                WHERE UserID=@p0 AND Username=@p1 AND RoleName=@p2 AND IsActive=1 FOR SHARE",
                manager.UserId, manager.Username, Admin);
            if (rows.Rows.Count != 1 || !PasswordHelper.Verify(pin, Convert.ToString(rows.Rows[0]["ManagerPinHash"])))
                return "The manager or PIN could not be verified. Check both and try again.";
            approver = (int)rows.Rows[0]["UserID"];
            return null;
        }
    }
}
