using System;
using System.Collections.Generic;
using System.Data;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Interfaces;

namespace UMVC_Canteen_InventorySystem.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDatabaseConnection database;

        public ProductRepository(IDatabaseConnection database)
        {
            this.database = database;
        }

        public List<Product> GetActiveProducts()
        {
            List<Product> products = new List<Product>();

            using (IDbConnection conn = database.GetConnection())
            {
                conn.Open();

                string query = @"
                    SELECT
                        ProductID,
                        ProductCode,
                        ProductName,
                        SellingPrice,
                        StockQuantity,
                        CriticalStockLevel
                    FROM products
                    WHERE IsActive = 1";

                using (IDbCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandText = query;

                    using (IDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Product product = new Product
                            {
                                ProductID =
                                    Convert.ToInt32(reader["ProductID"]),

                                ProductCode =
                                    reader["ProductCode"].ToString(),

                                ProductName =
                                    reader["ProductName"].ToString(),

                                SellingPrice =
                                    Convert.ToDecimal(reader["SellingPrice"]),

                                StockQuantity =
                                    Convert.ToInt32(reader["StockQuantity"]),

                                CriticalStockLevel =
                                    Convert.ToInt32(reader["CriticalStockLevel"]),

                                IsActive = true
                            };

                            products.Add(product);
                        }
                    }
                }
            }

            return products;
        }
    }
}