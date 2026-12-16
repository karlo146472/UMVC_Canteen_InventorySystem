using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Repositories
{
    internal static partial class CanteenStore
    {
        private const string OpeningFloatQuery = @"SELECT Amount FROM register_opening_floats
            WHERE BusinessDate=@p0";

        internal static decimal? OpeningFloat(DateTime date) => WithOpeningFloatTable(() =>
            ReadOpeningFloat(Read(OpeningFloatQuery, date.Date)));

        private static decimal? ReadOpeningFloat(DataTable rows) =>
            rows.Rows.Count == 0 ? (decimal?)null : rows.Rows[0].Field<decimal>("Amount");

        internal static decimal RecordOpeningFloat(DateTime date, decimal amount)
        {
            if (!Peso.IsValidProductPrice(amount))
                throw new ArgumentException("Enter a nonnegative opening float with up to two decimal places.");

            return WithOpeningFloatTable(() => Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Cashier);
                if (date.Date != DateTime.Today)
                    throw new InvalidOperationException("The business date has changed. Reopen Point of Sale to enter today's opening float.");

                try
                {
                    Execute(connection, transaction, @"INSERT INTO register_opening_floats
                        (BusinessDate,Amount,RecordedByUserID) VALUES (@p0,@p1,@p2)", date.Date, amount, actor);
                }
                catch (MySqlException exception) when (exception.Number == 1062)
                {
                    // A concurrent cashier already opened the shared register for this date.
                    return Read(connection, transaction, OpeningFloatQuery, date.Date).Rows[0].Field<decimal>("Amount");
                }

                Audit(connection, transaction, actor, "Opening float recorded",
                    date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " · " + amount.ToString("C2", Peso.Culture));
                return amount;
            }));
        }

        private static T WithOpeningFloatTable<T>(Func<T> operation)
        {
            try
            {
                return operation();
            }
            catch (MySqlException exception) when (exception.Number == 1146)
            {
                using (var connection = Open())
                    Execute(connection, null, @"CREATE TABLE IF NOT EXISTS register_opening_floats (
                        BusinessDate DATE NOT NULL PRIMARY KEY,
                        Amount DECIMAL(14,2) NOT NULL,
                        RecordedByUserID INT NOT NULL,
                        RecordedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
                        CONSTRAINT fk_opening_float_user FOREIGN KEY (RecordedByUserID) REFERENCES users (UserID),
                        CONSTRAINT ck_opening_float_amount CHECK (Amount >= 0)
                    ) ENGINE=InnoDB");

                return operation();
            }
        }
    }
}
