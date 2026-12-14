using System;
using System.Collections.Generic;
using System.Data;
using UMVC_Canteen_InventorySystem.Interfaces;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Services;
using UMVC_Canteen_InventorySystem.Utilities;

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
            const string sql = @"WITH RECURSIVE calendar_days AS (
                    SELECT DATE(@WindowStart + INTERVAL @BusinessOffsetHours HOUR) AS BusinessDay
                    UNION ALL
                    SELECT BusinessDay + INTERVAL 1 DAY FROM calendar_days
                    WHERE BusinessDay + INTERVAL 1 DAY < DATE(@WindowEnd + INTERVAL @BusinessOffsetHours HOUR)
                ),
                sales_in_window AS (
                    SELECT SaleID, DATE(PaidAt + INTERVAL @BusinessOffsetHours HOUR) AS BusinessDay
                    FROM sales WHERE Status = 'Paid' AND PaidAt >= @WindowStart AND PaidAt < @WindowEnd
                ),
                returned_units AS (
                    SELECT ri.SaleItemID, SUM(ri.Quantity) AS Units
                    FROM sales_in_window s JOIN refunds r USING (SaleID) JOIN refund_items ri USING (RefundID)
                    WHERE r.Status = 'Completed' GROUP BY ri.SaleItemID
                ),
                sales_by_day AS (
                    SELECT si.ProductID, s.BusinessDay,
                           SUM(GREATEST(si.Quantity - COALESCE(r.Units, 0), 0)) AS Units
                    FROM sales_in_window s JOIN sale_items si USING (SaleID)
                    LEFT JOIN returned_units r USING (SaleItemID)
                    GROUP BY si.ProductID, s.BusinessDay
                ),
                ranked_movements AS (
                    SELECT ProductID, DATE(RecordedAt + INTERVAL @BusinessOffsetHours HOUR) AS BusinessDay, QuantityAfter,
                           MAX(QuantityAfter) OVER product_day AS PeakStock,
                           ROW_NUMBER() OVER (
                               product_day ORDER BY RecordedAt DESC, InventoryTransactionID DESC
                           ) AS DayRank
                    FROM inventory_transactions WHERE RecordedAt >= @WindowStart AND RecordedAt < @WindowEnd
                    WINDOW product_day AS (PARTITION BY ProductID, DATE(RecordedAt + INTERVAL @BusinessOffsetHours HOUR))
                ),
                daily_movements AS (
                    SELECT ProductID, BusinessDay, QuantityAfter, PeakStock FROM ranked_movements WHERE DayRank = 1
                ),
                product_days AS (
                    SELECT p.ProductID, d.BusinessDay, m.PeakStock,
                           MAX(m.BusinessDay) OVER (
                               PARTITION BY p.ProductID ORDER BY d.BusinessDay
                               ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING
                           ) AS PreviousMovementDay
                    FROM products p CROSS JOIN calendar_days d
                    LEFT JOIN daily_movements m USING (ProductID, BusinessDay)
                    WHERE p.IsActive = TRUE
                ),
                opening_balances AS (
                    SELECT p.ProductID, (
                        SELECT m.QuantityAfter FROM inventory_transactions m
                        WHERE m.ProductID = p.ProductID AND m.RecordedAt < @WindowStart
                        ORDER BY m.RecordedAt DESC, m.InventoryTransactionID DESC LIMIT 1
                    ) AS QuantityAfter
                    FROM products p WHERE p.IsActive = TRUE
                ),
                demand AS (
                    SELECT d.ProductID, COALESCE(SUM(s.Units), 0) AS NetUnitsSold,
                           COUNT(CASE WHEN s.ProductID IS NOT NULL OR d.PeakStock > 0
                               OR COALESCE(previous.QuantityAfter, opening.QuantityAfter, 0) > 0
                               THEN 1 END) AS StockedDays
                    FROM product_days d
                    LEFT JOIN sales_by_day s USING (ProductID, BusinessDay)
                    LEFT JOIN daily_movements previous ON previous.ProductID = d.ProductID
                                                       AND previous.BusinessDay = d.PreviousMovementDay
                    JOIN opening_balances opening ON opening.ProductID = d.ProductID
                    GROUP BY d.ProductID
                )
                SELECT p.ProductID, p.SupplierID, s.SupplierName, p.CategoryID, c.CategoryName, p.ProductCode, p.Barcode, p.ProductName,
                       p.Description, p.UnitOfMeasurement, p.SellingPrice, p.CostPrice, p.StockQuantity, p.ImagePath AS ProductImage,
                       p.IsActive, p.CriticalStockLevel, demand.NetUnitsSold, demand.StockedDays
                FROM products p JOIN categories c USING (CategoryID) JOIN demand USING (ProductID)
                LEFT JOIN suppliers s ON s.SupplierID = p.SupplierID
                WHERE p.IsActive = TRUE ORDER BY p.ProductName;";
            var products = new List<Product>();
            using (IDbConnection connection = database.GetConnection())
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;
                DateTime windowEnd = StockThresholdPolicy.GetWindowEndUtc(DateTime.UtcNow);
                AddParameter(command, "@WindowStart", windowEnd.AddDays(-StockThresholdPolicy.HistoryDays));
                AddParameter(command, "@WindowEnd", windowEnd);
                AddParameter(command, "@BusinessOffsetHours", StockThresholdPolicy.BusinessUtcOffsetHours);
                connection.Open();
                using (IDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int threshold = Convert.ToInt32(reader["CriticalStockLevel"]);
                        products.Add(new Product
                        {
                            ProductID = Convert.ToInt32(reader["ProductID"]),
                            SupplierName = reader["SupplierName"] as string,
                            SupplierID = reader["SupplierID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["SupplierID"]),
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = Convert.ToString(reader["CategoryName"]),
                            ProductCode = Convert.ToString(reader["ProductCode"]),
                            Barcode = reader["Barcode"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Barcode"]),
                            ProductName = Convert.ToString(reader["ProductName"]),
                            Description = reader["Description"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Description"]),
                            SellingPrice = Convert.ToDecimal(reader["SellingPrice"]),
                            CostPrice = Convert.ToDecimal(reader["CostPrice"]),
                            UnitOfMeasurement = reader["UnitOfMeasurement"] as string,
                            StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
                            CriticalStockLevel = threshold > 0
                                ? threshold
                                : StockThresholdPolicy.Calculate(Convert.ToDecimal(reader["NetUnitsSold"]),
                                    Convert.ToInt32(reader["StockedDays"])),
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
                (CategoryID, ProductCode, Barcode, ProductName, Description, SellingPrice, CostPrice,
                 StockQuantity, ImagePath, IsActive, UnitOfMeasurement)
                VALUES (@CategoryID, @ProductCode, @Barcode, @ProductName, @Description, @SellingPrice, @CostPrice,
                        @StockQuantity, @ImagePath, @IsActive, @UnitOfMeasurement);";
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
                    Barcode = @Barcode,
                    ProductName = @ProductName, Description = @Description, SellingPrice = @SellingPrice,
                    CostPrice = @CostPrice, StockQuantity = @StockQuantity,
                    ImagePath = @ImagePath, IsActive = @IsActive,
                    UnitOfMeasurement = COALESCE(@UnitOfMeasurement, UnitOfMeasurement)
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
            AddParameter(command, "@UnitOfMeasurement", product.UnitOfMeasurement);
            AddParameter(command, "@Barcode", BarcodeHelper.Normalize(product.Barcode));
            AddParameter(command, "@ProductName", product.ProductName);
            AddParameter(command, "@Description", product.Description ?? string.Empty);
            AddParameter(command, "@SellingPrice", product.SellingPrice);
            AddParameter(command, "@CostPrice", product.CostPrice);
            AddParameter(command, "@StockQuantity", product.StockQuantity);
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
