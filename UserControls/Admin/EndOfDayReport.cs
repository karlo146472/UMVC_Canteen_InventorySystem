using System;
using System.Data;
using System.Linq;
using UMVC_Canteen_InventorySystem.Utilities;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class EndOfDayReport : UserControl
    {
        public EndOfDayReport()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            registerFilter.SelectedIndex = 0;
            ResizeSurface(this, EventArgs.Empty);
            if (!(System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)) return;
            businessDate.Value = DateTime.Today;
            businessDate.ValueChanged += (sender, args) => RefreshTotals();
            exportCsv.Click += (sender, args) => ReceiptPrinter.ExportGrid(this, "register-closeout", registers);
            RefreshTotals();
        }

        internal EndOfDayReport(DateTime date) : this()
        {
            businessDate.Value = date;
        }

        private void RefreshTotals()
        {
            DateTime date = businessDate.Value.Date;
            var totals = CanteenStore.Totals(date, date.AddDays(1));
            decimal gross = Convert.ToDecimal(totals["Gross"]);
            decimal refunds = Convert.ToDecimal(totals["RefundAmount"]);
            decimal net = gross - refunds;
            netSalesValue.Text = netBreakdownValue.Text = net.ToString("C2", Peso.Culture);
            grossSalesValue.Text = gross.ToString("C2", Peso.Culture);
            refundsValue.Text = refunds.ToString("C2", Peso.Culture);
            discountsValue.Text = "—";
            completedSalesValue.Text = Convert.ToString(totals["Completed"]);
            refundCountValue.Text = Convert.ToString(totals["RefundCount"]);
            voidCountValue.Text = Convert.ToString(totals["Voids"]);
            var tender = CanteenStore.PaymentTotals(date).Rows.Cast<DataRow>().ToList();
            decimal cash = tender.Where(row => (string)row["Method"] == "Cash").Sum(row => Convert.ToDecimal(row["Total"]));
            decimal other = tender.Where(row => (string)row["Method"] != "Cash").Sum(row => Convert.ToDecimal(row["Total"]));
            decimal collected = cash + other;
            cashAmount.Text = cash.ToString("C2", Peso.Culture);
            cardLabel.Text = "Non-cash";
            cardAmount.Text = other.ToString("C2", Peso.Culture);
            cashShare.Text = (collected == 0 ? 0m : cash / collected).ToString("P0");
            cardShare.Text = (collected == 0 ? 0m : other / collected).ToString("P0");
            totalPaymentsValue.Text = collected.ToString("C2", Peso.Culture);
            registers.Rows.Clear();
            registers.Rows.Add("Canteen", net.ToString("C2", Peso.Culture), "—", cash.ToString("C2", Peso.Culture), "—", "—");
        }

        internal event EventHandler BackRequested;

        private void ResizeSurface(object sender, EventArgs e)
        {
            int availableWidth = viewport.Width;
            if (surface.Height > viewport.Height)
                availableWidth -= SystemInformation.VerticalScrollBarWidth;

            surface.Width = Math.Max(1010, availableWidth);
            if (viewport.IsHandleCreated)
                viewport.BeginInvoke((MethodInvoker)viewport.PerformLayout);
        }

        private void GoBack(object sender, EventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(back, 8);
            roundedCorners.SetCornerRadius(exportCsv, 8);
            roundedCorners.SetCornerRadius(dateBox, 8);
            roundedCorners.SetCornerRadius(registerBox, 8);
            roundedCorners.SetCornerRadius(netSalesCard, 14);
            roundedCorners.SetCornerRadius(completedSalesCard, 14);
            roundedCorners.SetCornerRadius(refundCountCard, 14);
            roundedCorners.SetCornerRadius(voidCountCard, 14);
            roundedCorners.SetCornerRadius(salesBreakdown, 14);
            roundedCorners.SetCornerRadius(payments, 14);
            roundedCorners.SetCornerRadius(netBreakdownBand, 6);
            roundedCorners.SetCornerRadius(paymentsTrack, 5);
            roundedCorners.SetCornerRadius(cardSwatch, 5);
            roundedCorners.SetCornerRadius(cashSwatch, 5);
            roundedCorners.SetCornerRadius(totalPaymentsBand, 6);
            roundedCorners.SetCornerRadius(closeout, 14);
            roundedCorners.SetCornerRadius(registers, 10);
        }
    }
}
