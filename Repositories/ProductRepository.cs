using System;
using System.Collections.Generic;
using System.Data;
using UMVC_Canteen_InventorySystem.Interfaces;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDatabaseConnection database;

        public ProductRepository(IDatabaseConnection database)
        {
            this.database = database ?? throw new ArgumentNullException(nameof(database));
        }

        public IList<Product> GetAll()
        {
            const string sql = @"SELECT p.ProductID, p.CategoryID, c.CategoryName, p.ProductCode, p.Barcode, p.ProductName,
                                        p.Description, p.SellingPrice, p.CostPrice, p.StockQuantity,
                                        p.CriticalStockLevel, p.ImagePath AS ProductImage, p.IsActive
                                 FROM products p
                                 INNER JOIN categories c ON c.CategoryID = p.CategoryID
                                 WHERE p.IsActive = TRUE
                                 ORDER BY p.ProductName;";
            var products = new List<Product>();
            using (IDbConnection connection = database.GetConnection())
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;
                connection.Open();
                using (IDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ProductID = Convert.ToInt32(reader["ProductID"]),
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = Convert.ToString(reader["CategoryName"]),
                            ProductCode = Convert.ToString(reader["ProductCode"]),
                            Barcode = reader["Barcode"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Barcode"]),
                            ProductName = Convert.ToString(reader["ProductName"]),
                            Description = reader["Description"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Description"]),
                            SellingPrice = Convert.ToDecimal(reader["SellingPrice"]),
                            CostPrice = Convert.ToDecimal(reader["CostPrice"]),
                            StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
                            CriticalStockLevel = Convert.ToInt32(reader["CriticalStockLevel"]),
                            ProductImage = reader["ProductImage"] == DBNull.Value ? string.Empty : Convert.ToString(reader["ProductImage"]),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        });
                    }
                }
            }
            return products;
        }

        public int Add(Product product)
        {
            const string sql = @"INSERT INTO products
                (CategoryID, ProductCode, ProductName, Description, SellingPrice, CostPrice,
                 StockQuantity, CriticalStockLevel, ImagePath, IsActive)
                VALUES (@CategoryID, @ProductCode, @ProductName, @Description, @SellingPrice, @CostPrice,
                        @StockQuantity, @CriticalStockLevel, @ImagePath, @IsActive);";
            using (IDbConnection connection = database.GetConnection())
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;
                AddParameters(command, product);
                connection.Open();
                command.ExecuteNonQuery();
                command.Parameters.Clear();
                command.CommandText = "SELECT LAST_INSERT_ID();";
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public void Update(Product product)
        {
            const string sql = @"UPDATE products SET CategoryID = @CategoryID, ProductCode = @ProductCode,
                    ProductName = @ProductName, Description = @Description, SellingPrice = @SellingPrice,
                    CostPrice = @CostPrice, StockQuantity = @StockQuantity,
                    CriticalStockLevel = @CriticalStockLevel, ImagePath = @ImagePath, IsActive = @IsActive
                WHERE ProductID = @ProductID;";
            using (IDbConnection connection = database.GetConnection())
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;
                AddParameters(command, product);
                AddParameter(command, "@ProductID", product.ProductID);
                connection.Open();
                if (command.ExecuteNonQuery() == 0)
                {
                    command.Parameters.Clear();
                    command.CommandText = "SELECT COUNT(*) FROM products WHERE ProductID = @ProductID;";
                    AddParameter(command, "@ProductID", product.ProductID);
                    if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                        throw new InvalidOperationException("The product no longer exists. Refresh the inventory and try again.");
                }
            }
        }

        private static void AddParameters(IDbCommand command, Product product)
        {
            AddParameter(command, "@CategoryID", product.CategoryID);
            AddParameter(command, "@ProductCode", product.ProductCode);
            AddParameter(command, "@ProductName", product.ProductName);
            AddParameter(command, "@Description", product.Description ?? string.Empty);
            AddParameter(command, "@SellingPrice", product.SellingPrice);
            AddParameter(command, "@CostPrice", product.CostPrice);
            AddParameter(command, "@StockQuantity", product.StockQuantity);
            AddParameter(command, "@CriticalStockLevel", product.CriticalStockLevel);
            AddParameter(command, "@ImagePath", string.IsNullOrWhiteSpace(product.ProductImage) ? (object)DBNull.Value : product.ProductImage);
            AddParameter(command, "@IsActive", product.IsActive);
        }

        private static void AddParameter(IDbCommand command, string name, object value)
        {
            IDbDataParameter parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
    }
}
