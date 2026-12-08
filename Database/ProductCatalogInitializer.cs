using System;
using System.Data;
using UMVC_Canteen_InventorySystem.Interfaces;

namespace UMVC_Canteen_InventorySystem.Setup
{
    /// <summary>Checks the supplied schema and adds starter categories only when it is empty.</summary>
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
                VerifyColumns(connection, "SELECT ProductID, CategoryID, ProductCode, ProductName, Description, CostPrice, SellingPrice, StockQuantity, CriticalStockLevel, ImagePath, IsActive FROM products LIMIT 0;");
                VerifyColumns(connection, "SELECT CategoryID, CategoryName, Description FROM categories LIMIT 0;");

                using (IDbCommand count = connection.CreateCommand())
                {
                    count.CommandText = "SELECT COUNT(*) FROM categories;";
                    if (Convert.ToInt32(count.ExecuteScalar()) != 0) return;
                }

                AddStarterCategory(connection, "Beverages");
                AddStarterCategory(connection, "Snacks");
                AddStarterCategory(connection, "Bakery");
                AddStarterCategory(connection, "Essentials");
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

        private static void AddStarterCategory(IDbConnection connection, string categoryName)
        {
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = "INSERT INTO categories (CategoryName, Description) VALUES (@name, @description);";
                IDbDataParameter name = command.CreateParameter();
                name.ParameterName = "@name";
                name.Value = categoryName;
                command.Parameters.Add(name);
                IDbDataParameter description = command.CreateParameter();
                description.ParameterName = "@description";
                description.Value = "Starter catalog category";
                command.Parameters.Add(description);
                command.ExecuteNonQuery();
            }
        }
    }
}
