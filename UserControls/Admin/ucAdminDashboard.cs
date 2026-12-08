using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            btnCreateUser.Click += (s, e) => CreateUserRequested?.Invoke(this, EventArgs.Empty);
            btnAddProduct.Click += (s, e) => AddProductRequested?.Invoke(this, EventArgs.Empty);
            btnStockIn.Click += (s, e) => StockInRequested?.Invoke(this, EventArgs.Empty);
            btnNewOrder.Click += (s, e) => CreatePurchaseOrderRequested?.Invoke(this, EventArgs.Empty);
            btnCreateOrder.Click += (s, e) => CreatePurchaseOrderRequested?.Invoke(this, EventArgs.Empty);
            btnViewOrders.Click += (s, e) => ViewPurchaseOrdersRequested?.Invoke(this, EventArgs.Empty);
            btnReports.Click += (s, e) => ReportsRequested?.Invoke(this, EventArgs.Empty);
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
