using System;
using System.Data;
using UMVC_Canteen_InventorySystem.Interfaces;

namespace UMVC_Canteen_InventorySystem.Setup
{
    /// <summary>Checks the deployed catalog schema.</summary>
    public sealed class ProductCatalogInitializer
    {
        private readonly IDatabaseConnection database;

        public ProductCatalogInitializer(IDatabaseConnection database)
        {
            this.database = database ?? throw new ArgumentNullException(nameof(database));
        }

        public void EnsureReady()
        {
            using (IDbConnection connection = database.GetConnection())
            {
                connection.Open();
                VerifyColumns(connection, "SELECT ProductID, CategoryID, ProductCode, Barcode, ProductName, Description, CostPrice, SellingPrice, StockQuantity, ImagePath, IsActive FROM products LIMIT 0;");
                VerifyColumns(connection, "SELECT CategoryID, CategoryName, Description FROM categories LIMIT 0;");

            }
        }

        private static void VerifyColumns(IDbConnection connection, string sql)
        {
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;
                command.ExecuteNonQuery();
            }
        }

    }
}
