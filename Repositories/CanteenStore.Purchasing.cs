using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Repositories
{
    internal static partial class CanteenStore
    {
        internal static void CreateSupplier(string name, string contact, string address, string email, string phone, bool active = true)
        {
            if (string.IsNullOrWhiteSpace(contact) || string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Enter the contact person, contact number, email address, and business address.");
            ValidateSupplier(name, contact, address, email, phone);
            Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin);
                if (Read(connection, transaction, "SELECT SupplierID FROM suppliers WHERE SupplierName=@p0", name).Rows.Count > 0)
                    throw new ArgumentException("A supplier with this name already exists.");
                int id = Insert(connection, transaction, @"INSERT INTO suppliers (SupplierName,ContactPerson,Address,Email,Phone,IsActive)
                    VALUES (@p0,@p1,@p2,@p3,@p4,@p5)", name, contact, address, email, phone, active);
                Audit(connection, transaction, actor, "Supplier created", name);
                return id;
            });
        }

        internal static DataTable SupplierDirectory() => Read(@"SELECT SupplierID,SupplierName,ContactPerson,Address,Email,Phone,IsActive
            FROM suppliers ORDER BY SupplierName,SupplierID");

        private static void ValidateSupplier(string name, string contact, string address, string email, string phone)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length > 150 || contact.Length > 120 ||
                address.Length > 255 || email.Length > 254 || phone.Length > 40)
                throw new ArgumentException("Enter a supplier name and keep contact fields within their available lengths.");
            if (email.Length == 0) return;
            try
            {
                if (new System.Net.Mail.MailAddress(email).Address != email) throw new FormatException();
            }
            catch (FormatException)
            {
                throw new ArgumentException("Enter a valid email address.");
            }
        }

        internal static void UpdateSupplier(int supplierId, string name, string contact, string address,
            string email, string phone, bool active)
        {
            ValidateSupplier(name, contact, address, email, phone);
            Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin);
                var supplier = Read(connection, transaction, "SELECT IsActive FROM suppliers WHERE SupplierID=@p0 FOR UPDATE", supplierId);
                if (supplier.Rows.Count != 1) throw new InvalidOperationException("This supplier no longer exists.");
                if (Read(connection, transaction, "SELECT SupplierID FROM suppliers WHERE SupplierName=@p0 AND SupplierID<>@p1",
                    name, supplierId).Rows.Count > 0)
                    throw new ArgumentException("A supplier with this name already exists.");
                Execute(connection, transaction, @"UPDATE suppliers SET SupplierName=@p0,ContactPerson=@p1,Address=@p2,
                    Email=@p3,Phone=@p4,IsActive=@p5 WHERE SupplierID=@p6", name, contact, address, email, phone, active, supplierId);
                string action = active == Convert.ToBoolean(supplier.Rows[0]["IsActive"]) ? "Supplier updated" :
                    active ? "Supplier activated" : "Supplier deactivated";
                Audit(connection, transaction, actor, action, name);
                return supplierId;
            });
        }

        internal static DataTable OrderHeader(int orderId) => Read(@"SELECT o.PurchaseOrderNumber,o.Status,o.CreatedAt,o.ExpectedDeliveryDate,
            o.Notes,u.FullName AS CreatedBy,s.SupplierName,s.ContactPerson,s.Phone,s.Email,s.Address
            FROM purchase_orders o JOIN suppliers s USING (SupplierID) JOIN users u ON u.UserID=o.CreatedByUserID
            WHERE o.PurchaseOrderID=@p0", orderId);

        internal static DataTable OrderReceipts(int orderId) => Read(@"SELECT m.RecordedAt,u.FullName,p.ProductName,
            m.QuantityChange,i.UnitOfMeasurementSnapshot
            FROM inventory_transactions m JOIN purchase_order_items i USING (PurchaseOrderItemID)
            JOIN products p ON p.ProductID=i.ProductID JOIN users u ON u.UserID=m.RecordedByUserID
            WHERE i.PurchaseOrderID=@p0 AND m.MovementType='StockIn' ORDER BY m.InventoryTransactionID", orderId);

        internal static DataTable ReceivingReport() => Read(@"SELECT o.PurchaseOrderNumber,s.SupplierName,
            m.RecordedAt,u.FullName,p.ProductName,m.QuantityChange,i.UnitOfMeasurementSnapshot
            FROM inventory_transactions m JOIN purchase_order_items i USING (PurchaseOrderItemID)
            JOIN purchase_orders o USING (PurchaseOrderID) JOIN suppliers s ON s.SupplierID=o.SupplierID
            JOIN products p ON p.ProductID=i.ProductID JOIN users u ON u.UserID=m.RecordedByUserID
            WHERE m.MovementType='StockIn' ORDER BY m.InventoryTransactionID DESC");

        internal static DataTable Orders() => Read(@"SELECT o.PurchaseOrderID,o.PurchaseOrderNumber AS OrderNumber,
            s.SupplierName,o.CreatedAt AS OrderDate,o.ExpectedDeliveryDate AS ExpectedDate,o.Status,
            COALESCE(SUM(i.QuantityOrdered*i.UnitCost),0) AS Total
            FROM purchase_orders o JOIN suppliers s USING (SupplierID)
            LEFT JOIN purchase_order_items i USING (PurchaseOrderID)
            GROUP BY o.PurchaseOrderID,o.PurchaseOrderNumber,s.SupplierName,o.CreatedAt,o.ExpectedDeliveryDate,o.Status
            ORDER BY o.PurchaseOrderID DESC");

        internal static IList<Product> ProductsForSupplier(int supplierId) =>
            Read(@"SELECT ProductID,ProductName,ProductCode,StockQuantity,CostPrice,UnitOfMeasurement
                FROM products WHERE SupplierID=@p0 AND IsActive=TRUE ORDER BY ProductName,ProductID", supplierId)
                .Rows.Cast<DataRow>().Select(row => new Product
                {
                    ProductID = (int)row["ProductID"],
                    ProductName = (string)row["ProductName"],
                    ProductCode = (string)row["ProductCode"],
                    StockQuantity = (int)row["StockQuantity"],
                    CostPrice = (decimal)row["CostPrice"],
                    UnitOfMeasurement = row.Field<string>("UnitOfMeasurement")
                }).ToList();

        internal static DataTable OrderItems(int orderId) => Read(@"SELECT p.ProductName,p.ProductCode,i.QuantityOrdered,i.UnitCost,
            i.UnitOfMeasurementSnapshot,i.QuantityOrdered*i.UnitCost AS LineTotal
            FROM purchase_order_items i JOIN products p USING (ProductID)
            WHERE i.PurchaseOrderID=@p0 ORDER BY i.PurchaseOrderItemID", orderId);

        internal static void CreateOrder(string number, int supplier, DateTime expected, string notes, IList<OrderLine> lines, bool draft = false)
        {
            if (lines.Count == 0 || lines.Any(line => line.Quantity < 1 || !Utilities.Peso.IsValidProductPrice(line.UnitCost)))
                throw new ArgumentException("Add at least one valid order line.");
            if (notes.Length > 500) throw new ArgumentException("Use 500 characters or fewer for order notes.");
            Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin);
                if (Read(connection, transaction, "SELECT SupplierID FROM suppliers WHERE SupplierID=@p0 AND IsActive=1 FOR SHARE",
                    supplier).Rows.Count == 0) throw new InvalidOperationException("Choose an active supplier.");
                ValidateOrderProducts(connection, transaction, supplier, lines.Select(line => line.ProductId));

                int order = Insert(connection, transaction, @"INSERT INTO purchase_orders
                    (SupplierID,CreatedByUserID,PurchaseOrderNumber,ExpectedDeliveryDate,Status,Notes)
                    VALUES (@p0,@p1,@p2,@p3,@p4,@p5)", supplier, actor, number, expected.Date, draft ? "Draft" : "Ordered", notes);
                foreach (var line in lines)
                    Execute(connection, transaction, @"INSERT INTO purchase_order_items
                        (PurchaseOrderID,ProductID,QuantityOrdered,UnitCost,UnitOfMeasurementSnapshot)
                        VALUES (@p0,@p1,@p2,@p3,(SELECT UnitOfMeasurement FROM products WHERE ProductID=@p1))",
                        order, line.ProductId, line.Quantity, line.UnitCost);
                Audit(connection, transaction, actor, draft ? "Purchase order draft saved" : "Purchase order submitted", number);
                return order;
            });
        }

        private static void ValidateOrderProducts(MySql.Data.MySqlClient.MySqlConnection connection,
            MySql.Data.MySqlClient.MySqlTransaction transaction, int supplier, IEnumerable<int> productIds)
        {
            foreach (int productId in productIds.Distinct().OrderBy(id => id))
                if (Read(connection, transaction, @"SELECT ProductID FROM products
                    WHERE ProductID=@p0 AND SupplierID=@p1 AND IsActive=TRUE FOR SHARE", productId, supplier).Rows.Count == 0)
                    throw new InvalidOperationException("Every product must be active and assigned to the selected supplier.");
        }

        internal static void ChangeOrderStatus(int orderId, bool submit)
        {
            Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin);
                var orders = Read(connection, transaction, @"SELECT PurchaseOrderNumber,Status,SupplierID
                    FROM purchase_orders WHERE PurchaseOrderID=@p0 FOR UPDATE", orderId);
                if (orders.Rows.Count == 0) throw new InvalidOperationException("This order no longer exists.");
                var order = orders.Rows[0];
                string status = (string)order["Status"];
                var lines = Read(connection, transaction, OrderDeliveryLines, orderId);
                if (submit)
                {
                    if (status != "Draft" || lines.Rows.Count == 0)
                        throw new InvalidOperationException("Only a draft order with items can be submitted.");
                    int supplier = (int)order["SupplierID"];
                    if (Read(connection, transaction, "SELECT SupplierID FROM suppliers WHERE SupplierID=@p0 AND IsActive=1 FOR SHARE",
                        supplier).Rows.Count == 0) throw new InvalidOperationException("The supplier is inactive. Reactivate it before submitting.");
                    ValidateOrderProducts(connection, transaction, supplier, lines.Rows.Cast<DataRow>().Select(line => (int)line["ProductID"]));
                    Execute(connection, transaction, "UPDATE purchase_orders SET Status='Ordered' WHERE PurchaseOrderID=@p0", orderId);
                }
                else
                {
                    if ((status != "Draft" && status != "Ordered") || lines.Rows.Cast<DataRow>().Any(line => Convert.ToInt32(line["Received"]) > 0))
                        throw new InvalidOperationException("Only drafts and pending orders with no received items can be cancelled.");
                    Execute(connection, transaction, "UPDATE purchase_orders SET Status='Cancelled' WHERE PurchaseOrderID=@p0", orderId);
                }
                Audit(connection, transaction, actor, submit ? "Purchase order submitted" : "Purchase order cancelled",
                    (string)order["PurchaseOrderNumber"]);
                return orderId;
            });
        }

        private const string OrderDeliveryLines = @"SELECT i.PurchaseOrderItemID,i.ProductID,i.QuantityOrdered,
            p.ProductName,i.UnitOfMeasurementSnapshot,
            COALESCE((SELECT SUM(m.QuantityChange) FROM inventory_transactions m
            WHERE m.PurchaseOrderItemID=i.PurchaseOrderItemID AND m.MovementType='StockIn'),0) AS Received
            FROM purchase_order_items i JOIN products p USING (ProductID)
            WHERE i.PurchaseOrderID=@p0 ORDER BY i.ProductID,i.PurchaseOrderItemID";

        internal static DataTable OrderDeliveryPreview(int orderId) => Read(OrderDeliveryLines, orderId);

        internal static int OutstandingOrderQuantity(DataRow line) =>
            (int)line["QuantityOrdered"] - Convert.ToInt32(line["Received"]);

        internal static bool ReceiveOrderItems(int order, IDictionary<int, int> quantities, IDictionary<int, int> expectedOutstanding)
        {
            return Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin, Clerk);
                var orders = Read(connection, transaction, @"SELECT PurchaseOrderNumber,Status FROM purchase_orders
                    WHERE PurchaseOrderID=@p0 FOR UPDATE", order);
                if (orders.Rows.Count == 0 || (string)orders.Rows[0]["Status"] != "Ordered")
                    throw new InvalidOperationException("Only pending orders can be received. This order may already have been received.");
                DataRow header = orders.Rows[0];
                var lines = Read(connection, transaction, OrderDeliveryLines, order);
                if (lines.Rows.Count == 0) throw new InvalidOperationException("Add order lines before receiving stock.");
                if (quantities.Count == 0 || quantities.Values.Any(quantity => quantity <= 0))
                    throw new ArgumentException("Enter a positive received quantity for at least one item.");
                var outstanding = lines.Rows.Cast<DataRow>().ToDictionary(line => (int)line["PurchaseOrderItemID"], OutstandingOrderQuantity);
                foreach (var entry in quantities)
                {
                    if (!outstanding.TryGetValue(entry.Key, out int remaining) ||
                        !expectedOutstanding.TryGetValue(entry.Key, out int observed) || observed != remaining)
                        throw new InvalidOperationException("Outstanding quantities changed. Reopen receiving and review the order.");
                    if (entry.Value > remaining)
                        throw new ArgumentException("Received quantity cannot exceed the outstanding quantity.");
                }

                foreach (DataRow line in lines.Rows)
                {
                    int lineId = (int)line["PurchaseOrderItemID"];
                    if (!quantities.TryGetValue(lineId, out int received)) continue;
                    int product = (int)line["ProductID"];
                    int before = (int)LockProduct(connection, transaction, product)["StockQuantity"];
                    Move(connection, transaction, product, actor, "StockIn", before, received, null,
                        null, null, (string)header["PurchaseOrderNumber"], null, lineId);
                    outstanding[lineId] -= received;
                }
                bool completed = outstanding.Values.All(remaining => remaining <= 0);
                if (completed)
                    Execute(connection, transaction, "UPDATE purchase_orders SET Status='Closed' WHERE PurchaseOrderID=@p0", order);
                Audit(connection, transaction, actor, completed ? "Purchase order received" : "Purchase order partially received",
                    (string)header["PurchaseOrderNumber"]);
                return completed;
            });
        }

        internal sealed class OrderLine
        {
            internal int ProductId;
            internal int Quantity;
            internal decimal UnitCost;
        }
    }
}
