using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucReportsAnalytics : UserControl, IPageLoading
    {
        private static readonly Font HeadingFont = new Font("Segoe UI", 27F, FontStyle.Bold);
        private static readonly Font CompactHeadingFont = new Font("Segoe UI", 18F, FontStyle.Bold);
        private Button selectedPeriod;
        private DateTime reportStart;
        private DateTime reportEnd;

        public ucReportsAnalytics()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            businessDate.Value = DateTime.Today;
            businessDate.ValueChanged += async (sender, args) => await RefreshReport(selectedPeriod);
            exportCsv.Enabled = true;
            printReport.Enabled = false;
            exportCsv.Click += (sender, args) => ReceiptPrinter.ExportGrid(this, "product-sales", productSales);
            printReport.Click += async (sender, args) => await PrintReport();
            SetSelectedPeriod(daily);
            ResizeSurface(this, EventArgs.Empty);
        }

        Task IPageLoading.LoadPageAsync() => RefreshReport(selectedPeriod, openingPage: true);

        private void ResizeSurface(object sender, EventArgs e)
        {
            int availableWidth = viewport.Width;
            if (surface.Height > viewport.Height)
                availableWidth -= SystemInformation.VerticalScrollBarWidth;

            surface.Width = Math.Max(1010, availableWidth);
            int buttonGap = LogicalToDeviceUnits(10);
            exportCsv.Left = surface.ClientSize.Width - heading.Left - exportCsv.Width;
            printReport.Left = exportCsv.Left - buttonGap - printReport.Width;
            heading.Width = Math.Max(0, printReport.Left - heading.Left - buttonGap);
            heading.Font = TextRenderer.MeasureText(heading.Text, HeadingFont).Width <= heading.Width
                ? HeadingFont
                : CompactHeadingFont;
            if (viewport.IsHandleCreated)
                viewport.BeginInvoke((MethodInvoker)viewport.PerformLayout);
        }

        private async void SelectPeriod(object sender, EventArgs e)
        {
            var period = (Button)sender;
            if (selectedPeriod != period)
                await RefreshReport(period);
        }

        private void SetSelectedPeriod(Button period)
        {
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
        }
        private async Task RefreshReport(Button period, bool openingPage = false)
        {
            DateTime start = businessDate.Value.Date;
            DateTime end = start.AddDays(1);
            if (period == weekly)
            {
                start = start.AddDays(-((int)start.DayOfWeek + 6) % 7);
                end = start.AddDays(7);
            }
            else if (period == monthly)
            {
                start = start.AddDays(1 - start.Day);
                end = start.AddMonths(1);
            }
            else if (period == yearly)
            {
                start = new DateTime(start.Year, 1, 1);
                end = start.AddYears(1);
            }

            try
            {
                (DataRow Totals, DataTable Lines, IList<Product> Products) ReadReport() =>
                    (Totals: CanteenStore.Totals(start, end), Lines: CanteenStore.ProductSales(start, end),
                     Products: CanteenStore.Catalog.GetProducts());
                var report = openingPage ? await Task.Run(ReadReport) : await ButtonLoading.RunAsync(period, "Loading…", ReadReport);
                if (IsDisposed) return;
                SetSelectedPeriod(period);
                RenderReport(report.Totals, report.Lines, report.Products);
                reportStart = start;
                reportEnd = end;
                printReport.Enabled = true;
            }
            catch (Exception exception) when (!openingPage)
            {
                MessageBox.Show(this, exception.Message, "Report unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RenderReport(DataRow totals, DataTable productLines, IEnumerable<Product> items)
        {
            decimal gross = Convert.ToDecimal(totals["Gross"]);
            decimal refunds = Convert.ToDecimal(totals["RefundAmount"]);
            decimal net = gross - refunds;
            grossSalesValue.Text = revenueGrossValue.Text = gross.ToString("C2", Peso.Culture);
            refundsValue.Text = revenueRefundsValue.Text = refunds.ToString("C2", Peso.Culture);
            netSalesValue.Text = revenueNetValue.Text = profitRevenueValue.Text = net.ToString("C2", Peso.Culture);

            var lines = productLines.Rows.Cast<DataRow>().ToList();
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

            unitsValue.Text = items.Sum(product => (long)product.StockQuantity).ToString("N0");
            stockLevels.Rows.Clear();
            foreach (var product in items)
                stockLevels.Rows.Add(product.ProductName, product.Barcode, ProductUnits.FormatQuantity(product.StockQuantity, product.UnitOfMeasurement), product.CriticalStockLevel);
        }

        private async void OpenPurchasingReport(object sender, EventArgs e) =>
            await ucSupplier.ShowPurchasingReport(purchasingReport, FindForm());

        private async Task PrintReport()
        {
            var lines = productSales.Rows.Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow)
                .Select(row => new SalesReportDocument.Line(Convert.ToString(row.Cells[0].Value),
                    Convert.ToInt64(row.Cells[1].Value).ToString("N0"), Convert.ToString(row.Cells[2].Value))).ToArray();
            try
            {
                using (var document = new SalesReportDocument(reportStart, reportEnd, selectedPeriod.Text,
                    grossSalesValue.Text, refundsValue.Text, netSalesValue.Text, lines))
                    await PrintReview.PrintAsync(printReport, document);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Could not print report", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCardBorder(inventory, 12);
            roundedCorners.SetCornerRadius(daily, 8);
            roundedCorners.SetCornerRadius(weekly, 8);
            roundedCorners.SetCornerRadius(monthly, 8);
            roundedCorners.SetCornerRadius(yearly, 8);
            roundedCorners.SetCardBorder(dateBox, 8);
            roundedCorners.SetCardBorder(netCard, 12);
            roundedCorners.SetCardBorder(grossCard, 12);
            roundedCorners.SetCardBorder(refundCard, 12);
            roundedCorners.SetCornerRadius(productSales, 10);
            roundedCorners.SetCornerRadius(productTotal, 10);
            roundedCorners.SetCardBorder(topProducts, 12);
            roundedCorners.SetCornerRadius(firstRank, 12);
            roundedCorners.SetCornerRadius(firstTrack, 4);
            roundedCorners.SetCornerRadius(secondRank, 12);
            roundedCorners.SetCornerRadius(secondTrack, 4);
            roundedCorners.SetCornerRadius(thirdRank, 12);
            roundedCorners.SetCornerRadius(thirdTrack, 4);
            roundedCorners.SetCardBorder(unitsCard, 12);
            roundedCorners.SetCornerRadius(stockLevels, 10);
            roundedCorners.SetCardBorder(productSalesCard, 12);
            roundedCorners.SetCardBorder(stockLevelsCard, 12);
            roundedCorners.SetCardBorder(profit, 12);
            roundedCorners.SetCardBorder(revenue, 12);
            roundedCorners.SetCardBorder(cost, 12);
            roundedCorners.SetCornerRadius(printReport, 8);
            roundedCorners.SetCornerRadius(exportCsv, 8);
        }
    }
}
