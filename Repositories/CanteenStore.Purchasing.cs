using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Repositories
{
    internal static partial class CanteenStore
    {
        internal static void CreateSupplier(string name, string contact, string address, string email, string phone)
        {
            Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin);
                if (Read(connection, transaction, "SELECT SupplierID FROM suppliers WHERE SupplierName=@p0", name).Rows.Count > 0)
                    throw new ArgumentException("A supplier with this name already exists.");
                int id = Insert(connection, transaction, @"INSERT INTO suppliers (SupplierName,ContactPerson,Address,Email,Phone)
                    VALUES (@p0,@p1,@p2,@p3,@p4)", name, contact, address, email, phone);
                Audit(connection, transaction, actor, "Supplier created", name);
                return id;
            });
        }

        internal static DataTable Orders() => Read(@"SELECT o.PurchaseOrderID,o.PurchaseOrderNumber AS OrderNumber,
            s.SupplierName,o.CreatedAt AS OrderDate,o.ExpectedDeliveryDate AS ExpectedDate,o.Status,
            COALESCE(SUM(i.QuantityOrdered*i.UnitCost),0) AS Total
            FROM purchase_orders o JOIN suppliers s USING (SupplierID)
            LEFT JOIN purchase_order_items i USING (PurchaseOrderID)
            GROUP BY o.PurchaseOrderID,o.PurchaseOrderNumber,s.SupplierName,o.CreatedAt,o.ExpectedDeliveryDate,o.Status
            ORDER BY o.PurchaseOrderID DESC");

        internal static void CreateOrder(string number, int supplier, DateTime expected, string notes, IList<OrderLine> lines)
        {
            if (lines.Count == 0 || lines.Any(line => line.Quantity < 1 || line.UnitCost < 0))
                throw new ArgumentException("Add at least one valid order line.");
            Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin);
                if (Read(connection, transaction, "SELECT SupplierID FROM suppliers WHERE SupplierID=@p0 AND IsActive=1 FOR SHARE",
                    supplier).Rows.Count == 0) throw new InvalidOperationException("Choose an active supplier.");
                int order = Insert(connection, transaction, @"INSERT INTO purchase_orders
                    (SupplierID,CreatedByUserID,PurchaseOrderNumber,ExpectedDeliveryDate,Status,Notes)
                    VALUES (@p0,@p1,@p2,@p3,'Ordered',@p4)", supplier, actor, number, expected.Date, notes);
                foreach (var line in lines)
                    Execute(connection, transaction, @"INSERT INTO purchase_order_items
                        (PurchaseOrderID,ProductID,QuantityOrdered,UnitCost) VALUES (@p0,@p1,@p2,@p3)",
                        order, line.ProductId, line.Quantity, line.UnitCost);
                Audit(connection, transaction, actor, "Purchase order created", number);
                return order;
            });
        }

        internal static void ReceiveOrder(int order)
        {
            Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin, Clerk);
                var orders = Read(connection, transaction, @"SELECT PurchaseOrderNumber,Status FROM purchase_orders
                    WHERE PurchaseOrderID=@p0 FOR UPDATE", order);
                if (orders.Rows.Count == 0 || (string)orders.Rows[0]["Status"] != "Ordered")
                    throw new InvalidOperationException("This order has no outstanding delivery.");
                DataRow header = orders.Rows[0];
                var lines = Read(connection, transaction, @"SELECT i.PurchaseOrderItemID,i.ProductID,i.QuantityOrdered,
                    COALESCE((SELECT SUM(m.QuantityChange) FROM inventory_transactions m
                    WHERE m.PurchaseOrderItemID=i.PurchaseOrderItemID AND m.MovementType='StockIn'),0) AS Received
                    FROM purchase_order_items i WHERE i.PurchaseOrderID=@p0 ORDER BY i.ProductID,i.PurchaseOrderItemID", order);
                if (lines.Rows.Count == 0) throw new InvalidOperationException("Add order lines before receiving stock.");
                foreach (DataRow line in lines.Rows)
                {
                    int remaining = (int)line["QuantityOrdered"] - Convert.ToInt32(line["Received"]);
                    if (remaining <= 0) continue;
                    int product = (int)line["ProductID"];
                    int before = (int)LockProduct(connection, transaction, product)["StockQuantity"];
                    Move(connection, transaction, product, actor, "StockIn", before, remaining, null,
                        null, null, (string)header["PurchaseOrderNumber"], null, (int)line["PurchaseOrderItemID"]);
                }
                Execute(connection, transaction, "UPDATE purchase_orders SET Status='Closed' WHERE PurchaseOrderID=@p0", order);
                Audit(connection, transaction, actor, "Purchase order received", (string)header["PurchaseOrderNumber"]);
                return order;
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
