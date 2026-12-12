using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucAdminDashboard : UserControl
    {
        public event EventHandler CreateUserRequested;
        public event EventHandler AddProductRequested;
        public event EventHandler StockInRequested;
        public event EventHandler CreatePurchaseOrderRequested;
        public event EventHandler ViewPurchaseOrdersRequested;
        public event EventHandler ReportsRequested;

        public ucAdminDashboard()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            this.Dock = DockStyle.Fill;
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime) ReadDashboard();
            btnCreateUser.Click += (s, e) => CreateUserRequested?.Invoke(this, EventArgs.Empty);
            btnAddProduct.Click += (s, e) => AddProductRequested?.Invoke(this, EventArgs.Empty);
            btnStockIn.Click += (s, e) => StockInRequested?.Invoke(this, EventArgs.Empty);
            btnNewOrder.Click += (s, e) => CreatePurchaseOrderRequested?.Invoke(this, EventArgs.Empty);
            btnCreateOrder.Click += (s, e) => CreatePurchaseOrderRequested?.Invoke(this, EventArgs.Empty);
            btnViewOrders.Click += (s, e) => ViewPurchaseOrdersRequested?.Invoke(this, EventArgs.Empty);
            btnReports.Click += (s, e) => ReportsRequested?.Invoke(this, EventArgs.Empty);
        }
        private void ReadDashboard()
        {
            DateTime start = DateTime.Today;
            var totals = CanteenStore.Totals(start, start.AddDays(1));
            netSalesValue.Text = (Convert.ToDecimal(totals["Gross"]) - Convert.ToDecimal(totals["RefundAmount"])).ToString("C2", Peso.Culture);
            completedSalesValue.Text = Convert.ToString(totals["Completed"]);
            var catalog = CanteenStore.Catalog.GetProducts();
            productStockValue.Text = catalog.Sum(p => (long)p.StockQuantity).ToString("N0");
            var low = catalog.Where(p => p.StockQuantity <= p.CriticalStockLevel).ToList();
            lowStockTitle.Text = low.Count == 0 ? "No products at critical stock" :
                low.Count + " products at critical stock · " + string.Join(", ", low.Take(3).Select(p => p.ProductName));
            var pending = CanteenStore.Orders().Rows.Cast<DataRow>()
                .Where(row => (string)row["Status"] == "Ordered").ToList();
            pendingPurchasesValue.Text = pending.Count.ToString();
            var orders = new ListBox { Location = new Point(18, 62), Size = new Size(pendingOrdersPanel.Width - 36, 112),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BorderStyle = BorderStyle.None };
            orders.Items.AddRange(pending.Take(5).Select(row => (object)(row["OrderNumber"] + " · " + row["SupplierName"])).ToArray());
            if (orders.Items.Count == 0) orders.Items.Add("No outstanding purchase orders");
            pendingOrdersPanel.Controls.Add(orders);
            orders.BringToFront();

            var chart = new Chart { Location = new Point(18, 62), Size = new Size(hourlySalesPanel.Width - 36, 170),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom, BackColor = Color.White };
            var area = new ChartArea();
            area.AxisX.Interval = 3;
            area.AxisX.MajorGrid.Enabled = false;
            chart.ChartAreas.Add(area);
            var series = new Series("Sales") { ChartType = SeriesChartType.Column, Color = Utilities.UiTheme.PrimaryYellow };
            var amounts = CanteenStore.Sales().Rows.Cast<DataRow>().Where(row =>
                (string)row["Status"] != "Voided" && CanteenStore.LocalDate(row["SaleDate"]).Date == start)
                .GroupBy(row => CanteenStore.LocalDate(row["SaleDate"]).Hour)
                .ToDictionary(group => group.Key, group => group.Sum(row => (decimal)row["TotalAmount"]));
            for (int hour = 0; hour < 24; hour++)
                series.Points.AddXY(hour.ToString("00") + ":00", amounts.TryGetValue(hour, out decimal amount) ? amount : 0m);
            chart.Series.Add(series);
            hourlySalesPanel.Controls.Add(chart);
            chart.BringToFront();
        }

        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(btnCreateUser, 9);
            roundedCorners.SetCornerRadius(netSalesCard, 14);
            roundedCorners.SetCornerRadius(completedSalesCard, 14);
            roundedCorners.SetCornerRadius(productStockCard, 14);
            roundedCorners.SetCornerRadius(pendingPurchasesCard, 14);
            roundedCorners.SetCornerRadius(btnAddProduct, 9);
            roundedCorners.SetCornerRadius(btnStockIn, 9);
            roundedCorners.SetCornerRadius(btnNewOrder, 9);
            roundedCorners.SetCornerRadius(btnReports, 9);
            roundedCorners.SetCornerRadius(hourlySalesPanel, 14);
            roundedCorners.SetCornerRadius(chartMeasure, 7);
            roundedCorners.SetCornerRadius(pendingOrdersPanel, 14);
            roundedCorners.SetCornerRadius(btnViewOrders, 9);
            roundedCorners.SetCornerRadius(lowStockPanel, 14);
            roundedCorners.SetCornerRadius(btnCreateOrder, 9);
        }
    }
}
