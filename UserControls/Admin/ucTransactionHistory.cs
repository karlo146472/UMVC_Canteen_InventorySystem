using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucTransactionHistory : UserControl, IPageLoading
    {
        private EndOfDayReport report;
        private DataRow selected;
        private DataTable history;
        private bool renderingSales;
        private int selectionVersion;

        public ucTransactionHistory()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            InventoryInputHint.Set(search, "Search by sale number or receipt");
            registerFilter.SelectedIndex = 0;
            statusFilter.Items.Add("Partially refunded");
            statusFilter.SelectedIndex = 0;
            Load += (sender, args) =>
            {
                viewport.AutoScrollMinSize = new Size(LogicalToDeviceUnits(1010), LogicalToDeviceUnits(875));
                LayoutTables(this, EventArgs.Empty);
            };
            surface.SizeChanged += LayoutTables;
            if (!(System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)) return;
            businessDate.Value = DateTime.Today;
            search.TextChanged += (sender, args) => Render();
            statusFilter.SelectedIndexChanged += (sender, args) => Render();
            registerFilter.SelectedIndexChanged += (sender, args) => Render();
            businessDate.ValueChanged += (sender, args) => Reload();
            sales.SelectionChanged += async (sender, args) => await ShowSale();
            nextPage.Visible = false;
            viewReceipt.Click += (sender, args) => OpenReceipt();
            requestRefund.Click += (sender, args) => Refund();
        }

        async Task IPageLoading.LoadPageAsync()
        {
            DateTime date = businessDate.Value.Date;
            var data = await Task.Run(() => ReadHistory(date));
            if (IsDisposed) return;
            RenderHistory(data, loadSelection: false);
            await ShowSale();
        }

        private static (DataTable Sales, DataRow Totals, DataTable Approvals) ReadHistory(DateTime date) =>
            (CanteenStore.Sales(), CanteenStore.Totals(date, date.AddDays(1)), CanteenStore.SaleApprovals(date));

        private void Reload() => RenderHistory(ReadHistory(businessDate.Value.Date));

        private void RenderHistory((DataTable Sales, DataRow Totals, DataTable Approvals) data, bool loadSelection = true)
        {
            history = data.Sales;
            renderingSales = true;
            var current = registerFilter.SelectedItem;
            registerFilter.Items.Clear();
            registerFilter.Items.Add("All operators");
            foreach (string operatorName in history.Rows.Cast<DataRow>().Select(row => (string)row["FullName"]).Distinct())
                registerFilter.Items.Add(operatorName);
            registerFilter.SelectedItem = current != null && registerFilter.Items.Contains(current) ? current : "All operators";
            renderingSales = false;
            var totals = data.Totals;
            netSalesValue.Text = (Convert.ToDecimal(totals["Gross"]) - Convert.ToDecimal(totals["RefundAmount"])).ToString("C2", Peso.Culture);
            completedSalesValue.Text = Convert.ToString(totals["Completed"]);
            refundCountValue.Text = Convert.ToString(totals["RefundCount"]);
            voidCountValue.Text = Convert.ToString(totals["Voids"]);
            Render(loadSelection);
            audit.Rows.Clear();
            foreach (DataRow approval in data.Approvals.Rows)
            {
                int index = audit.Rows.Add(approval["SaleNumber"], approval["RequestType"],
                    CanteenStore.LocalDate(approval["RequestedAt"]).ToString("g"), approval["Reason"],
                    approval["Approver"], Convert.ToDecimal(approval["Amount"]).ToString("C2", Peso.Culture));
                audit.Rows[index].Cells[auditSale.Index].ToolTipText = (string)approval["SaleNumber"];
            }
        }

        private void Render(bool loadSelection = true)
        {
            if (history == null || renderingSales) return;
            renderingSales = true;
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
            int count = sales.Rows.Count;
            records.Text = count == 1 ? "1 transaction" : $"{count:N0} transactions";
            renderingSales = false;
            if (loadSelection) _ = ShowSale();
        }

        private async Task ShowSale()
        {
            if (renderingSales) return;
            int version = ++selectionVersion;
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
            int saleId = (int)selected["SaleID"];
            detailsHint.Text = "Loading transaction…";
            subtotalValue.Text = cashTotalValue.Text = "—";
            try
            {
                var receipt = await Task.Run(() => CanteenStore.Receipt(saleId));
                if (IsDisposed || version != selectionVersion) return;
                detailsHint.Text = receipt.ReceiptNumber + " · " + receipt.CashierName;
                foreach (var item in receipt.Items)
                    saleItems.Rows.Add(ProductUnits.FormatQuantity(item.Quantity, item.Product.UnitOfMeasurement) + " × " + item.Product.ProductName, item.LineTotal.ToString("C2", Peso.Culture));
                subtotalValue.Text = receipt.Subtotal.ToString("C2", Peso.Culture);
                cashTotalValue.Text = receipt.Total.ToString("C2", Peso.Culture);
            }
            catch (Exception)
            {
                if (!IsDisposed && version == selectionVersion)
                    detailsHint.Text = "Transaction details could not be loaded.";
            }
        }

        private async void OpenReceipt()
        {
            if (selected == null) return;
            int saleId = (int)selected["SaleID"];
            try
            {
                var receipt = await ButtonLoading.RunAsync(viewReceipt, "Loading…", () => CanteenStore.Receipt(saleId));
                using (var window = new ReceiptPreviewDialog(receipt))
                    window.ShowDialog(this);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Receipt unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
                string refundReason = details.SelectedReason;
                bool restock = details.Restock;
                using (var manager = new ManagerPinDialog("Approve refund", "Full refund of " + amount + " for " + number + ".",
                    "Approve refund", (username, pin) => CanteenStore.RefundSale(saleId, refundReason,
                        username, pin, restock)))
                {
                    if (manager.ShowDialog(this) == DialogResult.OK) Reload();
                }
            }
        }

        private void LayoutTables(object sender, EventArgs e)
        {
            int extraHeight = Math.Max(0, surface.ClientSize.Height - LogicalToDeviceUnits(875));
            int saleHeightGrowth = extraHeight * 2 / 3;
            surface.SuspendLayout();
            details.Height = LogicalToDeviceUnits(338) + saleHeightGrowth;
            salesCard.Height = details.Bottom - salesCard.Top;
            searchBox.Width = Math.Max(0, Math.Min(LogicalToDeviceUnits(350),
                records.Left - searchBox.Left - LogicalToDeviceUnits(12)));
            logHeading.Top = logSubtitle.Top = details.Bottom + LogicalToDeviceUnits(9);
            auditCard.Top = logHeading.Bottom + LogicalToDeviceUnits(10);
            auditCard.Height = LogicalToDeviceUnits(112) + extraHeight - saleHeightGrowth;
            surface.ResumeLayout();
        }

        private async void OpenReport(object sender, EventArgs e)
        {
            DateTime date = businessDate.Value.Date;
            try
            {
                var data = await ButtonLoading.RunAsync(showReport, "Loading report…", () =>
                    (Totals: CanteenStore.Totals(date, date.AddDays(1)), Payments: CanteenStore.PaymentTotals(date),
                    OpeningFloat: CanteenStore.OpeningFloat(date), CashRefunds: CanteenStore.CashRefunds(date)));
                report = new EndOfDayReport(date, data.Totals, data.Payments, data.OpeningFloat, data.CashRefunds) { Dock = DockStyle.Fill };
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Report unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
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
            roundedCorners.SetCardBorder(netSalesCard, 14);
            roundedCorners.SetCardBorder(completedSalesCard, 14);
            roundedCorners.SetCardBorder(refundCountCard, 14);
            roundedCorners.SetCardBorder(voidCountCard, 14);
            roundedCorners.SetCardBorder(searchBox, 8);
            roundedCorners.SetCardBorder(dateBox, 8);
            roundedCorners.SetCardBorder(registerBox, 8);
            roundedCorners.SetCardBorder(statusBox, 8);
            roundedCorners.SetCornerRadius(sales, 10);
            roundedCorners.SetCornerRadius(nextPage, 8);
            roundedCorners.SetCardBorder(details, 14);
            roundedCorners.SetCornerRadius(saleItems, 10);
            roundedCorners.SetCornerRadius(viewReceipt, 8);
            roundedCorners.SetCornerRadius(requestRefund, 8);
            roundedCorners.SetCornerRadius(audit, 10);
            roundedCorners.SetCardBorder(salesCard, 12);
            roundedCorners.SetCardBorder(saleItemsCard, 12);
            roundedCorners.SetCardBorder(auditCard, 12);
        }
    }
}
