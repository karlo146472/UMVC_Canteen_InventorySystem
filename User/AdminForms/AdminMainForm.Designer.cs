namespace UMVC_Canteen_InventorySystem.Forms
{
    partial class AdminMainForm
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
            this.brandTile = new System.Windows.Forms.Panel();
            this.brandLogo = new System.Windows.Forms.PictureBox();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnPointOfSale = new System.Windows.Forms.Button();
            this.btnInventoryManagement = new System.Windows.Forms.Button();
            this.btnSupplier = new System.Windows.Forms.Button();
            this.btnSalesManagement = new System.Windows.Forms.Button();
            this.btnReportAnalysis = new System.Windows.Forms.Button();
            this.btnAdministration = new System.Windows.Forms.Button();
            this.pnlProfile = new System.Windows.Forms.Panel();
            this.profileMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.backupMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.activityMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.picProfileIcon = new System.Windows.Forms.PictureBox();
            this.lblProfileName = new System.Windows.Forms.Label();
            this.lblProfileRole = new System.Windows.Forms.Label();
            this.btnProfileDropdown = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.sidebar = new System.Windows.Forms.Panel();
            this.brandName = new System.Windows.Forms.Label();
            this.brandSubtitle = new System.Windows.Forms.Label();
            this.workspaceTitle = new System.Windows.Forms.Label();
            this.navigation = new System.Windows.Forms.FlowLayoutPanel();
            this.roundedCorners = new UMVC_Canteen_InventorySystem.Utilities.RoundedCorners(this.components);
            this.brandTile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.brandLogo)).BeginInit();
            this.pnlProfile.SuspendLayout();
            this.profileMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfileIcon)).BeginInit();
            this.sidebar.SuspendLayout();
            this.navigation.SuspendLayout();
            this.SuspendLayout();
            // 
            // brandTile
            // 
            this.brandTile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(227)))), ((int)(((byte)(125)))));
            this.brandTile.Controls.Add(this.brandLogo);
            this.roundedCorners.SetCornerRadius(this.brandTile, 21);
            this.brandTile.Location = new System.Drawing.Point(20, 35);
            this.brandTile.Margin = new System.Windows.Forms.Padding(4);
            this.brandTile.Name = "brandTile";
            this.brandTile.Size = new System.Drawing.Size(55, 64);
            this.brandTile.TabIndex = 0;
            // 
            // brandLogo
            // 
            this.brandLogo.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminBrand;
            this.brandLogo.Location = new System.Drawing.Point(12, 18);
            this.brandLogo.Margin = new System.Windows.Forms.Padding(4);
            this.brandLogo.Name = "brandLogo";
            this.brandLogo.Size = new System.Drawing.Size(30, 28);
            this.brandLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.brandLogo.TabIndex = 0;
            this.brandLogo.TabStop = false;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.roundedCorners.SetCornerRadius(this.btnDashboard, 9);
            this.btnDashboard.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.btnDashboard.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminDashboard;
            this.btnDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.Location = new System.Drawing.Point(0, 0);
            this.btnDashboard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(242, 52);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "  Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnPointOfSale
            // 
            this.btnPointOfSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.roundedCorners.SetCornerRadius(this.btnPointOfSale, 9);
            this.btnPointOfSale.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnPointOfSale.FlatAppearance.BorderSize = 0;
            this.btnPointOfSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPointOfSale.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.btnPointOfSale.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.btnPointOfSale.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminPointOfSale;
            this.btnPointOfSale.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPointOfSale.Location = new System.Drawing.Point(0, 58);
            this.btnPointOfSale.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnPointOfSale.Name = "btnPointOfSale";
            this.btnPointOfSale.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnPointOfSale.Size = new System.Drawing.Size(242, 52);
            this.btnPointOfSale.TabIndex = 1;
            this.btnPointOfSale.Text = "  Point of Sale";
            this.btnPointOfSale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPointOfSale.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPointOfSale.UseVisualStyleBackColor = false;
            this.btnPointOfSale.Click += new System.EventHandler(this.btnPointOfSale_Click);
            // 
            // btnInventoryManagement
            // 
            this.btnInventoryManagement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.roundedCorners.SetCornerRadius(this.btnInventoryManagement, 9);
            this.btnInventoryManagement.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnInventoryManagement.FlatAppearance.BorderSize = 0;
            this.btnInventoryManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventoryManagement.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.btnInventoryManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.btnInventoryManagement.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminInventory;
            this.btnInventoryManagement.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventoryManagement.Location = new System.Drawing.Point(0, 116);
            this.btnInventoryManagement.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnInventoryManagement.Name = "btnInventoryManagement";
            this.btnInventoryManagement.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnInventoryManagement.Size = new System.Drawing.Size(242, 52);
            this.btnInventoryManagement.TabIndex = 2;
            this.btnInventoryManagement.Text = "  Inventory";
            this.btnInventoryManagement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventoryManagement.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnInventoryManagement.UseVisualStyleBackColor = false;
            this.btnInventoryManagement.Click += new System.EventHandler(this.btnInventoryManagement_Click);
            // 
            // btnSupplier
            // 
            this.btnSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.roundedCorners.SetCornerRadius(this.btnSupplier, 9);
            this.btnSupplier.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnSupplier.FlatAppearance.BorderSize = 0;
            this.btnSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupplier.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.btnSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.btnSupplier.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminSuppliers;
            this.btnSupplier.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSupplier.Location = new System.Drawing.Point(0, 174);
            this.btnSupplier.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnSupplier.Name = "btnSupplier";
            this.btnSupplier.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnSupplier.Size = new System.Drawing.Size(242, 52);
            this.btnSupplier.TabIndex = 4;
            this.btnSupplier.Text = "  Suppliers";
            this.btnSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSupplier.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSupplier.UseVisualStyleBackColor = false;
            this.btnSupplier.Click += new System.EventHandler(this.btnSupplier_Click);
            // 
            // btnSalesManagement
            // 
            this.btnSalesManagement.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.roundedCorners.SetCornerRadius(this.btnSalesManagement, 9);
            this.btnSalesManagement.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnSalesManagement.FlatAppearance.BorderSize = 0;
            this.btnSalesManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalesManagement.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.btnSalesManagement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.btnSalesManagement.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminTransactions;
            this.btnSalesManagement.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalesManagement.Location = new System.Drawing.Point(0, 232);
            this.btnSalesManagement.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnSalesManagement.Name = "btnSalesManagement";
            this.btnSalesManagement.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnSalesManagement.Size = new System.Drawing.Size(242, 52);
            this.btnSalesManagement.TabIndex = 5;
            this.btnSalesManagement.Text = "  Transactions";
            this.btnSalesManagement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalesManagement.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSalesManagement.UseVisualStyleBackColor = false;
            this.btnSalesManagement.Click += new System.EventHandler(this.btnSalesManagement_Click);
            // 
            // btnReportAnalysis
            // 
            this.btnReportAnalysis.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.roundedCorners.SetCornerRadius(this.btnReportAnalysis, 9);
            this.btnReportAnalysis.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnReportAnalysis.FlatAppearance.BorderSize = 0;
            this.btnReportAnalysis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportAnalysis.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.btnReportAnalysis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.btnReportAnalysis.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminReports;
            this.btnReportAnalysis.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReportAnalysis.Location = new System.Drawing.Point(0, 290);
            this.btnReportAnalysis.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnReportAnalysis.Name = "btnReportAnalysis";
            this.btnReportAnalysis.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnReportAnalysis.Size = new System.Drawing.Size(242, 52);
            this.btnReportAnalysis.TabIndex = 7;
            this.btnReportAnalysis.Text = "  Reports";
            this.btnReportAnalysis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReportAnalysis.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnReportAnalysis.UseVisualStyleBackColor = false;
            this.btnReportAnalysis.Click += new System.EventHandler(this.btnReportAnalysis_Click);
            // 
            // btnAdministration
            // 
            this.btnAdministration.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.roundedCorners.SetCornerRadius(this.btnAdministration, 9);
            this.btnAdministration.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnAdministration.FlatAppearance.BorderSize = 0;
            this.btnAdministration.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdministration.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.btnAdministration.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.btnAdministration.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminUsers;
            this.btnAdministration.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdministration.Location = new System.Drawing.Point(0, 348);
            this.btnAdministration.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this.btnAdministration.Name = "btnAdministration";
            this.btnAdministration.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnAdministration.Size = new System.Drawing.Size(242, 52);
            this.btnAdministration.TabIndex = 8;
            this.btnAdministration.Text = "  Users";
            this.btnAdministration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAdministration.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAdministration.UseVisualStyleBackColor = false;
            this.btnAdministration.Click += new System.EventHandler(this.btnAdministration_Click);
            // 
            // pnlProfile
            // 
            this.pnlProfile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProfile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(50)))), ((int)(((byte)(45)))));
            this.pnlProfile.ContextMenuStrip = this.profileMenu;
            this.pnlProfile.Controls.Add(this.picProfileIcon);
            this.pnlProfile.Controls.Add(this.lblProfileName);
            this.pnlProfile.Controls.Add(this.lblProfileRole);
            this.pnlProfile.Controls.Add(this.btnProfileDropdown);
            this.roundedCorners.SetCornerRadius(this.pnlProfile, 10);
            this.pnlProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pnlProfile.Location = new System.Drawing.Point(20, 966);
            this.pnlProfile.Name = "pnlProfile";
            this.pnlProfile.Size = new System.Drawing.Size(242, 69);
            this.pnlProfile.TabIndex = 5;
            this.pnlProfile.Click += new System.EventHandler(this.OpenProfileMenu);
            // 
            // profileMenu
            // 
            this.profileMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.profileMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.profileMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.profileMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.profileMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.backupMenuItem,
            this.activityMenuItem,
            this.logoutMenuItem});
            this.profileMenu.Name = "profileMenu";
            this.profileMenu.ShowImageMargin = false;
            this.profileMenu.Size = new System.Drawing.Size(167, 70);
            // 
            // backupMenuItem
            // 
            this.backupMenuItem.Enabled = false;
            this.backupMenuItem.Name = "backupMenuItem";
            this.backupMenuItem.Size = new System.Drawing.Size(166, 22);
            this.backupMenuItem.Text = "Database backup";
            // 
            // activityMenuItem
            // 
            this.activityMenuItem.Name = "activityMenuItem";
            this.activityMenuItem.Size = new System.Drawing.Size(166, 22);
            this.activityMenuItem.Text = "Activity logs";
            this.activityMenuItem.Click += new System.EventHandler(this.btnActivityLogs_Click);
            // 
            // logoutMenuItem
            // 
            this.logoutMenuItem.Name = "logoutMenuItem";
            this.logoutMenuItem.Size = new System.Drawing.Size(166, 22);
            this.logoutMenuItem.Text = "Log out";
            this.logoutMenuItem.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // picProfileIcon
            // 
            this.picProfileIcon.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminProfile;
            this.picProfileIcon.Location = new System.Drawing.Point(12, 22);
            this.picProfileIcon.Name = "picProfileIcon";
            this.picProfileIcon.Size = new System.Drawing.Size(24, 24);
            this.picProfileIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProfileIcon.TabIndex = 0;
            this.picProfileIcon.TabStop = false;
            this.picProfileIcon.Click += new System.EventHandler(this.OpenProfileMenu);
            // 
            // lblProfileName
            // 
            this.lblProfileName.AutoEllipsis = true;
            this.lblProfileName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblProfileName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.lblProfileName.Location = new System.Drawing.Point(48, 12);
            this.lblProfileName.Name = "lblProfileName";
            this.lblProfileName.Size = new System.Drawing.Size(145, 24);
            this.lblProfileName.TabIndex = 1;
            this.lblProfileName.Text = "admin";
            this.lblProfileName.UseCompatibleTextRendering = true;
            this.lblProfileName.Click += new System.EventHandler(this.OpenProfileMenu);
            // 
            // lblProfileRole
            // 
            this.lblProfileRole.AutoEllipsis = true;
            this.lblProfileRole.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F);
            this.lblProfileRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(191)))), ((int)(((byte)(179)))));
            this.lblProfileRole.Location = new System.Drawing.Point(48, 39);
            this.lblProfileRole.Name = "lblProfileRole";
            this.lblProfileRole.Size = new System.Drawing.Size(145, 24);
            this.lblProfileRole.TabIndex = 2;
            this.lblProfileRole.Text = "Admin / Manager";
            this.lblProfileRole.UseCompatibleTextRendering = true;
            this.lblProfileRole.Click += new System.EventHandler(this.OpenProfileMenu);
            // 
            // btnProfileDropdown
            // 
            this.btnProfileDropdown.AccessibleName = "Admin / Manager account menu";
            this.btnProfileDropdown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProfileDropdown.BackColor = System.Drawing.Color.Transparent;
            this.btnProfileDropdown.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProfileDropdown.FlatAppearance.BorderSize = 0;
            this.btnProfileDropdown.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.btnProfileDropdown.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(65)))), ((int)(((byte)(57)))));
            this.btnProfileDropdown.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProfileDropdown.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnProfileDropdown.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.btnProfileDropdown.Location = new System.Drawing.Point(196, 18);
            this.btnProfileDropdown.Name = "btnProfileDropdown";
            this.btnProfileDropdown.Size = new System.Drawing.Size(35, 32);
            this.btnProfileDropdown.TabIndex = 5;
            this.btnProfileDropdown.Text = "▾";
            this.btnProfileDropdown.UseVisualStyleBackColor = false;
            this.btnProfileDropdown.Click += new System.EventHandler(this.OpenProfileMenu);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(282, 0);
            this.pnlContent.Margin = new System.Windows.Forms.Padding(4);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1518, 1055);
            this.pnlContent.TabIndex = 0;
            this.pnlContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlContent_Paint);
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.sidebar.Controls.Add(this.brandTile);
            this.sidebar.Controls.Add(this.brandName);
            this.sidebar.Controls.Add(this.brandSubtitle);
            this.sidebar.Controls.Add(this.workspaceTitle);
            this.sidebar.Controls.Add(this.navigation);
            this.sidebar.Controls.Add(this.pnlProfile);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Margin = new System.Windows.Forms.Padding(4);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(282, 1055);
            this.sidebar.TabIndex = 1;
            // 
            // brandName
            // 
            this.brandName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.brandName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.brandName.Location = new System.Drawing.Point(88, 35);
            this.brandName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.brandName.Name = "brandName";
            this.brandName.Size = new System.Drawing.Size(180, 32);
            this.brandName.TabIndex = 1;
            this.brandName.Text = "UMVC";
            this.brandName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // brandSubtitle
            // 
            this.brandSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.brandSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(191)))), ((int)(((byte)(180)))));
            this.brandSubtitle.Location = new System.Drawing.Point(88, 68);
            this.brandSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.brandSubtitle.Name = "brandSubtitle";
            this.brandSubtitle.Size = new System.Drawing.Size(188, 22);
            this.brandSubtitle.TabIndex = 2;
            this.brandSubtitle.Text = "Canteen Management";
            this.brandSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // workspaceTitle
            // 
            this.workspaceTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.workspaceTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(191)))), ((int)(((byte)(180)))));
            this.workspaceTitle.Location = new System.Drawing.Point(32, 128);
            this.workspaceTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.workspaceTitle.Name = "workspaceTitle";
            this.workspaceTitle.Size = new System.Drawing.Size(200, 48);
            this.workspaceTitle.TabIndex = 3;
            this.workspaceTitle.Text = "WORKSPACE";
            this.workspaceTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // navigation
            // 
            this.navigation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.navigation.AutoScroll = true;
            this.navigation.Controls.Add(this.btnDashboard);
            this.navigation.Controls.Add(this.btnPointOfSale);
            this.navigation.Controls.Add(this.btnInventoryManagement);
            this.navigation.Controls.Add(this.btnSupplier);
            this.navigation.Controls.Add(this.btnSalesManagement);
            this.navigation.Controls.Add(this.btnReportAnalysis);
            this.navigation.Controls.Add(this.btnAdministration);
            this.navigation.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.navigation.Location = new System.Drawing.Point(20, 181);
            this.navigation.Margin = new System.Windows.Forms.Padding(4);
            this.navigation.Name = "navigation";
            this.navigation.Size = new System.Drawing.Size(262, 738);
            this.navigation.TabIndex = 4;
            this.navigation.WrapContents = false;
            // 
            // AdminMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1800, 1055);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.sidebar);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1008, 775);
            this.Name = "AdminMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UMVC Canteen · Administration";
            this.brandTile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.brandLogo)).EndInit();
            this.pnlProfile.ResumeLayout(false);
            this.profileMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picProfileIcon)).EndInit();
            this.sidebar.ResumeLayout(false);
            this.navigation.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Panel brandTile;
        private System.Windows.Forms.PictureBox brandLogo;
        private System.Windows.Forms.Label brandName;
        private System.Windows.Forms.Label brandSubtitle;
        private System.Windows.Forms.Label workspaceTitle;
        private System.Windows.Forms.FlowLayoutPanel navigation;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnPointOfSale;
        private System.Windows.Forms.Button btnInventoryManagement;
        private System.Windows.Forms.Button btnSupplier;
        private System.Windows.Forms.Button btnSalesManagement;
        private System.Windows.Forms.Button btnReportAnalysis;
        private System.Windows.Forms.Button btnAdministration;
        private System.Windows.Forms.Panel pnlProfile;
        private System.Windows.Forms.PictureBox picProfileIcon;
        private System.Windows.Forms.Label lblProfileName;
        private System.Windows.Forms.Label lblProfileRole;
        private System.Windows.Forms.Button btnProfileDropdown;
        private System.Windows.Forms.ContextMenuStrip profileMenu;
        private System.Windows.Forms.ToolStripMenuItem backupMenuItem;
        private System.Windows.Forms.ToolStripMenuItem activityMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutMenuItem;
    }
}
