using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Repositories
{
    internal static partial class CanteenStore
    {
        internal const decimal TaxRate = .08m;
        internal static decimal SaleTax(decimal subtotal) => Math.Round(subtotal * TaxRate, 2, MidpointRounding.AwayFromZero);

        internal static PosSaleReceipt FinishSale(string number, IList<PosCartLine> items, string method, decimal tendered) =>
            RecordSale(number, items, method, tendered, null, null, null).Receipt;

        internal static string VoidSale(string number, IList<PosCartLine> items, string reason, ManagerIdentity manager, string pin)
        {
            if (string.IsNullOrWhiteSpace(reason)) return "Select a reason for the void.";
            return RecordSale(number, items, null, 0m, reason, manager, pin).Error;
        }

        private static (PosSaleReceipt Receipt, string Error) RecordSale(string number, IList<PosCartLine> items, string method,
            decimal tendered, string voidReason, ManagerIdentity manager, string pin)
        {
            if (items.Count == 0 || items.Any(item => item.Quantity <= 0))
                throw new InvalidOperationException("Add items to the sale first.");
            bool isVoid = voidReason != null;
            return Transaction<(PosSaleReceipt Receipt, string Error)>((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin, Cashier);
                int approver = 0;
                if (isVoid)
                {
                    string error = ManagerApprovalError(connection, transaction, manager, pin, out approver);
                    if (error != null) return (null, error);
                }
                var existing = Read(connection, transaction, @"SELECT SaleID,Status FROM sales
                    WHERE SaleNumber=@p0 AND CashierUserID=@p1 FOR UPDATE", number, actor);
                string status = isVoid ? "Voided" : "Paid";
                if (existing.Rows.Count > 0)
                {
                    if (!string.Equals(Convert.ToString(existing.Rows[0]["Status"]), status, StringComparison.Ordinal))
                        throw new InvalidOperationException("This sale has already been recorded in a different state.");
                    return (ReadReceipt(connection, transaction, (int)existing.Rows[0]["SaleID"]), null);
                }

                decimal subtotal = items.Sum(item => item.LineTotal);
                decimal total = subtotal + SaleTax(subtotal);
                if (!isVoid && method != "Cash" && method != "Card") throw new ArgumentException("Select a tender type.");
                if (!isVoid && method == "Cash" && tendered < total) throw new ArgumentException("Cash received is below the amount due.");

                var recordedAt = DateTime.UtcNow;
                if (!isVoid && CurrentUser.Role == Cashier &&
                    !ReadOpeningFloat(Read(connection, transaction, OpeningFloatQuery, recordedAt.ToLocalTime().Date)).HasValue)
                    throw new InvalidOperationException("Enter today's opening float in Point of Sale before taking payment.");

                int saleId = Insert(connection, transaction, @"INSERT INTO sales
                    (CashierUserID,SaleNumber,CashierNameSnapshot,Status,OpenedAt,PaidAt)
                    VALUES (@p0,@p1,@p2,@p3,@p4,IF(@p3='Paid',@p4,NULL))",
                    actor, number, CurrentUser.Name, status, recordedAt);
                decimal allocatedSubtotal = 0m;
                foreach (var item in items.OrderBy(line => line.Product.ProductID))
                {
                    int productId = item.Product.ProductID;
                    DataRow product = LockProduct(connection, transaction, productId);
                    if (!isVoid && (!Convert.ToBoolean(product["IsActive"]) ||
                        (decimal)product["SellingPrice"] != item.Product.SellingPrice))
                        throw new InvalidOperationException(item.Product.ProductName + " has changed. Refresh the register and try again.");

                    decimal lineTax = SaleTax(allocatedSubtotal + item.LineTotal) - SaleTax(allocatedSubtotal);
                    allocatedSubtotal += item.LineTotal;
                    int lineId = Insert(connection, transaction, @"INSERT INTO sale_items
                        (SaleID,ProductID,Quantity,UnitPrice,ProductNameSnapshot,ProductCodeSnapshot,TaxAmount,UnitOfMeasurementSnapshot)
                        VALUES (@p0,@p1,@p2,@p3,@p4,@p5,@p6,@p7)", saleId, productId, item.Quantity,
                        item.Product.SellingPrice, item.Product.ProductName, item.Product.ProductCode, lineTax, product.Field<string>("UnitOfMeasurement"));
                    if (!isVoid)
                        Move(connection, transaction, productId, actor, "Sale", (int)product["StockQuantity"],
                            -item.Quantity, null, lineId, null, number, null);
                }
                if (isVoid)
                    Execute(connection, transaction, @"INSERT INTO voids
                        (RequestKey,SaleID,RequestedByUserID,DecidedByUserID,Reason,Status,RequestedAt,DecidedAt)
                        VALUES (@p0,@p1,@p2,@p3,@p4,'Approved',UTC_TIMESTAMP(6),UTC_TIMESTAMP(6))",
                        Guid.NewGuid().ToString(), saleId, actor, approver, voidReason);
                else
                    Execute(connection, transaction, @"INSERT INTO payments (SaleID,Method,Amount,CashTendered)
                        VALUES (@p0,@p1,@p2,@p3)", saleId, method, total, method == "Cash" ? (decimal?)tendered : null);
                Audit(connection, transaction, isVoid ? approver : actor, isVoid ? "Sale voided" : "Sale completed", number);
                return (ReadReceipt(connection, transaction, saleId), null);
            });
        }

        internal static string RecordItemVoid(string saleReference, Product product, int quantity,
            string reason, ManagerIdentity manager, string pin)
        {
            if (quantity <= 0 || string.IsNullOrWhiteSpace(reason))
                return "Select a product and enter a void reason.";

            return Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin, Cashier);
                string error = ManagerApprovalError(connection, transaction, manager, pin, out int approver);
                if (error != null) return error;
                Execute(connection, transaction, @"INSERT INTO audit_logs (ActorUserID,Action,TargetType,TargetID,Details)
                    VALUES (@p0,'Sale item voided','Product',@p1,
                        JSON_OBJECT('message',@p2,'requestedBy',@p3,'saleReference',@p4,'quantity',@p5,'reason',@p6))",
                    approver, product.ProductID, $"{quantity} × {product.ProductName} removed from {saleReference}. Reason: {reason}",
                    actor, saleReference, quantity, reason);
                return null;
            });
        }

        private static PosSaleReceipt ReadReceipt(MySqlConnection connection, MySqlTransaction transaction, int saleId)
        {
            var rows = Read(connection, transaction, @"SELECT s.SaleNumber,s.CashierNameSnapshot,s.Status,
                COALESCE(s.PaidAt,s.OpenedAt) AS RecordedAt,p.Method,p.Amount,p.CashTendered
                FROM sales s LEFT JOIN payments p USING (SaleID) WHERE s.SaleID=@p0", saleId);
            if (rows.Rows.Count == 0) throw new InvalidOperationException("This sale no longer exists.");
            DataRow row = rows.Rows[0];
            var lines = Read(connection, transaction, @"SELECT ProductID,Quantity,UnitPrice,TaxAmount,
                ProductNameSnapshot,ProductCodeSnapshot,UnitOfMeasurementSnapshot FROM sale_items WHERE SaleID=@p0 ORDER BY SaleItemID", saleId)
                .Rows.Cast<DataRow>().ToList();
            var items = lines.Select(line => new PosCartLine { Quantity = (int)line["Quantity"],
                Product = new Product { ProductID = (int)line["ProductID"], ProductName = (string)line["ProductNameSnapshot"],
                    UnitOfMeasurement = line.Field<string>("UnitOfMeasurementSnapshot"),
                    ProductCode = (string)line["ProductCodeSnapshot"], SellingPrice = (decimal)line["UnitPrice"] } }).ToList();
            decimal total = row.IsNull("Amount") ? 0m : (decimal)row["Amount"];
            decimal cash = row.IsNull("CashTendered") ? total : (decimal)row["CashTendered"];
            return new PosSaleReceipt { SaleID = saleId, ReceiptNumber = (string)row["SaleNumber"],
                CashierName = (string)row["CashierNameSnapshot"], PaidAt = LocalDate(row["RecordedAt"]),
                PaymentMethod = Convert.ToString(row["Method"]), Total = total, Subtotal = items.Sum(line => line.LineTotal),
                Tax = lines.Sum(line => (decimal)line["TaxAmount"]), AmountTendered = cash,
                Change = Math.Max(0m, cash - total), Items = items };
        }

        internal static PosSaleReceipt Receipt(int saleId)
        {
            using (var connection = Open()) return ReadReceipt(connection, null, saleId);
        }

        internal static DataTable Sales(int? cashier = null) => Read(@"SELECT s.SaleID,s.SaleNumber AS ReceiptNumber,
            COALESCE(s.PaidAt,s.OpenedAt) AS SaleDate,CASE
                WHEN s.Status='Voided' THEN 'Voided'
                WHEN COALESCE(r.Returned,0)=0 THEN 'Completed'
                WHEN r.Returned=(SELECT SUM(si.Quantity) FROM sale_items si WHERE si.SaleID=s.SaleID) THEN 'Refunded'
                ELSE 'PartiallyRefunded' END AS Status,
            COALESCE(p.Amount,0) AS TotalAmount,s.CashierNameSnapshot AS FullName,p.Method AS Tender
            FROM sales s LEFT JOIN payments p USING (SaleID)
            LEFT JOIN (
                SELECT f.SaleID,SUM(ri.Quantity) AS Returned FROM refunds f JOIN refund_items ri USING (RefundID)
                WHERE f.Status='Completed' GROUP BY f.SaleID
            ) r USING (SaleID)
            WHERE s.Status IN ('Paid','Voided') AND (@p0 IS NULL OR s.CashierUserID=@p0)
            ORDER BY s.SaleID DESC", cashier);

        private const string RefundSaleLookup = @"SELECT SaleID,CashierUserID,Status,SaleNumber,
            EXISTS (SELECT 1 FROM sale_items WHERE sale_items.SaleID=sales.SaleID) AS HasItems FROM sales";

        internal static (PosSaleReceipt Receipt, string Error) FindRefundableReceipt(string number)
        {
            return Transaction<(PosSaleReceipt Receipt, string Error)>((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin, Cashier);
                var sales = Read(connection, transaction, RefundSaleLookup + " WHERE SaleNumber=@p0 FOR SHARE", number);
                string error = RefundEligibilityError(sales, actor);
                if (error != null) return (null, error);

                int sale = (int)sales.Rows[0]["SaleID"];
                error = FullRefundError(ExistingRefunds(connection, transaction, sale, lockRows: false));
                if (error != null) return (null, error);
                return (ReadReceipt(connection, transaction, sale), null);
            });
        }

        internal static string RequestRefund(string number, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason)) return "Enter a reason for the refund.";
            return Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin, Cashier);
                var sales = Read(connection, transaction, RefundSaleLookup + " WHERE SaleNumber=@p0 FOR UPDATE", number);
                string error = RefundEligibilityError(sales, actor);
                if (error != null) return error;

                int sale = (int)sales.Rows[0]["SaleID"];
                var previous = ExistingRefunds(connection, transaction, sale);
                error = FullRefundError(previous);
                if (error != null) return error;
                if (previous.Rows.Count > 0)
                    return "This sale already has a refund request. A manager can continue it.";
                int refund = Insert(connection, transaction, @"INSERT INTO refunds
                    (RequestKey,SaleID,RequestedByUserID,Reason) VALUES (@p0,@p1,@p2,@p3)",
                    Guid.NewGuid().ToString(), sale, actor, reason);
                SaveRefundLines(connection, transaction, refund, sale, restock: false);
                Audit(connection, transaction, actor, "Refund requested", number);
                return null;
            });
        }

        internal static string RefundSale(int sale, string reason, ManagerIdentity manager, string pin, bool restock)
        {
            if (string.IsNullOrWhiteSpace(reason)) return "Enter a reason for the refund.";
            return Transaction((connection, transaction) =>
            {
                int actor = Actor(connection, transaction, Admin, Cashier);
                string error = ManagerApprovalError(connection, transaction, manager, pin, out int approver);
                if (error != null) return error;
                var sales = Read(connection, transaction, RefundSaleLookup + " WHERE SaleID=@p0 FOR UPDATE", sale);
                error = RefundEligibilityError(sales, actor);
                if (error != null) return error;

                var existing = ExistingRefunds(connection, transaction, sale);
                error = FullRefundError(existing);
                if (error != null) return error;

                int refund;
                if (existing.Rows.Count == 0)
                {
                    refund = Insert(connection, transaction, @"INSERT INTO refunds (RequestKey,SaleID,RequestedByUserID,Reason)
                        VALUES (@p0,@p1,@p2,@p3)", Guid.NewGuid().ToString(), sale, actor, reason);
                    SaveRefundLines(connection, transaction, refund, sale, restock);
                }
                else
                    refund = (int)existing.Rows[0]["RefundID"];

                var lines = Read(connection, transaction, @"SELECT si.ProductID,ri.RefundItemID,ri.Quantity,
                    si.Quantity AS SoldQuantity,si.SaleID,ri.RefundSubtotal,si.UnitPrice,ri.RefundTax,si.TaxAmount
                    FROM refund_items ri JOIN sale_items si USING (SaleItemID)
                    WHERE ri.RefundID=@p0 ORDER BY si.ProductID,si.SaleItemID", refund);
                int expectedLines = Convert.ToInt32(Read(connection, transaction,
                    "SELECT COUNT(*) FROM sale_items WHERE SaleID=@p0", sale).Rows[0][0]);
                if (expectedLines == 0 || lines.Rows.Count != expectedLines || lines.Rows.Cast<DataRow>().Any(line =>
                    (int)line["SaleID"] != sale || (int)line["Quantity"] != (int)line["SoldQuantity"] ||
                    (decimal)line["RefundSubtotal"] != (int)line["Quantity"] * (decimal)line["UnitPrice"] ||
                    (decimal)line["RefundTax"] != (decimal)line["TaxAmount"]))
                    throw new InvalidOperationException("This request is not a full refund for the selected sale.");

                string number = (string)sales.Rows[0]["SaleNumber"];
                foreach (DataRow line in lines.Rows)
                {
                    int product = (int)line["ProductID"];
                    int refundItem = (int)line["RefundItemID"];
                    int quantity = restock ? (int)line["Quantity"] : 0;
                    Execute(connection, transaction, "UPDATE refund_items SET RestockQuantity=@p0 WHERE RefundItemID=@p1",
                        quantity, refundItem);
                    if (quantity > 0)
                        Move(connection, transaction, product, actor, "RefundRestock", (int)LockProduct(connection, transaction, product)["StockQuantity"],
                            quantity, null, null, refundItem, number, reason);
                }
                Execute(connection, transaction, @"UPDATE refunds SET DecidedByUserID=@p0,CompletedByUserID=@p1,
                    Status='Completed',DecidedAt=UTC_TIMESTAMP(6),CompletedAt=UTC_TIMESTAMP(6) WHERE RefundID=@p2",
                    approver, actor, refund);
                Audit(connection, transaction, approver, "Refund processed", number);
                return null;
            });
        }

        private static string RefundEligibilityError(DataTable sales, int actor)
        {
            if (sales.Rows.Count != 1 || (CurrentUser.Role == Cashier && (int)sales.Rows[0]["CashierUserID"] != actor))
                return CurrentUser.Role == Cashier
                    ? "No matching receipt was found in your sales. Check the receipt number or ask a manager."
                    : "No matching receipt was found. Check the receipt number.";

            DataRow sale = sales.Rows[0];
            string status = (string)sale["Status"];
            if (status == "Voided") return "This sale was voided. No refund is due.";
            if (status != "Paid") return "The sale must be paid before it can be refunded.";
            if (!Convert.ToBoolean(sale["HasItems"])) return "This sale has no refundable items.";
            return null;
        }

        private static string FullRefundError(DataTable refunds)
        {
            if (refunds.Rows.Cast<DataRow>().Any(row => (string)row["Status"] == "Completed"))
                return "A refund has already been processed for this sale.";
            if (refunds.Rows.Count > 1)
                return "This sale has multiple refund requests. Review them in transaction history.";
            return null;
        }

        private static DataTable ExistingRefunds(MySqlConnection connection, MySqlTransaction transaction, int sale, bool lockRows = true) =>
            Read(connection, transaction, @"SELECT RefundID,Status FROM refunds WHERE SaleID=@p0
                AND Status IN ('Pending','Approved','Completed')" + (lockRows ? " FOR UPDATE" : ""), sale);

        private static void SaveRefundLines(MySqlConnection connection, MySqlTransaction transaction, int refund, int sale, bool restock)
        {
            if (Execute(connection, transaction, @"INSERT INTO refund_items
                (RefundID,SaleItemID,Quantity,RefundSubtotal,RefundTax,RestockQuantity)
                SELECT @p0,SaleItemID,Quantity,Quantity*UnitPrice,TaxAmount,IF(@p2,Quantity,0)
                FROM sale_items WHERE SaleID=@p1", refund, sale, restock) == 0)
                throw new InvalidOperationException("The sale has no refundable items.");
        }
    }
}
