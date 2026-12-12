using System;
using System.Data;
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

        internal static DataTable Suppliers() => Read(@"SELECT SupplierID, SupplierName, ContactPerson, Address, Email, Phone
            FROM suppliers WHERE IsActive=1 ORDER BY SupplierName, SupplierID");

        internal static DataTable Movements() => Read(@"SELECT m.RecordedAt,p.ProductName,m.MovementType,m.QuantityChange,
            CONCAT_WS(' · ',s.SupplierName,m.Reference,COALESCE(m.Notes,a.Reason)) AS Detail,u.FullName
            FROM inventory_transactions m JOIN products p USING (ProductID) JOIN users u ON u.UserID=m.RecordedByUserID
            LEFT JOIN stock_adjustments a USING (AdjustmentID)
            LEFT JOIN purchase_order_items poi USING (PurchaseOrderItemID)
            LEFT JOIN purchase_orders po USING (PurchaseOrderID)
            LEFT JOIN suppliers s ON s.SupplierID=COALESCE(m.SupplierID,po.SupplierID)
            ORDER BY m.InventoryTransactionID DESC LIMIT 200");

        internal static void SaveProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.ProductName) || string.IsNullOrWhiteSpace(product.ProductCode))
                throw new ArgumentException("Enter a product name and code.");
            if (product.CategoryID <= 0 || product.SellingPrice < 0 || product.CostPrice < 0 || product.StockQuantity < 0)
                throw new ArgumentException("Choose a category and enter nonnegative prices and quantities.");
            string barcode = BarcodeHelper.Normalize(product.Barcode);
            int id = Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin, Clerk);
                if (Read(connection, transaction, "SELECT CategoryID FROM categories WHERE CategoryID=@p0 AND IsActive=TRUE FOR SHARE",
                    product.CategoryID).Rows.Count != 1)
                    throw new ArgumentException("Choose an active product category.");
                if (barcode != null && Read(connection, transaction,
                    "SELECT ProductID FROM products WHERE Barcode=@p0 AND ProductID<>@p1", barcode, product.ProductID).Rows.Count > 0)
                    throw new ArgumentException("That barcode is already assigned to another product.");
                if (product.ProductID == 0)
                {
                    int newId = Insert(connection, transaction, @"INSERT INTO products
                        (CategoryID,ProductCode,Barcode,ProductName,Description,CostPrice,SellingPrice,ImagePath)
                        VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7)", product.CategoryID, product.ProductCode.Trim(),
                        barcode, product.ProductName.Trim(), product.Description, product.CostPrice, product.SellingPrice, product.ProductImage);
                    if (product.StockQuantity > 0)
                        Move(connection, transaction, newId, actor, "Opening", 0, product.StockQuantity, null, null, null, null, null);
                    Audit(connection, transaction, actor, "Product created", product.ProductCode);
                    return newId;
                }

                var old = LockProduct(connection, transaction, product.ProductID);
                bool managePrices = CurrentUser.Role == Admin;
                decimal oldPrice = (decimal)old["SellingPrice"];
                decimal newPrice = managePrices ? product.SellingPrice : oldPrice;
                decimal cost = managePrices ? product.CostPrice : (decimal)old["CostPrice"];
                Execute(connection, transaction, @"UPDATE products SET CategoryID=@p0,ProductCode=@p1,Barcode=@p2,ProductName=@p3,
                    Description=@p4,CostPrice=@p5,SellingPrice=@p6,ImagePath=@p7
                    WHERE ProductID=@p8", product.CategoryID, product.ProductCode.Trim(), barcode, product.ProductName.Trim(),
                    product.Description, cost, newPrice, product.ProductImage, product.ProductID);
                if (oldPrice != newPrice || cost != (decimal)old["CostPrice"])
                    Execute(connection, transaction, @"INSERT INTO audit_logs (ActorUserID,Action,TargetType,TargetID,Details)
                        VALUES (@p0,'Product price changed','Product',@p1,
                        JSON_OBJECT('oldPrice',@p2,'newPrice',@p3,'oldCost',@p4,'newCost',@p5))",
                        actor, product.ProductID, oldPrice, newPrice, old["CostPrice"], cost);
                Audit(connection, transaction, actor, "Product updated", product.ProductCode);
                return product.ProductID;
            });
            product.ProductID = id;
            product.Barcode = barcode;
        }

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
                    case "StockOut": delta = -amount; break;
                    case "Adjustment": delta = amount - before; break;
                    default: throw new ArgumentException("Choose a stock operation.");
                }
                if (delta == 0) return before;
                int? adjustment = null;
                if (type == "Adjustment")
                    adjustment = Insert(connection, transaction, "INSERT INTO stock_adjustments (Reason,Reference) VALUES (@p0,@p1)",
                        string.IsNullOrWhiteSpace(note) ? "Physical count correction" : note, reference);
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
                SupplierID,MovementType,QuantityChange,QuantityAfter,Reference,Notes)
                VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7,@p8,@p9,@p10,@p11,@p12)",
                Guid.NewGuid().ToString(), product, actor, adjustment, saleItem, refundItem, purchaseOrderItem,
                supplier, type, delta, after, reference, note);
            return after;
        }
    }
}
