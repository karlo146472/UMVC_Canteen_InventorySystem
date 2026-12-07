namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    partial class ucAdminDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private UMVC_Canteen_InventorySystem.Utilities.RoundedCorners roundedCorners;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.roundedCorners = new UMVC_Canteen_InventorySystem.Utilities.RoundedCorners(this.components);
            this.btnCreateUser = new System.Windows.Forms.Button();
            this.netSalesCard = new System.Windows.Forms.Panel();
            this.netSalesTitle = new System.Windows.Forms.Label();
            this.netSalesValue = new System.Windows.Forms.Label();
            this.completedSalesCard = new System.Windows.Forms.Panel();
            this.completedSalesTitle = new System.Windows.Forms.Label();
            this.completedSalesValue = new System.Windows.Forms.Label();
            this.productStockCard = new System.Windows.Forms.Panel();
            this.productStockTitle = new System.Windows.Forms.Label();
            this.productStockValue = new System.Windows.Forms.Label();
            this.pendingPurchasesCard = new System.Windows.Forms.Panel();
            this.pendingPurchasesTitle = new System.Windows.Forms.Label();
            this.pendingPurchasesValue = new System.Windows.Forms.Label();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.btnStockIn = new System.Windows.Forms.Button();
            this.btnNewOrder = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.hourlySalesPanel = new System.Windows.Forms.Panel();
            this.hourlySalesHeading = new System.Windows.Forms.Label();
            this.chartMeasure = new System.Windows.Forms.Label();
            this.pendingOrdersPanel = new System.Windows.Forms.Panel();
            this.pendingOrdersHeading = new System.Windows.Forms.Label();
            this.orderDivider = new System.Windows.Forms.Panel();
            this.btnViewOrders = new System.Windows.Forms.Button();
            this.lowStockPanel = new System.Windows.Forms.Panel();
            this.lowStockTitle = new System.Windows.Forms.Label();
            this.btnCreateOrder = new System.Windows.Forms.Button();
            this.header = new System.Windows.Forms.Panel();
            this.breadcrumb = new System.Windows.Forms.Label();
            this.heading = new System.Windows.Forms.Label();
            this.subtitle = new System.Windows.Forms.Label();
            this.metrics = new System.Windows.Forms.TableLayoutPanel();
            this.quickAccess = new System.Windows.Forms.FlowLayoutPanel();
            this.quickTitle = new System.Windows.Forms.Label();
            this.detailRow = new System.Windows.Forms.TableLayoutPanel();
            this.netSalesCard.SuspendLayout();
            this.completedSalesCard.SuspendLayout();
            this.productStockCard.SuspendLayout();
            this.pendingPurchasesCard.SuspendLayout();
            this.hourlySalesPanel.SuspendLayout();
            this.pendingOrdersPanel.SuspendLayout();
            this.lowStockPanel.SuspendLayout();
            this.header.SuspendLayout();
            this.metrics.SuspendLayout();
            this.quickAccess.SuspendLayout();
            this.detailRow.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCreateUser
            // 
            this.btnCreateUser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.roundedCorners.SetCornerRadius(this.btnCreateUser, 9);
            this.btnCreateUser.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnCreateUser.FlatAppearance.BorderSize = 0;
            this.btnCreateUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCreateUser.Location = new System.Drawing.Point(1076, 113);
            this.btnCreateUser.Name = "btnCreateUser";
            this.btnCreateUser.Size = new System.Drawing.Size(110, 42);
            this.btnCreateUser.TabIndex = 3;
            this.btnCreateUser.Text = "+ Create user";
            this.btnCreateUser.UseVisualStyleBackColor = false;
            // 
            // netSalesCard
            // 
            this.netSalesCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(206)))));
            this.netSalesCard.Controls.Add(this.netSalesTitle);
            this.netSalesCard.Controls.Add(this.netSalesValue);
            this.roundedCorners.SetCornerRadius(this.netSalesCard, 14);
            this.netSalesCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.netSalesCard.Location = new System.Drawing.Point(0, 0);
            this.netSalesCard.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            this.netSalesCard.Name = "netSalesCard";
            this.netSalesCard.Size = new System.Drawing.Size(282, 96);
            this.netSalesCard.TabIndex = 0;
            // 
            // netSalesTitle
            // 
            this.netSalesTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.netSalesTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.netSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.netSalesTitle.Location = new System.Drawing.Point(16, 12);
            this.netSalesTitle.Name = "netSalesTitle";
            this.netSalesTitle.Size = new System.Drawing.Size(250, 28);
            this.netSalesTitle.TabIndex = 0;
            this.netSalesTitle.Text = "Net sales";
            this.netSalesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // netSalesValue
            // 
            this.netSalesValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.netSalesValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.netSalesValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.netSalesValue.Location = new System.Drawing.Point(16, 40);
            this.netSalesValue.Name = "netSalesValue";
            this.netSalesValue.Size = new System.Drawing.Size(250, 43);
            this.netSalesValue.TabIndex = 1;
            this.netSalesValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // completedSalesCard
            // 
            this.completedSalesCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.completedSalesCard.Controls.Add(this.completedSalesTitle);
            this.completedSalesCard.Controls.Add(this.completedSalesValue);
            this.roundedCorners.SetCornerRadius(this.completedSalesCard, 14);
            this.completedSalesCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.completedSalesCard.Location = new System.Drawing.Point(296, 0);
            this.completedSalesCard.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.completedSalesCard.Name = "completedSalesCard";
            this.completedSalesCard.Size = new System.Drawing.Size(275, 96);
            this.completedSalesCard.TabIndex = 1;
            // 
            // completedSalesTitle
            // 
            this.completedSalesTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.completedSalesTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.completedSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.completedSalesTitle.Location = new System.Drawing.Point(16, 12);
            this.completedSalesTitle.Name = "completedSalesTitle";
            this.completedSalesTitle.Size = new System.Drawing.Size(243, 28);
            this.completedSalesTitle.TabIndex = 0;
            this.completedSalesTitle.Text = "Completed sales";
            this.completedSalesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // completedSalesValue
            // 
            this.completedSalesValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.completedSalesValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.completedSalesValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.completedSalesValue.Location = new System.Drawing.Point(16, 40);
            this.completedSalesValue.Name = "completedSalesValue";
            this.completedSalesValue.Size = new System.Drawing.Size(243, 43);
            this.completedSalesValue.TabIndex = 1;
            this.completedSalesValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // productStockCard
            // 
            this.productStockCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.productStockCard.Controls.Add(this.productStockTitle);
            this.productStockCard.Controls.Add(this.productStockValue);
            this.roundedCorners.SetCornerRadius(this.productStockCard, 14);
            this.productStockCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productStockCard.Location = new System.Drawing.Point(585, 0);
            this.productStockCard.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.productStockCard.Name = "productStockCard";
            this.productStockCard.Size = new System.Drawing.Size(275, 96);
            this.productStockCard.TabIndex = 2;
            // 
            // productStockTitle
            // 
            this.productStockTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.productStockTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.productStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.productStockTitle.Location = new System.Drawing.Point(16, 12);
            this.productStockTitle.Name = "productStockTitle";
            this.productStockTitle.Size = new System.Drawing.Size(243, 28);
            this.productStockTitle.TabIndex = 0;
            this.productStockTitle.Text = "Products in stock";
            this.productStockTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // productStockValue
            // 
            this.productStockValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.productStockValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.productStockValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.productStockValue.Location = new System.Drawing.Point(16, 40);
            this.productStockValue.Name = "productStockValue";
            this.productStockValue.Size = new System.Drawing.Size(243, 43);
            this.productStockValue.TabIndex = 1;
            this.productStockValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pendingPurchasesCard
            // 
            this.pendingPurchasesCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pendingPurchasesCard.Controls.Add(this.pendingPurchasesTitle);
            this.pendingPurchasesCard.Controls.Add(this.pendingPurchasesValue);
            this.roundedCorners.SetCornerRadius(this.pendingPurchasesCard, 14);
            this.pendingPurchasesCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pendingPurchasesCard.Location = new System.Drawing.Point(874, 0);
            this.pendingPurchasesCard.Margin = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.pendingPurchasesCard.Name = "pendingPurchasesCard";
            this.pendingPurchasesCard.Size = new System.Drawing.Size(284, 96);
            this.pendingPurchasesCard.TabIndex = 3;
            // 
            // pendingPurchasesTitle
            // 
            this.pendingPurchasesTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pendingPurchasesTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.pendingPurchasesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.pendingPurchasesTitle.Location = new System.Drawing.Point(16, 12);
            this.pendingPurchasesTitle.Name = "pendingPurchasesTitle";
            this.pendingPurchasesTitle.Size = new System.Drawing.Size(252, 28);
            this.pendingPurchasesTitle.TabIndex = 0;
            this.pendingPurchasesTitle.Text = "Pending purchase orders";
            this.pendingPurchasesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pendingPurchasesValue
            // 
            this.pendingPurchasesValue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pendingPurchasesValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.pendingPurchasesValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.pendingPurchasesValue.Location = new System.Drawing.Point(16, 40);
            this.pendingPurchasesValue.Name = "pendingPurchasesValue";
            this.pendingPurchasesValue.Size = new System.Drawing.Size(252, 43);
            this.pendingPurchasesValue.TabIndex = 1;
            this.pendingPurchasesValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.roundedCorners.SetCornerRadius(this.btnAddProduct, 9);
            this.btnAddProduct.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProduct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAddProduct.Location = new System.Drawing.Point(129, 0);
            this.btnAddProduct.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(120, 43);
            this.btnAddProduct.TabIndex = 1;
            this.btnAddProduct.Text = "＋ Add product";
            this.btnAddProduct.UseVisualStyleBackColor = false;
            // 
            // btnStockIn
            // 
            this.btnStockIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.roundedCorners.SetCornerRadius(this.btnStockIn, 9);
            this.btnStockIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnStockIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockIn.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnStockIn.Location = new System.Drawing.Point(258, 0);
            this.btnStockIn.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.btnStockIn.Name = "btnStockIn";
            this.btnStockIn.Size = new System.Drawing.Size(140, 43);
            this.btnStockIn.TabIndex = 2;
            this.btnStockIn.Text = "↓ Record stock in";
            this.btnStockIn.UseVisualStyleBackColor = false;
            // 
            // btnNewOrder
            // 
            this.btnNewOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.roundedCorners.SetCornerRadius(this.btnNewOrder, 9);
            this.btnNewOrder.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnNewOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewOrder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNewOrder.Location = new System.Drawing.Point(407, 0);
            this.btnNewOrder.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.btnNewOrder.Name = "btnNewOrder";
            this.btnNewOrder.Size = new System.Drawing.Size(184, 43);
            this.btnNewOrder.TabIndex = 3;
            this.btnNewOrder.Text = "＋ Create purchase order";
            this.btnNewOrder.UseVisualStyleBackColor = false;
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.roundedCorners.SetCornerRadius(this.btnReports, 9);
            this.btnReports.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReports.Location = new System.Drawing.Point(600, 0);
            this.btnReports.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(124, 43);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text = "↗ View reports";
            this.btnReports.UseVisualStyleBackColor = false;
            // 
            // hourlySalesPanel
            // 
            this.hourlySalesPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.hourlySalesPanel.Controls.Add(this.hourlySalesHeading);
            this.hourlySalesPanel.Controls.Add(this.chartMeasure);
            this.roundedCorners.SetCornerRadius(this.hourlySalesPanel, 14);
            this.hourlySalesPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hourlySalesPanel.Location = new System.Drawing.Point(0, 0);
            this.hourlySalesPanel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.hourlySalesPanel.Name = "hourlySalesPanel";
            this.hourlySalesPanel.Size = new System.Drawing.Size(686, 246);
            this.hourlySalesPanel.TabIndex = 0;
            // 
            // hourlySalesHeading
            // 
            this.hourlySalesHeading.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.hourlySalesHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.hourlySalesHeading.Location = new System.Drawing.Point(18, 14);
            this.hourlySalesHeading.Name = "hourlySalesHeading";
            this.hourlySalesHeading.Size = new System.Drawing.Size(240, 34);
            this.hourlySalesHeading.TabIndex = 0;
            this.hourlySalesHeading.Text = "Sales by hour";
            this.hourlySalesHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chartMeasure
            // 
            this.chartMeasure.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chartMeasure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.roundedCorners.SetCornerRadius(this.chartMeasure, 7);
            this.chartMeasure.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.chartMeasure.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.chartMeasure.Location = new System.Drawing.Point(594, 20);
            this.chartMeasure.Name = "chartMeasure";
            this.chartMeasure.Size = new System.Drawing.Size(74, 22);
            this.chartMeasure.TabIndex = 1;
            this.chartMeasure.Text = "NET SALES";
            this.chartMeasure.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pendingOrdersPanel
            // 
            this.pendingOrdersPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pendingOrdersPanel.Controls.Add(this.pendingOrdersHeading);
            this.pendingOrdersPanel.Controls.Add(this.orderDivider);
            this.pendingOrdersPanel.Controls.Add(this.btnViewOrders);
            this.roundedCorners.SetCornerRadius(this.pendingOrdersPanel, 14);
            this.pendingOrdersPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pendingOrdersPanel.Location = new System.Drawing.Point(702, 0);
            this.pendingOrdersPanel.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pendingOrdersPanel.Name = "pendingOrdersPanel";
            this.pendingOrdersPanel.Size = new System.Drawing.Size(456, 246);
            this.pendingOrdersPanel.TabIndex = 1;
            // 
            // pendingOrdersHeading
            // 
            this.pendingOrdersHeading.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.pendingOrdersHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.pendingOrdersHeading.Location = new System.Drawing.Point(18, 14);
            this.pendingOrdersHeading.Name = "pendingOrdersHeading";
            this.pendingOrdersHeading.Size = new System.Drawing.Size(240, 34);
            this.pendingOrdersHeading.TabIndex = 0;
            this.pendingOrdersHeading.Text = "Pending orders";
            this.pendingOrdersHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // orderDivider
            // 
            this.orderDivider.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.orderDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.orderDivider.Location = new System.Drawing.Point(18, 56);
            this.orderDivider.Name = "orderDivider";
            this.orderDivider.Size = new System.Drawing.Size(420, 1);
            this.orderDivider.TabIndex = 1;
            // 
            // btnViewOrders
            // 
            this.btnViewOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.roundedCorners.SetCornerRadius(this.btnViewOrders, 9);
            this.btnViewOrders.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnViewOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewOrders.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnViewOrders.Location = new System.Drawing.Point(18, 184);
            this.btnViewOrders.Name = "btnViewOrders";
            this.btnViewOrders.Size = new System.Drawing.Size(166, 43);
            this.btnViewOrders.TabIndex = 2;
            this.btnViewOrders.Text = "View purchase orders";
            this.btnViewOrders.UseVisualStyleBackColor = false;
            // 
            // lowStockPanel
            // 
            this.lowStockPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lowStockPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(206)))));
            this.lowStockPanel.Controls.Add(this.lowStockTitle);
            this.lowStockPanel.Controls.Add(this.btnCreateOrder);
            this.roundedCorners.SetCornerRadius(this.lowStockPanel, 14);
            this.lowStockPanel.Location = new System.Drawing.Point(28, 630);
            this.lowStockPanel.Name = "lowStockPanel";
            this.lowStockPanel.Size = new System.Drawing.Size(1158, 110);
            this.lowStockPanel.TabIndex = 7;
            // 
            // lowStockTitle
            // 
            this.lowStockTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lowStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lowStockTitle.Location = new System.Drawing.Point(16, 12);
            this.lowStockTitle.Name = "lowStockTitle";
            this.lowStockTitle.Size = new System.Drawing.Size(330, 34);
            this.lowStockTitle.TabIndex = 0;
            this.lowStockTitle.Text = "Low stock alert";
            this.lowStockTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnCreateOrder
            // 
            this.btnCreateOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.roundedCorners.SetCornerRadius(this.btnCreateOrder, 9);
            this.btnCreateOrder.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnCreateOrder.FlatAppearance.BorderSize = 0;
            this.btnCreateOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateOrder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCreateOrder.Location = new System.Drawing.Point(976, 52);
            this.btnCreateOrder.Name = "btnCreateOrder";
            this.btnCreateOrder.Size = new System.Drawing.Size(166, 42);
            this.btnCreateOrder.TabIndex = 1;
            this.btnCreateOrder.Text = "Create purchase order";
            this.btnCreateOrder.UseVisualStyleBackColor = false;
            // 
            // header
            // 
            this.header.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.header.Controls.Add(this.breadcrumb);
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(1214, 72);
            this.header.TabIndex = 0;
            // 
            // breadcrumb
            // 
            this.breadcrumb.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.breadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.breadcrumb.Location = new System.Drawing.Point(28, 0);
            this.breadcrumb.Name = "breadcrumb";
            this.breadcrumb.Size = new System.Drawing.Size(300, 72);
            this.breadcrumb.TabIndex = 0;
            this.breadcrumb.Text = "UMVC Canteen   /   Dashboard";
            this.breadcrumb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // heading
            // 
            this.heading.Font = new System.Drawing.Font("Microsoft Sans Serif", 27F, System.Drawing.FontStyle.Bold);
            this.heading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.heading.Location = new System.Drawing.Point(28, 96);
            this.heading.Name = "heading";
            this.heading.Size = new System.Drawing.Size(490, 52);
            this.heading.TabIndex = 1;
            this.heading.Text = "Admin dashboard";
            this.heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // subtitle
            // 
            this.subtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.subtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.subtitle.Location = new System.Drawing.Point(28, 147);
            this.subtitle.Name = "subtitle";
            this.subtitle.Size = new System.Drawing.Size(450, 28);
            this.subtitle.TabIndex = 2;
            this.subtitle.Text = "Today’s activity across the store";
            this.subtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // metrics
            // 
            this.metrics.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.metrics.ColumnCount = 4;
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.Controls.Add(this.netSalesCard, 0, 0);
            this.metrics.Controls.Add(this.completedSalesCard, 1, 0);
            this.metrics.Controls.Add(this.productStockCard, 2, 0);
            this.metrics.Controls.Add(this.pendingPurchasesCard, 3, 0);
            this.metrics.Location = new System.Drawing.Point(28, 188);
            this.metrics.Margin = new System.Windows.Forms.Padding(0);
            this.metrics.Name = "metrics";
            this.metrics.RowCount = 1;
            this.metrics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.metrics.Size = new System.Drawing.Size(1158, 96);
            this.metrics.TabIndex = 4;
            // 
            // quickAccess
            // 
            this.quickAccess.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.quickAccess.Controls.Add(this.quickTitle);
            this.quickAccess.Controls.Add(this.btnAddProduct);
            this.quickAccess.Controls.Add(this.btnStockIn);
            this.quickAccess.Controls.Add(this.btnNewOrder);
            this.quickAccess.Controls.Add(this.btnReports);
            this.quickAccess.Location = new System.Drawing.Point(28, 302);
            this.quickAccess.Name = "quickAccess";
            this.quickAccess.Size = new System.Drawing.Size(1158, 48);
            this.quickAccess.TabIndex = 5;
            this.quickAccess.WrapContents = false;
            // 
            // quickTitle
            // 
            this.quickTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.quickTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.quickTitle.Location = new System.Drawing.Point(0, 0);
            this.quickTitle.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.quickTitle.Name = "quickTitle";
            this.quickTitle.Size = new System.Drawing.Size(125, 42);
            this.quickTitle.TabIndex = 0;
            this.quickTitle.Text = "Quick access";
            this.quickTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // detailRow
            // 
            this.detailRow.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.detailRow.ColumnCount = 2;
            this.detailRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.detailRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.detailRow.Controls.Add(this.hourlySalesPanel, 0, 0);
            this.detailRow.Controls.Add(this.pendingOrdersPanel, 1, 0);
            this.detailRow.Location = new System.Drawing.Point(28, 365);
            this.detailRow.Margin = new System.Windows.Forms.Padding(0);
            this.detailRow.Name = "detailRow";
            this.detailRow.RowCount = 1;
            this.detailRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.detailRow.Size = new System.Drawing.Size(1158, 246);
            this.detailRow.TabIndex = 6;
            // 
            // ucAdminDashboard
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(760, 760);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.header);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.subtitle);
            this.Controls.Add(this.btnCreateUser);
            this.Controls.Add(this.metrics);
            this.Controls.Add(this.quickAccess);
            this.Controls.Add(this.detailRow);
            this.Controls.Add(this.lowStockPanel);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.Name = "ucAdminDashboard";
            this.Size = new System.Drawing.Size(1214, 960);
            this.netSalesCard.ResumeLayout(false);
            this.completedSalesCard.ResumeLayout(false);
            this.productStockCard.ResumeLayout(false);
            this.pendingPurchasesCard.ResumeLayout(false);
            this.hourlySalesPanel.ResumeLayout(false);
            this.pendingOrdersPanel.ResumeLayout(false);
            this.lowStockPanel.ResumeLayout(false);
            this.header.ResumeLayout(false);
            this.metrics.ResumeLayout(false);
            this.quickAccess.ResumeLayout(false);
            this.detailRow.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label breadcrumb;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Label subtitle;
        private System.Windows.Forms.Button btnCreateUser;
        private System.Windows.Forms.TableLayoutPanel metrics;
        private System.Windows.Forms.Panel netSalesCard;
        private System.Windows.Forms.Label netSalesTitle;
        private System.Windows.Forms.Label netSalesValue;
        private System.Windows.Forms.Panel completedSalesCard;
        private System.Windows.Forms.Label completedSalesTitle;
        private System.Windows.Forms.Label completedSalesValue;
        private System.Windows.Forms.Panel productStockCard;
        private System.Windows.Forms.Label productStockTitle;
        private System.Windows.Forms.Label productStockValue;
        private System.Windows.Forms.Panel pendingPurchasesCard;
        private System.Windows.Forms.Label pendingPurchasesTitle;
        private System.Windows.Forms.Label pendingPurchasesValue;
        private System.Windows.Forms.FlowLayoutPanel quickAccess;
        private System.Windows.Forms.Label quickTitle;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Button btnStockIn;
        private System.Windows.Forms.Button btnNewOrder;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.TableLayoutPanel detailRow;
        private System.Windows.Forms.Panel hourlySalesPanel;
        private System.Windows.Forms.Label hourlySalesHeading;
        private System.Windows.Forms.Label chartMeasure;
        private System.Windows.Forms.Panel pendingOrdersPanel;
        private System.Windows.Forms.Label pendingOrdersHeading;
        private System.Windows.Forms.Panel orderDivider;
        private System.Windows.Forms.Button btnViewOrders;
        private System.Windows.Forms.Panel lowStockPanel;
        private System.Windows.Forms.Label lowStockTitle;
        private System.Windows.Forms.Button btnCreateOrder;
    }
}
