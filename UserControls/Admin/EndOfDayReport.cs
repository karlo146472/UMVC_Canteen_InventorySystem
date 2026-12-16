using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using UMVC_Canteen_InventorySystem.Utilities;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class EndOfDayReport : UserControl
    {
        public EndOfDayReport() : this(DateTime.Today)
        {
            if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
                RefreshTotals();
        }

        private EndOfDayReport(DateTime date)
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            registerFilter.SelectedIndex = 0;
            Load += (sender, args) =>
                viewport.AutoScrollMinSize = new Size(LogicalToDeviceUnits(1010), LogicalToDeviceUnits(886));
            if (!(System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)) return;
            businessDate.Value = date;
            businessDate.ValueChanged += (sender, args) => RefreshTotals();
            exportCsv.Click += ExportCsv;
        }

        internal EndOfDayReport(DateTime date, DataRow totals, DataTable payments, decimal? openingFloat, decimal cashRefunds) : this(date)
        {
            RenderTotals(totals, payments, openingFloat, cashRefunds);
        }

        private void RefreshTotals()
        {
            DateTime date = businessDate.Value.Date;
            RenderTotals(CanteenStore.Totals(date, date.AddDays(1)), CanteenStore.PaymentTotals(date),
                CanteenStore.OpeningFloat(date), CanteenStore.CashRefunds(date));
        }

        private void RenderTotals(DataRow totals, DataTable payments, decimal? openingFloat, decimal cashRefunds)
        {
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
            var tender = payments.Rows.Cast<DataRow>().ToList();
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
            decimal expectedCash = (openingFloat ?? 0m) + cash - cashRefunds;
            registers.Rows.Add("Canteen", net.ToString("C2", Peso.Culture),
                openingFloat?.ToString("C2", Peso.Culture) ?? "—", expectedCash.ToString("C2", Peso.Culture), "—", "—");
            exportCsv.Enabled = true;
        }

        private void ExportCsv(object sender, EventArgs e)
        {
            try
            {
                ReceiptPrinter.ExportGrid(this, "register-closeout", registers);
            }
            catch (IOException exception)
            {
                MessageBox.Show(this, exception.Message, "Could not save CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException exception)
            {
                MessageBox.Show(this, exception.Message, "Could not save CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        internal event EventHandler BackRequested;

        private void GoBack(object sender, EventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(back, 8);
            roundedCorners.SetCornerRadius(exportCsv, 8);
            roundedCorners.SetCardBorder(dateBox, 8);
            roundedCorners.SetCardBorder(registerBox, 8);
            roundedCorners.SetCardBorder(netSalesCard, 14);
            roundedCorners.SetCardBorder(completedSalesCard, 14);
            roundedCorners.SetCardBorder(refundCountCard, 14);
            roundedCorners.SetCardBorder(voidCountCard, 14);
            roundedCorners.SetCardBorder(salesBreakdown, 14);
            roundedCorners.SetCardBorder(payments, 14);
            roundedCorners.SetCornerRadius(netBreakdownBand, 6);
            roundedCorners.SetCornerRadius(paymentsTrack, 5);
            roundedCorners.SetCornerRadius(cardSwatch, 5);
            roundedCorners.SetCornerRadius(cashSwatch, 5);
            roundedCorners.SetCornerRadius(totalPaymentsBand, 6);
            roundedCorners.SetCardBorder(closeout, 14);
            roundedCorners.SetCornerRadius(registers, 10);
            roundedCorners.SetCardBorder(registersCard, 12);
        }
    }
}
