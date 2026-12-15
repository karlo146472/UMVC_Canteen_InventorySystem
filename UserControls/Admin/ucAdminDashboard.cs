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
    public partial class ucAdminDashboard : UserControl, IPageLoading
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
            btnCreateUser.Click += (s, e) => CreateUserRequested?.Invoke(this, EventArgs.Empty);
            btnAddProduct.Click += (s, e) => AddProductRequested?.Invoke(this, EventArgs.Empty);
            btnStockIn.Click += (s, e) => StockInRequested?.Invoke(this, EventArgs.Empty);
            btnNewOrder.Click += (s, e) => CreatePurchaseOrderRequested?.Invoke(this, EventArgs.Empty);
            btnCreateOrder.Click += (s, e) => CreatePurchaseOrderRequested?.Invoke(this, EventArgs.Empty);
            btnViewOrders.Click += (s, e) => ViewPurchaseOrdersRequested?.Invoke(this, EventArgs.Empty);
            btnReports.Click += (s, e) => ReportsRequested?.Invoke(this, EventArgs.Empty);
        }
        async Task IPageLoading.LoadPageAsync()
        {
            DateTime start = DateTime.Today;
            var data = await Task.Run(() => (Totals: CanteenStore.Totals(start, start.AddDays(1)),
                Catalog: CanteenStore.Catalog.GetProducts(), Orders: CanteenStore.Orders(), Sales: CanteenStore.Sales()));
            if (IsDisposed) return;

            var totals = data.Totals;
            netSalesValue.Text = (Convert.ToDecimal(totals["Gross"]) - Convert.ToDecimal(totals["RefundAmount"])).ToString("C2", Peso.Culture);
            completedSalesValue.Text = Convert.ToString(totals["Completed"]);
            var catalog = data.Catalog;
            productStockValue.Text = catalog.Sum(p => (long)p.StockQuantity).ToString("N0");
            var low = catalog.Where(p => p.StockQuantity <= p.CriticalStockLevel).ToList();
            lowStockTitle.Text = low.Count == 0 ? "No products at critical stock" :
                low.Count + " products at critical stock · " + string.Join(", ", low.Take(3).Select(p => p.ProductName));
            var pending = data.Orders.Rows.Cast<DataRow>()
                .Where(row => (string)row["Status"] == "Ordered").ToList();
            pendingPurchasesValue.Text = pending.Count.ToString();
            int inset = orderDivider.Left;
            int listTop = orderDivider.Bottom + LogicalToDeviceUnits(5);
            var orders = new ListBox
            {
                AccessibleName = "Pending purchase orders",
                Location = new Point(inset, listTop),
                Size = new Size(orderDivider.Width, btnViewOrders.Top - listTop - LogicalToDeviceUnits(10)),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                BorderStyle = BorderStyle.None,
                IntegralHeight = false,
                HorizontalScrollbar = true
            };
            orders.Items.AddRange(pending.Select(row => (object)(row["OrderNumber"] + " · " + row["SupplierName"])).ToArray());
            if (orders.Items.Count == 0) orders.Items.Add("No outstanding purchase orders");
            pendingOrdersPanel.Controls.Add(orders);
            orders.BringToFront();

            int chartTop = hourlySalesHeading.Bottom + LogicalToDeviceUnits(14);
            var chart = new Chart { Location = new Point(hourlySalesHeading.Left, chartTop),
                Size = new Size(hourlySalesPanel.ClientSize.Width - hourlySalesHeading.Left * 2,
                    hourlySalesPanel.ClientSize.Height - chartTop - LogicalToDeviceUnits(14)),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom, BackColor = Color.White };
            var area = new ChartArea();
            area.AxisX.Interval = 3;
            area.AxisX.MajorGrid.Enabled = false;
            chart.ChartAreas.Add(area);
            var series = new Series("Sales") { ChartType = SeriesChartType.Column, Color = Utilities.UiTheme.PrimaryYellow };
            var amounts = data.Sales.Rows.Cast<DataRow>().Where(row =>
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
            roundedCorners.SetCardBorder(netSalesCard, 14);
            roundedCorners.SetCardBorder(completedSalesCard, 14);
            roundedCorners.SetCardBorder(productStockCard, 14);
            roundedCorners.SetCardBorder(pendingPurchasesCard, 14);
            roundedCorners.SetCornerRadius(btnAddProduct, 9);
            roundedCorners.SetCornerRadius(btnStockIn, 9);
            roundedCorners.SetCornerRadius(btnNewOrder, 9);
            roundedCorners.SetCornerRadius(btnReports, 9);
            roundedCorners.SetCardBorder(hourlySalesPanel, 14);
            roundedCorners.SetCornerRadius(chartMeasure, 7);
            roundedCorners.SetCardBorder(pendingOrdersPanel, 14);
            roundedCorners.SetCornerRadius(btnViewOrders, 9);
            roundedCorners.SetCardBorder(lowStockPanel, 14);
            roundedCorners.SetCornerRadius(btnCreateOrder, 9);
        }
    }
}
