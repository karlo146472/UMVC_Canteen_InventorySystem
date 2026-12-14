using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucTransactionHistory : UserControl
    {
        private EndOfDayReport report;
        private DataRow selected;
        private DataTable history;

        public ucTransactionHistory()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            InventoryInputHint.Set(search, "Search by sale number or receipt");
            registerFilter.SelectedIndex = 0;
            statusFilter.Items.Add("Partially refunded");
            statusFilter.SelectedIndex = 0;
            ResizeSurface(this, EventArgs.Empty);
            if (!(System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)) return;
            businessDate.Value = DateTime.Today;
            search.TextChanged += (sender, args) => Render();
            statusFilter.SelectedIndexChanged += (sender, args) => Render();
            registerFilter.SelectedIndexChanged += (sender, args) => Render();
            businessDate.ValueChanged += (sender, args) => Reload();
            sales.SelectionChanged += (sender, args) => ShowSale();
            nextPage.Visible = false;
            viewReceipt.Click += (sender, args) => OpenReceipt();
            requestRefund.Click += (sender, args) => Refund();
            Reload();
        }

        private void Reload()
        {
            history = CanteenStore.Sales();
            var current = registerFilter.SelectedItem;
            registerFilter.Items.Clear();
            registerFilter.Items.Add("All operators");
            foreach (string operatorName in history.Rows.Cast<DataRow>().Select(row => (string)row["FullName"]).Distinct())
                registerFilter.Items.Add(operatorName);
            registerFilter.SelectedItem = current != null && registerFilter.Items.Contains(current) ? current : "All operators";
            var totals = CanteenStore.Totals(businessDate.Value.Date, businessDate.Value.Date.AddDays(1));
            netSalesValue.Text = (Convert.ToDecimal(totals["Gross"]) - Convert.ToDecimal(totals["RefundAmount"])).ToString("C2", Peso.Culture);
            completedSalesValue.Text = Convert.ToString(totals["Completed"]);
            refundCountValue.Text = Convert.ToString(totals["RefundCount"]);
            voidCountValue.Text = Convert.ToString(totals["Voids"]);
            Render();
            ReloadAuditLog();
        }

        private void ReloadAuditLog()
        {
            var approvals = CanteenStore.SaleApprovals(businessDate.Value);
            audit.Rows.Clear();
            foreach (DataRow approval in approvals.Rows)
            {
                int index = audit.Rows.Add(approval["SaleNumber"], approval["RequestType"],
                    CanteenStore.LocalDate(approval["RequestedAt"]).ToString("g"), approval["Reason"],
                    approval["Approver"], Convert.ToDecimal(approval["Amount"]).ToString("C2", Peso.Culture));
                audit.Rows[index].Cells[auditSale.Index].ToolTipText = (string)approval["SaleNumber"];
            }
        }

        private void Render()
        {
            if (history == null) return;
            sales.Rows.Clear();
            foreach (DataRow row in history.Rows)
            {
                DateTime date = CanteenStore.LocalDate(row["SaleDate"]);
                string status = (string)row["Status"] == "Completed" ? "Paid" : (string)row["Status"];
                if (status == "PartiallyRefunded") status = "Partially refunded";
                if (date.Date != businessDate.Value.Date ||
                    ((string)row["ReceiptNumber"]).IndexOf(search.Text.Trim(), StringComparison.OrdinalIgnoreCase) < 0 ||
                    (registerFilter.SelectedIndex > 0 && registerFilter.Text != (string)row["FullName"]) ||
                    (statusFilter.SelectedIndex > 0 && statusFilter.Text != status)) continue;
                int index = sales.Rows.Add(row["ReceiptNumber"], date.ToString("t"), row["FullName"], row["Tender"],
                    status, ((decimal)row["TotalAmount"]).ToString("C2", Peso.Culture));
                sales.Rows[index].Tag = row;
                sales.Rows[index].Cells[salesSale.Index].ToolTipText = (string)row["ReceiptNumber"];
            }
            records.Text = sales.Rows.Count + " transactions";
            ShowSale();
        }

        private void ShowSale()
        {
            selected = sales.CurrentRow?.Tag as DataRow;
            saleItems.Rows.Clear();
            viewReceipt.Enabled = selected != null && (string)selected["Status"] != "Voided";
            requestRefund.Enabled = selected != null && (string)selected["Status"] == "Completed";
            if (selected == null)
            {
                detailsHint.Text = "Select a transaction.";
                subtotalValue.Text = cashTotalValue.Text = "—";
                return;
            }
            var receipt = CanteenStore.Receipt((int)selected["SaleID"]);
            detailsHint.Text = receipt.ReceiptNumber + " · " + receipt.CashierName;
            foreach (var item in receipt.Items)
                saleItems.Rows.Add(ProductUnits.FormatQuantity(item.Quantity, item.Product.UnitOfMeasurement) + " × " + item.Product.ProductName, item.LineTotal.ToString("C2", Peso.Culture));
            subtotalValue.Text = receipt.Subtotal.ToString("C2", Peso.Culture);
            cashTotalValue.Text = receipt.Total.ToString("C2", Peso.Culture);
        }

        private void OpenReceipt()
        {
            if (selected == null) return;
            var receipt = CanteenStore.Receipt((int)selected["SaleID"]);
            using (var window = new ReceiptPreviewDialog(receipt))
                window.ShowDialog(this);
        }

        private void Refund()
        {
            if (selected == null || (string)selected["Status"] != "Completed") return;
            int saleId = (int)selected["SaleID"];
            string number = (string)selected["ReceiptNumber"];
            string amount = ((decimal)selected["TotalAmount"]).ToString("C2", Peso.Culture);
            using (var details = new RefundDetailsDialog(number, amount))
            {
                if (details.ShowDialog(this) != DialogResult.OK) return;
                using (var manager = new ManagerPinDialog("Approve refund", "Full refund of " + amount + " for " + number + ".",
                    "Approve refund", (username, pin) => CanteenStore.RefundSale(saleId, details.SelectedReason,
                        username, pin, details.Restock)))
                {
                    if (manager.ShowDialog(this) == DialogResult.OK) Reload();
                }
            }
        }

        private void ResizeSurface(object sender, EventArgs e)
        {
            int availableWidth = viewport.Width;
            if (surface.Height > viewport.Height)
                availableWidth -= SystemInformation.VerticalScrollBarWidth;

            surface.Width = Math.Max(1010, availableWidth);
            if (viewport.IsHandleCreated)
                viewport.BeginInvoke((MethodInvoker)viewport.PerformLayout);
        }

        private void OpenReport(object sender, EventArgs e)
        {
            report = new EndOfDayReport(businessDate.Value) { Dock = DockStyle.Fill };
            report.BackRequested += CloseReport;
            viewport.Hide();
            Controls.Add(report);
            report.Focus();
        }

        private void CloseReport(object sender, EventArgs e)
        {
            report.Dispose();
            report = null;
            viewport.Show();
            showReport.Focus();
        }
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(showReport, 8);
            roundedCorners.SetCornerRadius(netSalesCard, 14);
            roundedCorners.SetCornerRadius(completedSalesCard, 14);
            roundedCorners.SetCornerRadius(refundCountCard, 14);
            roundedCorners.SetCornerRadius(voidCountCard, 14);
            roundedCorners.SetCornerRadius(searchBox, 8);
            roundedCorners.SetCornerRadius(dateBox, 8);
            roundedCorners.SetCornerRadius(registerBox, 8);
            roundedCorners.SetCornerRadius(statusBox, 8);
            roundedCorners.SetCornerRadius(sales, 10);
            roundedCorners.SetCornerRadius(nextPage, 8);
            roundedCorners.SetCornerRadius(details, 14);
            roundedCorners.SetCornerRadius(saleItems, 10);
            roundedCorners.SetCornerRadius(viewReceipt, 8);
            roundedCorners.SetCornerRadius(requestRefund, 8);
            roundedCorners.SetCornerRadius(audit, 10);
        }
    }
}
