namespace UMVC_Canteen_InventorySystem.Forms
{
    partial class AdminMainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminMainForm));
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnInventoryManagement = new System.Windows.Forms.Button();
            this.pnlInventorySubmenu = new System.Windows.Forms.Panel();
            this.btnOrders = new System.Windows.Forms.Button();
            this.btnSupplier = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnStocks = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnSalesManagement = new System.Windows.Forms.Button();
            this.pnlSalesSubmenu = new System.Windows.Forms.Panel();
            this.btnReportAnalysis = new System.Windows.Forms.Button();
            this.btnRefundVoid = new System.Windows.Forms.Button();
            this.btnTransactionHistory = new System.Windows.Forms.Button();
            this.btnAdministration = new System.Windows.Forms.Button();
            this.pnlAdministrationSubmenu = new System.Windows.Forms.Panel();
            this.btnDatabaseBackup = new System.Windows.Forms.Button();
            this.btnActivityLogs = new System.Windows.Forms.Button();
            this.btnUserManagement = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pcbLogo = new System.Windows.Forms.PictureBox();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.pnlInventorySubmenu.SuspendLayout();
            this.pnlSalesSubmenu.SuspendLayout();
            this.pnlAdministrationSubmenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcbLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(183)))), ((int)(((byte)(105)))));
            this.panel1.Controls.Add(this.flowLayoutPanel1);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.pcbLogo);
            this.panel1.Location = new System.Drawing.Point(2, 1);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(230, 789);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btnDashboard);
            this.flowLayoutPanel1.Controls.Add(this.btnInventoryManagement);
            this.flowLayoutPanel1.Controls.Add(this.pnlInventorySubmenu);
            this.flowLayoutPanel1.Controls.Add(this.btnSalesManagement);
            this.flowLayoutPanel1.Controls.Add(this.pnlSalesSubmenu);
            this.flowLayoutPanel1.Controls.Add(this.btnAdministration);
            this.flowLayoutPanel1.Controls.Add(this.pnlAdministrationSubmenu);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(10, 169);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(205, 536);
            this.flowLayoutPanel1.TabIndex = 6;
            // 
            // btnDashboard
            // 
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(13, 13);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(88, 23);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = true;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnInventoryManagement
            // 
            this.btnInventoryManagement.FlatAppearance.BorderSize = 0;
            this.btnInventoryManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventoryManagement.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnInventoryManagement.ForeColor = System.Drawing.Color.White;
            this.btnInventoryManagement.Location = new System.Drawing.Point(13, 42);
            this.btnInventoryManagement.Name = "btnInventoryManagement";
            this.btnInventoryManagement.Size = new System.Drawing.Size(163, 28);
            this.btnInventoryManagement.TabIndex = 1;
            this.btnInventoryManagement.Text = "Inventory Management";
            this.btnInventoryManagement.UseVisualStyleBackColor = true;
            this.btnInventoryManagement.Click += new System.EventHandler(this.btnInventoryManagement_Click);
            // 
            // pnlInventorySubmenu
            // 
            this.pnlInventorySubmenu.Controls.Add(this.btnOrders);
            this.pnlInventorySubmenu.Controls.Add(this.btnSupplier);
            this.pnlInventorySubmenu.Controls.Add(this.btnCategories);
            this.pnlInventorySubmenu.Controls.Add(this.btnStocks);
            this.pnlInventorySubmenu.Controls.Add(this.btnProducts);
            this.pnlInventorySubmenu.Location = new System.Drawing.Point(13, 76);
            this.pnlInventorySubmenu.Name = "pnlInventorySubmenu";
            this.pnlInventorySubmenu.Size = new System.Drawing.Size(181, 175);
            this.pnlInventorySubmenu.TabIndex = 2;
            this.pnlInventorySubmenu.Visible = false;
            // 
            // btnOrders
            // 
            this.btnOrders.FlatAppearance.BorderSize = 0;
            this.btnOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrders.ForeColor = System.Drawing.Color.White;
            this.btnOrders.Location = new System.Drawing.Point(37, 129);
            this.btnOrders.Name = "btnOrders";
            this.btnOrders.Size = new System.Drawing.Size(73, 28);
            this.btnOrders.TabIndex = 7;
            this.btnOrders.Text = "Orders";
            this.btnOrders.UseVisualStyleBackColor = true;
            this.btnOrders.Click += new System.EventHandler(this.btnOrders_Click);
            // 
            // btnSupplier
            // 
            this.btnSupplier.FlatAppearance.BorderSize = 0;
            this.btnSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupplier.ForeColor = System.Drawing.Color.White;
            this.btnSupplier.Location = new System.Drawing.Point(37, 95);
            this.btnSupplier.Name = "btnSupplier";
            this.btnSupplier.Size = new System.Drawing.Size(88, 28);
            this.btnSupplier.TabIndex = 6;
            this.btnSupplier.Text = "Supplier";
            this.btnSupplier.UseVisualStyleBackColor = true;
            this.btnSupplier.Click += new System.EventHandler(this.btnSupplier_Click);
            // 
            // btnCategories
            // 
            this.btnCategories.FlatAppearance.BorderSize = 0;
            this.btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCategories.ForeColor = System.Drawing.Color.White;
            this.btnCategories.Location = new System.Drawing.Point(37, 61);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(100, 28);
            this.btnCategories.TabIndex = 5;
            this.btnCategories.Text = "Categories";
            this.btnCategories.UseVisualStyleBackColor = true;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // btnStocks
            // 
            this.btnStocks.FlatAppearance.BorderSize = 0;
            this.btnStocks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStocks.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStocks.ForeColor = System.Drawing.Color.White;
            this.btnStocks.Location = new System.Drawing.Point(37, 32);
            this.btnStocks.Name = "btnStocks";
            this.btnStocks.Size = new System.Drawing.Size(73, 23);
            this.btnStocks.TabIndex = 4;
            this.btnStocks.Text = "Stocks";
            this.btnStocks.UseVisualStyleBackColor = true;
            this.btnStocks.Click += new System.EventHandler(this.btnStocks_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProducts.ForeColor = System.Drawing.Color.White;
            this.btnProducts.Location = new System.Drawing.Point(37, 3);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(88, 23);
            this.btnProducts.TabIndex = 3;
            this.btnProducts.Text = "Products";
            this.btnProducts.UseVisualStyleBackColor = true;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnSalesManagement
            // 
            this.btnSalesManagement.FlatAppearance.BorderSize = 0;
            this.btnSalesManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalesManagement.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnSalesManagement.ForeColor = System.Drawing.Color.White;
            this.btnSalesManagement.Location = new System.Drawing.Point(13, 257);
            this.btnSalesManagement.Name = "btnSalesManagement";
            this.btnSalesManagement.Size = new System.Drawing.Size(137, 28);
            this.btnSalesManagement.TabIndex = 3;
            this.btnSalesManagement.Text = "Sales Management";
            this.btnSalesManagement.UseVisualStyleBackColor = true;
            this.btnSalesManagement.Click += new System.EventHandler(this.btnSalesManagement_Click);
            // 
            // pnlSalesSubmenu
            // 
            this.pnlSalesSubmenu.Controls.Add(this.btnReportAnalysis);
            this.pnlSalesSubmenu.Controls.Add(this.btnRefundVoid);
            this.pnlSalesSubmenu.Controls.Add(this.btnTransactionHistory);
            this.pnlSalesSubmenu.Location = new System.Drawing.Point(13, 291);
            this.pnlSalesSubmenu.Name = "pnlSalesSubmenu";
            this.pnlSalesSubmenu.Size = new System.Drawing.Size(181, 94);
            this.pnlSalesSubmenu.TabIndex = 4;
            this.pnlSalesSubmenu.Visible = false;
            // 
            // btnReportAnalysis
            // 
            this.btnReportAnalysis.FlatAppearance.BorderSize = 0;
            this.btnReportAnalysis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportAnalysis.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReportAnalysis.ForeColor = System.Drawing.Color.White;
            this.btnReportAnalysis.Location = new System.Drawing.Point(18, 61);
            this.btnReportAnalysis.Name = "btnReportAnalysis";
            this.btnReportAnalysis.Size = new System.Drawing.Size(160, 23);
            this.btnReportAnalysis.TabIndex = 10;
            this.btnReportAnalysis.Text = "Report and Analysis";
            this.btnReportAnalysis.UseVisualStyleBackColor = true;
            this.btnReportAnalysis.Click += new System.EventHandler(this.btnReportAnalysis_Click);
            // 
            // btnRefundVoid
            // 
            this.btnRefundVoid.FlatAppearance.BorderSize = 0;
            this.btnRefundVoid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefundVoid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefundVoid.ForeColor = System.Drawing.Color.White;
            this.btnRefundVoid.Location = new System.Drawing.Point(18, 32);
            this.btnRefundVoid.Name = "btnRefundVoid";
            this.btnRefundVoid.Size = new System.Drawing.Size(160, 23);
            this.btnRefundVoid.TabIndex = 9;
            this.btnRefundVoid.Text = "Refunds and Void";
            this.btnRefundVoid.UseVisualStyleBackColor = true;
            this.btnRefundVoid.Click += new System.EventHandler(this.btnRefundVoid_Click);
            // 
            // btnTransactionHistory
            // 
            this.btnTransactionHistory.FlatAppearance.BorderSize = 0;
            this.btnTransactionHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransactionHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTransactionHistory.ForeColor = System.Drawing.Color.White;
            this.btnTransactionHistory.Location = new System.Drawing.Point(18, 3);
            this.btnTransactionHistory.Name = "btnTransactionHistory";
            this.btnTransactionHistory.Size = new System.Drawing.Size(160, 23);
            this.btnTransactionHistory.TabIndex = 8;
            this.btnTransactionHistory.Text = "Transaction History";
            this.btnTransactionHistory.UseVisualStyleBackColor = true;
            this.btnTransactionHistory.Click += new System.EventHandler(this.btnTransactionHistory_Click);
            // 
            // btnAdministration
            // 
            this.btnAdministration.FlatAppearance.BorderSize = 0;
            this.btnAdministration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdministration.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnAdministration.ForeColor = System.Drawing.Color.White;
            this.btnAdministration.Location = new System.Drawing.Point(13, 391);
            this.btnAdministration.Name = "btnAdministration";
            this.btnAdministration.Size = new System.Drawing.Size(110, 28);
            this.btnAdministration.TabIndex = 5;
            this.btnAdministration.Text = "Administration";
            this.btnAdministration.UseVisualStyleBackColor = true;
            this.btnAdministration.Click += new System.EventHandler(this.btnAdministration_Click);
            // 
            // pnlAdministrationSubmenu
            // 
            this.pnlAdministrationSubmenu.Controls.Add(this.btnDatabaseBackup);
            this.pnlAdministrationSubmenu.Controls.Add(this.btnActivityLogs);
            this.pnlAdministrationSubmenu.Controls.Add(this.btnUserManagement);
            this.pnlAdministrationSubmenu.Location = new System.Drawing.Point(13, 425);
            this.pnlAdministrationSubmenu.Name = "pnlAdministrationSubmenu";
            this.pnlAdministrationSubmenu.Size = new System.Drawing.Size(181, 100);
            this.pnlAdministrationSubmenu.TabIndex = 6;
            this.pnlAdministrationSubmenu.Visible = false;
            // 
            // btnDatabaseBackup
            // 
            this.btnDatabaseBackup.FlatAppearance.BorderSize = 0;
            this.btnDatabaseBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDatabaseBackup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDatabaseBackup.ForeColor = System.Drawing.Color.White;
            this.btnDatabaseBackup.Location = new System.Drawing.Point(18, 61);
            this.btnDatabaseBackup.Name = "btnDatabaseBackup";
            this.btnDatabaseBackup.Size = new System.Drawing.Size(160, 23);
            this.btnDatabaseBackup.TabIndex = 13;
            this.btnDatabaseBackup.Text = "Database Backup";
            this.btnDatabaseBackup.UseVisualStyleBackColor = true;
            // 
            // btnActivityLogs
            // 
            this.btnActivityLogs.FlatAppearance.BorderSize = 0;
            this.btnActivityLogs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivityLogs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnActivityLogs.ForeColor = System.Drawing.Color.White;
            this.btnActivityLogs.Location = new System.Drawing.Point(18, 32);
            this.btnActivityLogs.Name = "btnActivityLogs";
            this.btnActivityLogs.Size = new System.Drawing.Size(160, 23);
            this.btnActivityLogs.TabIndex = 12;
            this.btnActivityLogs.Text = "Activity Logs";
            this.btnActivityLogs.UseVisualStyleBackColor = true;
            this.btnActivityLogs.Click += new System.EventHandler(this.btnActivityLogs_Click);
            // 
            // btnUserManagement
            // 
            this.btnUserManagement.FlatAppearance.BorderSize = 0;
            this.btnUserManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUserManagement.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUserManagement.ForeColor = System.Drawing.Color.White;
            this.btnUserManagement.Location = new System.Drawing.Point(18, 3);
            this.btnUserManagement.Name = "btnUserManagement";
            this.btnUserManagement.Size = new System.Drawing.Size(160, 23);
            this.btnUserManagement.TabIndex = 11;
            this.btnUserManagement.Text = "User Management";
            this.btnUserManagement.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.Transparent;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(44, 726);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(142, 34);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pcbLogo
            // 
            this.pcbLogo.BackColor = System.Drawing.Color.Transparent;
            this.pcbLogo.Image = ((System.Drawing.Image)(resources.GetObject("pcbLogo.Image")));
            this.pcbLogo.Location = new System.Drawing.Point(60, 36);
            this.pcbLogo.Name = "pcbLogo";
            this.pcbLogo.Size = new System.Drawing.Size(100, 100);
            this.pcbLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pcbLogo.TabIndex = 1;
            this.pcbLogo.TabStop = false;
            // 
            // pnlContent
            // 
            this.pnlContent.Location = new System.Drawing.Point(232, 1);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(749, 789);
            this.pnlContent.TabIndex = 2;
            // 
            // AdminMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(981, 789);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.panel1);
            this.Name = "AdminMainForm";
            this.Text = "AdminMainFormcs";
            this.panel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.pnlInventorySubmenu.ResumeLayout(false);
            this.pnlSalesSubmenu.ResumeLayout(false);
            this.pnlAdministrationSubmenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pcbLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.PictureBox pcbLogo;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnInventoryManagement;
        private System.Windows.Forms.Panel pnlInventorySubmenu;
        private System.Windows.Forms.Button btnOrders;
        private System.Windows.Forms.Button btnSupplier;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnStocks;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Button btnSalesManagement;
        private System.Windows.Forms.Panel pnlSalesSubmenu;
        private System.Windows.Forms.Button btnTransactionHistory;
        private System.Windows.Forms.Button btnReportAnalysis;
        private System.Windows.Forms.Button btnRefundVoid;
        private System.Windows.Forms.Button btnAdministration;
        private System.Windows.Forms.Panel pnlAdministrationSubmenu;
        private System.Windows.Forms.Button btnDatabaseBackup;
        private System.Windows.Forms.Button btnActivityLogs;
        private System.Windows.Forms.Button btnUserManagement;
    }
}