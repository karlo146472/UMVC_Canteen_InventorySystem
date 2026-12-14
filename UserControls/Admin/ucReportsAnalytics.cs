using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Linq;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucReportsAnalytics : UserControl
    {
        private static readonly Font HeadingFont = new Font("Segoe UI", 27F, FontStyle.Bold);
        private static readonly Font CompactHeadingFont = new Font("Segoe UI", 18F, FontStyle.Bold);
        private Button selectedPeriod;

        public ucReportsAnalytics()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            businessDate.Value = DateTime.Today;
            businessDate.ValueChanged += (sender, args) => RefreshReport();
            exportExcel.Enabled = exportPdf.Enabled = printReport.Enabled = true;
            exportExcel.Click += (sender, args) => ReceiptPrinter.ExportGrid(this, "product-sales", productSales);
            exportPdf.Click += (sender, args) => PrintSummary();
            printReport.Click += (sender, args) => PrintSummary();
            SelectPeriod(daily, EventArgs.Empty);
            ResizeSurface(this, EventArgs.Empty);
        }

        private void ResizeSurface(object sender, EventArgs e)
        {
            int availableWidth = viewport.Width;
            if (surface.Height > viewport.Height)
                availableWidth -= SystemInformation.VerticalScrollBarWidth;

            surface.Width = Math.Max(1010, availableWidth);
            int buttonGap = LogicalToDeviceUnits(10);
            printReport.Left = availableWidth - heading.Left - printReport.Width;
            exportExcel.Left = printReport.Left - buttonGap - exportExcel.Width;
            exportPdf.Left = exportExcel.Left - buttonGap - exportPdf.Width;
            heading.Width = Math.Max(0, exportPdf.Left - heading.Left - buttonGap);
            heading.Font = TextRenderer.MeasureText(heading.Text, HeadingFont).Width <= heading.Width
                ? HeadingFont
                : CompactHeadingFont;
            if (viewport.IsHandleCreated)
                viewport.BeginInvoke((MethodInvoker)viewport.PerformLayout);
        }

        private void SelectPeriod(object sender, EventArgs e)
        {
            var period = (Button)sender;
            if (selectedPeriod == period)
                return;

            if (selectedPeriod != null)
            {
                selectedPeriod.BackColor = Color.White;
                selectedPeriod.ForeColor = UiTheme.PrimaryDark;
                selectedPeriod.FlatAppearance.BorderColor = UiTheme.InputBorder;
                selectedPeriod.AccessibleDescription = null;
            }

            period.BackColor = UiTheme.PrimaryDark;
            period.ForeColor = Color.White;
            period.FlatAppearance.BorderColor = UiTheme.PrimaryDark;
            period.AccessibleDescription = "Selected period";
            selectedPeriod = period;
            RefreshReport();
        }
        private void RefreshReport()
        {
            DateTime start = businessDate.Value.Date;
            DateTime end = start.AddDays(1);
            if (selectedPeriod == weekly)
            {
                start = start.AddDays(-((int)start.DayOfWeek + 6) % 7);
                end = start.AddDays(7);
            }
            else if (selectedPeriod == monthly)
            {
                start = start.AddDays(1 - start.Day);
                end = start.AddMonths(1);
            }
            else if (selectedPeriod == yearly)
            {
                start = new DateTime(start.Year, 1, 1);
                end = start.AddYears(1);
            }

            var totals = CanteenStore.Totals(start, end);
            decimal gross = Convert.ToDecimal(totals["Gross"]);
            decimal refunds = Convert.ToDecimal(totals["RefundAmount"]);
            decimal net = gross - refunds;
            grossSalesValue.Text = revenueGrossValue.Text = gross.ToString("C2", Peso.Culture);
            refundsValue.Text = revenueRefundsValue.Text = refunds.ToString("C2", Peso.Culture);
            netSalesValue.Text = revenueNetValue.Text = profitRevenueValue.Text = net.ToString("C2", Peso.Culture);

            var lines = CanteenStore.ProductSales(start, end).Rows.Cast<DataRow>().ToList();
            productSales.Rows.Clear();
            foreach (var line in lines)
                productSales.Rows.Add(line["ProductName"], line["Units"], Convert.ToDecimal(line["Amount"]).ToString("C2", Peso.Culture));
            productTotalUnits.Text = lines.Sum(line => Convert.ToInt64(line["Units"])).ToString("N0");
            productTotalSales.Text = lines.Sum(line => Convert.ToDecimal(line["Amount"])).ToString("C2", Peso.Culture);
            profitCostsValue.Text = costGoodsValue.Text = costTotalValue.Text = costOperatingValue.Text = profitNetValue.Text = "—";
            profitHeading.Text = "Historical unit costs unavailable";

            var rankLabels = new[] { firstRankLabel, secondRankLabel, thirdRankLabel };
            var rankValues = new[] { firstRankValue, secondRankValue, thirdRankValue };
            for (int index = 0; index < rankLabels.Length; index++)
            {
                var line = index < lines.Count ? lines[index] : null;
                rankLabels[index].Text = line == null ? "—" : Convert.ToString(line["ProductName"]);
                rankValues[index].Text = line == null ? "—" : Convert.ToDecimal(line["Amount"]).ToString("C2", Peso.Culture);
            }

            var items = CanteenStore.Catalog.GetProducts();
            unitsValue.Text = items.Sum(product => (long)product.StockQuantity).ToString("N0");
            stockLevels.Rows.Clear();
            foreach (var product in items)
                stockLevels.Rows.Add(product.ProductName, product.Barcode, ProductUnits.FormatQuantity(product.StockQuantity, product.UnitOfMeasurement), product.CriticalStockLevel);
        }

        private void OpenPurchasingReport(object sender, EventArgs e) =>
            ucSupplier.ShowPurchasingReport(FindForm());

        private void PrintSummary()
        {
            var lines = new[] { "UMVC Canteen sales report", businessDate.Value.ToString("d"), "Gross: " + grossSalesValue.Text,
                "Refunds: " + refundsValue.Text, "Net: " + netSalesValue.Text, "" };
            ReceiptPrinter.Print(this, "Sales report", lines.Concat(productSales.Rows.Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow)
                .Select(row => string.Join("   ", row.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value)))).ToArray());
        }

        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(inventory, 12);
            roundedCorners.SetCornerRadius(daily, 8);
            roundedCorners.SetCornerRadius(weekly, 8);
            roundedCorners.SetCornerRadius(monthly, 8);
            roundedCorners.SetCornerRadius(yearly, 8);
            roundedCorners.SetCornerRadius(dateBox, 8);
            roundedCorners.SetCornerRadius(netCard, 12);
            roundedCorners.SetCornerRadius(grossCard, 12);
            roundedCorners.SetCornerRadius(refundCard, 12);
            roundedCorners.SetCornerRadius(productSales, 10);
            roundedCorners.SetCornerRadius(productTotal, 10);
            roundedCorners.SetCornerRadius(topProducts, 12);
            roundedCorners.SetCornerRadius(firstRank, 12);
            roundedCorners.SetCornerRadius(firstTrack, 4);
            roundedCorners.SetCornerRadius(secondRank, 12);
            roundedCorners.SetCornerRadius(secondTrack, 4);
            roundedCorners.SetCornerRadius(thirdRank, 12);
            roundedCorners.SetCornerRadius(thirdTrack, 4);
            roundedCorners.SetCornerRadius(unitsCard, 12);
            roundedCorners.SetCornerRadius(stockLevels, 10);
            roundedCorners.SetCornerRadius(profit, 12);
            roundedCorners.SetCornerRadius(revenue, 12);
            roundedCorners.SetCornerRadius(cost, 12);
            roundedCorners.SetCornerRadius(exportPdf, 8);
            roundedCorners.SetCornerRadius(exportExcel, 8);
            roundedCorners.SetCornerRadius(printReport, 8);
        }
    }
}
