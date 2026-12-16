using System;
using System.Data;

namespace UMVC_Canteen_InventorySystem.Repositories
{
    internal static partial class CanteenStore
    {
        internal static DataRow Totals(DateTime start, DateTime end)
        {
            return Read(@"SELECT
                COALESCE((SELECT SUM(p.Amount) FROM payments p JOIN sales s USING (SaleID)
                    WHERE s.Status='Paid' AND s.PaidAt>=@p0 AND s.PaidAt<@p1),0) AS Gross,
                (SELECT COUNT(*) FROM sales WHERE Status='Paid' AND PaidAt>=@p0 AND PaidAt<@p1) AS Completed,
                (SELECT COUNT(*) FROM voids WHERE Status='Approved' AND DecidedAt>=@p0 AND DecidedAt<@p1) AS Voids,
                (SELECT COUNT(*) FROM refunds WHERE Status='Completed' AND CompletedAt>=@p0 AND CompletedAt<@p1) AS RefundCount,
                COALESCE((SELECT SUM(i.RefundSubtotal+i.RefundTax) FROM refund_items i JOIN refunds r USING (RefundID)
                    WHERE r.Status='Completed' AND r.CompletedAt>=@p0 AND r.CompletedAt<@p1),0) AS RefundAmount",
                start.ToUniversalTime(), end.ToUniversalTime()).Rows[0];
        }

        internal static DataTable ProductSales(DateTime start, DateTime end)
        {
            return Read(@"SELECT p.ProductName,SUM(entry.Units) AS Units,SUM(entry.Amount) AS Amount
                FROM (
                    SELECT i.ProductID,i.Quantity AS Units,i.Quantity*i.UnitPrice+i.TaxAmount AS Amount
                    FROM sale_items i JOIN sales s USING (SaleID)
                    WHERE s.PaidAt>=@p0 AND s.PaidAt<@p1 AND s.Status='Paid'
                    UNION ALL
                    SELECT si.ProductID,-ri.Quantity,-(ri.RefundSubtotal+ri.RefundTax)
                    FROM refund_items ri JOIN refunds r USING (RefundID) JOIN sale_items si USING (SaleItemID)
                    WHERE r.Status='Completed' AND r.CompletedAt>=@p0 AND r.CompletedAt<@p1
                ) entry JOIN products p USING (ProductID)
                GROUP BY p.ProductID,p.ProductName ORDER BY Amount DESC, p.ProductName",
                start.ToUniversalTime(), end.ToUniversalTime());
        }

        internal static DataTable PaymentTotals(DateTime date)
        {
            return Read(@"SELECT p.Method,SUM(p.Amount) AS Total FROM payments p JOIN sales s USING (SaleID)
                WHERE s.PaidAt>=@p0 AND s.PaidAt<@p1 AND s.Status='Paid' GROUP BY p.Method ORDER BY p.Method",
                date.Date.ToUniversalTime(), date.Date.AddDays(1).ToUniversalTime());
        }

        internal static decimal CashRefunds(DateTime date) => Read(@"SELECT
            COALESCE(SUM(i.RefundSubtotal+i.RefundTax),0) AS Total
            FROM refunds r JOIN refund_items i USING (RefundID)
            WHERE r.Status='Completed' AND r.CompletedAt>=@p0 AND r.CompletedAt<@p1
                AND EXISTS (SELECT 1 FROM payments p WHERE p.SaleID=r.SaleID AND p.Method='Cash')",
            date.Date.ToUniversalTime(), date.Date.AddDays(1).ToUniversalTime()).Rows[0].Field<decimal>("Total");

        internal static DataTable Activity() => Read(@"SELECT l.AuditLogID,l.ActorUserID,l.OccurredAt AS LoggedAt,
            u.FullName AS Name,u.Username,r.RoleName,l.Action,l.TargetType,l.TargetID,
            COALESCE(JSON_UNQUOTE(JSON_EXTRACT(l.Details,'$.message')),CAST(l.Details AS CHAR)) AS Details
            FROM audit_logs l JOIN users u ON u.UserID=l.ActorUserID
            LEFT JOIN roles r ON r.RoleID=u.RoleID ORDER BY l.OccurredAt DESC,l.AuditLogID DESC");

        internal static DataTable SaleApprovals(DateTime date) => Read(@"SELECT s.SaleNumber,CONCAT('Refund · ',r.Status) AS RequestType,
            r.RequestedAt,r.Reason,COALESCE(u.FullName,'—') AS Approver,
            COALESCE(SUM(i.RefundSubtotal+i.RefundTax),0) AS Amount
            FROM refunds r JOIN sales s ON s.SaleID=r.SaleID
            LEFT JOIN users u ON r.DecidedByUserID=u.UserID
            LEFT JOIN refund_items i USING (RefundID) WHERE r.RequestedAt>=@p0 AND r.RequestedAt<@p1
            GROUP BY r.RefundID,s.SaleNumber,r.Status,r.RequestedAt,r.Reason,u.FullName
            UNION ALL
            SELECT s.SaleNumber,CONCAT('Void · ',v.Status),v.RequestedAt,v.Reason,COALESCE(u.FullName,'—'),0
            FROM voids v JOIN sales s ON s.SaleID=v.SaleID
            LEFT JOIN users u ON v.DecidedByUserID=u.UserID WHERE v.RequestedAt>=@p0 AND v.RequestedAt<@p1
            ORDER BY RequestedAt DESC", date.Date.ToUniversalTime(), date.Date.AddDays(1).ToUniversalTime());
    }
}
