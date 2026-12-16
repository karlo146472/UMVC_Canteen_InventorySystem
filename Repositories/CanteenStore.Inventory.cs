using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Repositories
{
    internal static partial class CanteenStore
    {
        internal static int CreateCategory(string name, string description)
        {
            name = name?.Trim();
            description = description?.Trim();
            if (string.IsNullOrEmpty(name) || name.Length > 100)
                throw new ArgumentException("Enter a category name of up to 100 characters.");
            if (description?.Length > 255)
                throw new ArgumentException("Keep the description to 255 characters or fewer.");

            try
            {
                return Transaction((connection, transaction) =>
                {
                    int actor = Actor(connection, transaction, Admin);
                    int category = Insert(connection, transaction, @"INSERT INTO categories (CategoryName,Description)
                        VALUES (@p0,@p1)", name, string.IsNullOrEmpty(description) ? null : description);
                    Audit(connection, transaction, actor, "Product category created", name);
                    return category;
                });
            }
            catch (MySqlException exception) when (exception.Number == 1062)
            {
                throw new ArgumentException("A category with this name already exists.", exception);
            }
        }

        internal static DataTable RegisterAvailability() =>
            Read(@"SELECT p.ProductID, p.ProductName, p.CategoryID, c.CategoryName,
                p.ProductCode, p.Barcode, p.SellingPrice, p.StockQuantity, p.UnitOfMeasurement
                FROM products p JOIN categories c USING (CategoryID) WHERE p.IsActive=TRUE");

        internal static DataTable Suppliers() => Read(@"SELECT SupplierID, SupplierName, ContactPerson, Address, Email, Phone
            FROM suppliers WHERE IsActive=1 ORDER BY SupplierName, SupplierID");

        internal static DataTable Movements() => Read(@"SELECT m.RecordedAt,p.ProductName,m.MovementType,m.QuantityChange,
            CONCAT_WS(' · ',s.SupplierName,m.Reference,COALESCE(m.Notes,a.Reason)) AS Detail,u.FullName,m.UnitOfMeasurementSnapshot AS UnitOfMeasurement
            FROM inventory_transactions m JOIN products p USING (ProductID) JOIN users u ON u.UserID=m.RecordedByUserID
            LEFT JOIN stock_adjustments a USING (AdjustmentID)
            LEFT JOIN purchase_order_items poi USING (PurchaseOrderItemID)
            LEFT JOIN purchase_orders po USING (PurchaseOrderID)
            LEFT JOIN suppliers s ON s.SupplierID=COALESCE(m.SupplierID,po.SupplierID)
            ORDER BY m.InventoryTransactionID DESC LIMIT 200");

        internal static string PreviewProductCode(int categoryId)
        {
            using (var connection = Open())
            {
                DataTable category = Read(connection, null,
                    "SELECT CategoryName FROM categories WHERE CategoryID=@p0 AND IsActive=TRUE", categoryId);
                if (category.Rows.Count == 0)
                    return string.Empty;

                return NextProductCode(connection, null, categoryId, (string)category.Rows[0]["CategoryName"]);
            }
        }

        private static string NextProductCode(MySqlConnection connection, MySqlTransaction transaction,
            int categoryId, string categoryName)
        {
            var categoryCodes = Read(connection, transaction,
                "SELECT ProductCode FROM products WHERE CategoryID=@p0 ORDER BY ProductID", categoryId);
            string prefix = categoryCodes.Rows.Cast<DataRow>()
                .Select(row => Regex.Match((string)row["ProductCode"], @"^([A-Z][A-Z0-9]{0,11})-[0-9]+$", RegexOptions.IgnoreCase))
                .Where(match => match.Success)
                .Select(match => match.Groups[1].Value.ToUpperInvariant())
                .FirstOrDefault();

            if (prefix == null)
            {
                string letters = Regex.Replace(categoryName.ToUpperInvariant(), "[^A-Z]", "");
                prefix = letters == "SNACKS" ? "SNK" : string.Concat(letters.Take(3));
                if (prefix.Length == 0)
                    prefix = "CAT" + categoryId.ToString(CultureInfo.InvariantCulture);
            }

            long lastNumber = 0;
            var codes = Read(connection, transaction, "SELECT ProductCode FROM products WHERE ProductCode LIKE @p0", prefix + "-%");
            foreach (DataRow row in codes.Rows)
            {
                string suffix = ((string)row["ProductCode"]).Substring(prefix.Length + 1);
                if (long.TryParse(suffix, NumberStyles.None, CultureInfo.InvariantCulture, out long number))
                    lastNumber = Math.Max(lastNumber, number);
            }
            return prefix + "-" + checked(lastNumber + 1).ToString("D3", CultureInfo.InvariantCulture);
        }

        internal const string DuplicateProductBarcodeMessage = "That barcode is already assigned to another product. Enter or scan a different barcode.";

        // A duplicate barcode is a validation result. Other save failures still propagate to the caller.
        internal static bool TrySaveProduct(Product product, int? supplierId = null, bool generateCode = false,
            int? updatedThreshold = null)
        {
            if (product.ProductID != 0 && supplierId.HasValue)
                throw new ArgumentException("The assigned supplier is read-only for existing products.");
            if (string.IsNullOrWhiteSpace(product.ProductName) || (!generateCode && string.IsNullOrWhiteSpace(product.ProductCode)))
                throw new ArgumentException("Enter a product name and code.");
            if (product.CategoryID <= 0 || product.StockQuantity < 0)
                throw new ArgumentException("Choose a category and enter a nonnegative quantity.");
            if (updatedThreshold.HasValue && updatedThreshold.Value < 1)
                throw new ArgumentException("Enter a whole number of 1 or more for critical stock level.");
            if (!ProductUnits.IsValid(product.UnitOfMeasurement))
                throw new ArgumentException("Select a unit of measurement.");
            string barcode = BarcodeHelper.Normalize(product.Barcode);
            string savedCode = product.ProductCode;
            int id = Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin, Clerk);
                if (supplierId.HasValue)
                {
                    if (Read(connection, transaction, @"SELECT SupplierID FROM suppliers
                        WHERE SupplierID=@p0 AND IsActive=1 FOR SHARE", supplierId.Value).Rows.Count == 0)
                        throw new ArgumentException("Choose an active supplier.");
                }
                const string categoryLookup = "SELECT CategoryName FROM categories WHERE CategoryID=@p0 AND IsActive=TRUE";
                DataTable category = Read(connection, transaction, categoryLookup + (generateCode ? " FOR UPDATE" : " FOR SHARE"),
                    product.CategoryID);
                if (category.Rows.Count != 1)
                    throw new ArgumentException("Choose an active product category.");
                if (!Peso.IsValidProductPrice(product.SellingPrice) || !Peso.IsValidProductPrice(product.CostPrice))
                    throw new ArgumentException("Enter nonnegative prices with up to two decimal places within the supported range.");
                if (barcode != null && Read(connection, transaction,
                    "SELECT ProductID FROM products WHERE Barcode=@p0 AND ProductID<>@p1", barcode, product.ProductID).Rows.Count > 0)
                    return 0;
                if (product.ProductID == 0)
                {
                    int newId;
                    for (int attempt = 0; ; attempt++)
                    {
                        if (generateCode)
                            savedCode = NextProductCode(connection, transaction, product.CategoryID, (string)category.Rows[0]["CategoryName"]);
                        try
                        {
                            newId = Insert(connection, transaction, @"INSERT INTO products
                                (CategoryID,ProductCode,Barcode,ProductName,Description,CostPrice,SellingPrice,ImagePath,CriticalStockLevel,UnitOfMeasurement)
                                VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9)", product.CategoryID, savedCode.Trim(),
                                barcode, product.ProductName.Trim(), product.Description, product.CostPrice, product.SellingPrice, product.ProductImage,
                                product.CriticalStockLevel, product.UnitOfMeasurement);
                            break;
                        }
                        catch (MySqlException exception) when (IsDuplicateProductBarcode(exception))
                        {
                            return 0;
                        }
                        catch (MySqlException exception) when (generateCode && attempt < 2 && exception.Number == 1062 &&
                            exception.Message.IndexOf("uq_products_ProductCode", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            // Another category or a manual entry used the same prefix and number.
                        }
                    }
                    if (supplierId.HasValue)
                        Execute(connection, transaction, "UPDATE products SET SupplierID=@p0 WHERE ProductID=@p1",
                            supplierId.Value, newId);
                    if (product.StockQuantity > 0)
                        Move(connection, transaction, newId, actor, "Opening", 0, product.StockQuantity, null, null, null, null, null);
                    Audit(connection, transaction, actor, "Product created", savedCode);
                    return newId;
                }

                var old = LockProduct(connection, transaction, product.ProductID);
                decimal oldPrice = (decimal)old["SellingPrice"];
                decimal newPrice = product.SellingPrice;
                decimal cost = product.CostPrice;
                bool categoryChanged = (int)old["CategoryID"] != product.CategoryID;
                if (generateCode && !categoryChanged)
                    savedCode = (string)old["ProductCode"];

                for (int attempt = 0; ; attempt++)
                {
                    if (generateCode && categoryChanged)
                        savedCode = NextProductCode(connection, transaction, product.CategoryID, (string)category.Rows[0]["CategoryName"]);
                    try
                    {
                        Execute(connection, transaction, @"UPDATE products SET CategoryID=@p0,ProductCode=@p1,Barcode=@p2,ProductName=@p3,
                            Description=@p4,CostPrice=@p5,SellingPrice=@p6,ImagePath=@p7,
                            CriticalStockLevel=COALESCE(@p9, CriticalStockLevel),UnitOfMeasurement=@p10
                            WHERE ProductID=@p8", product.CategoryID, savedCode.Trim(), barcode, product.ProductName.Trim(),
                            product.Description, cost, newPrice, product.ProductImage, product.ProductID, updatedThreshold, product.UnitOfMeasurement);
                        break;
                    }
                    catch (MySqlException exception) when (IsDuplicateProductBarcode(exception))
                    {
                        return 0;
                    }
                    catch (MySqlException exception) when (generateCode && categoryChanged && attempt < 2 && exception.Number == 1062 &&
                        exception.Message.IndexOf("uq_products_ProductCode", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        // Retry if another category or a manual entry claimed the next code.
                    }
                }
                if (oldPrice != newPrice || cost != (decimal)old["CostPrice"])
                    Execute(connection, transaction, @"INSERT INTO audit_logs (ActorUserID,Action,TargetType,TargetID,Details)
                        VALUES (@p0,'Product price changed','Product',@p1,
                        JSON_OBJECT('oldPrice',@p2,'newPrice',@p3,'oldCost',@p4,'newCost',@p5))",
                        actor, product.ProductID, oldPrice, newPrice, old["CostPrice"], cost);
                Audit(connection, transaction, actor, "Product updated", savedCode);
                return product.ProductID;
            });
            if (id == 0) return false;
            product.ProductID = id;
            if (generateCode) product.ProductCode = savedCode;
            product.Barcode = barcode;
            if (supplierId.HasValue) product.SupplierID = supplierId;
            if (updatedThreshold.HasValue) product.CriticalStockLevel = updatedThreshold.Value;
            return true;
        }

        private static bool IsDuplicateProductBarcode(MySqlException exception) => exception.Number == 1062 &&
            exception.Message.IndexOf("uq_products_Barcode", StringComparison.OrdinalIgnoreCase) >= 0;

        private static DataRow LockProduct(MySqlConnection connection, MySqlTransaction transaction, int product)
        {
            var table = Read(connection, transaction, "SELECT * FROM products WHERE ProductID=@p0 FOR UPDATE", product);
            if (table.Rows.Count == 0) throw new InvalidOperationException("The product no longer exists.");
            return table.Rows[0];
        }

        internal static int PostStock(int product, string type, int amount, int? supplier, string reference, string note)
        {
            if (amount < 0 || (type != "Adjustment" && amount == 0))
                throw new ArgumentException("Enter a valid stock quantity.");
            return Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin, Clerk);
                var item = LockProduct(connection, transaction, product);
                if (!Convert.ToBoolean(item["IsActive"])) throw new InvalidOperationException("The product is inactive.");
                int before = (int)item["StockQuantity"];
                int delta;
                switch (type)
                {
                    case "StockIn": delta = amount; break;
                    case "StockOut":
                        delta = -amount;
                        if (string.IsNullOrWhiteSpace(reference))
                            reference = NewReference("BATCH");
                        break;
                    case "Adjustment": delta = amount - before; break;
                    default: throw new ArgumentException("Choose a stock operation.");
                }
                if (delta == 0) return before;
                int? adjustment = null;
                if (type == "Adjustment")
                {
                    if (string.IsNullOrWhiteSpace(reference))
                        reference = NewReference("COUNT");
                    adjustment = Insert(connection, transaction, "INSERT INTO stock_adjustments (Reason,Reference) VALUES (@p0,@p1)",
                        string.IsNullOrWhiteSpace(note) ? "Physical count correction" : note, reference);
                }
                int after = Move(connection, transaction, product, actor, type, before, delta, supplier, null, null,
                    reference, adjustment.HasValue ? null : note, adjustment: adjustment);
                Audit(connection, transaction, actor, "Stock " + type, Convert.ToString(item["ProductCode"]) + ": " + delta);
                return after;
            });
        }

        private static int Move(MySqlConnection connection, MySqlTransaction transaction, int product, int actor,
            string type, int before, int delta, int? supplier, int? saleItem, int? refundItem, string reference, string note,
            int? purchaseOrderItem = null, int? adjustment = null)
        {
            int after = checked(before + delta);
            if (after < 0) throw new InvalidOperationException("The product does not have enough stock.");
            Execute(connection, transaction, "UPDATE products SET StockQuantity=@p0 WHERE ProductID=@p1", after, product);
            Execute(connection, transaction, @"INSERT INTO inventory_transactions
                (MovementKey,ProductID,RecordedByUserID,AdjustmentID,SaleItemID,RefundItemID,PurchaseOrderItemID,
                SupplierID,MovementType,QuantityChange,QuantityAfter,Reference,Notes,UnitOfMeasurementSnapshot)
                SELECT @p0,ProductID,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12,UnitOfMeasurement
                FROM products WHERE ProductID=@p1",
                Guid.NewGuid().ToString(), product, actor, adjustment, saleItem, refundItem, purchaseOrderItem,
                supplier, type, delta, after, reference, note);
            return after;
        }
    }
}
