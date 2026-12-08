namespace UMVC_Canteen_InventorySystem.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.sidebar = new System.Windows.Forms.Panel();
            this.brandTile = new System.Windows.Forms.Panel();
            this.brandLogo = new System.Windows.Forms.PictureBox();
            this.brandName = new System.Windows.Forms.Label();
            this.brandSubtitle = new System.Windows.Forms.Label();
            this.workspaceTitle = new System.Windows.Forms.Label();
            this.navigation = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPOS = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.profileButton = new System.Windows.Forms.Button();
            this.profileMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.logoutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.sidebar.SuspendLayout();
            this.brandTile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.brandLogo)).BeginInit();
            this.navigation.SuspendLayout();
            this.profileMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.sidebar.Controls.Add(this.brandTile);
            this.sidebar.Controls.Add(this.brandName);
            this.sidebar.Controls.Add(this.brandSubtitle);
            this.sidebar.Controls.Add(this.workspaceTitle);
            this.sidebar.Controls.Add(this.navigation);
            this.sidebar.Controls.Add(this.profileButton);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(226, 844);
            this.sidebar.TabIndex = 0;
            // 
            // brandTile
            // 
            this.brandTile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(227)))), ((int)(((byte)(125)))));
            this.brandTile.Controls.Add(this.brandLogo);
            this.brandTile.Location = new System.Drawing.Point(16, 28);
            this.brandTile.Name = "brandTile";
            this.brandTile.Size = new System.Drawing.Size(44, 51);
            this.brandTile.TabIndex = 0;
            // 
            // brandLogo
            // 
            this.brandLogo.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminBrand;
            this.brandLogo.Location = new System.Drawing.Point(10, 14);
            this.brandLogo.Name = "brandLogo";
            this.brandLogo.Size = new System.Drawing.Size(24, 22);
            this.brandLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.brandLogo.TabIndex = 0;
            this.brandLogo.TabStop = false;
            // 
            // brandName
            // 
            this.brandName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.brandName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.brandName.Location = new System.Drawing.Point(70, 28);
            this.brandName.Name = "brandName";
            this.brandName.Size = new System.Drawing.Size(144, 26);
            this.brandName.TabIndex = 1;
            this.brandName.Text = "UMVC";
            this.brandName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // brandSubtitle
            // 
            this.brandSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.brandSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(191)))), ((int)(((byte)(180)))));
            this.brandSubtitle.Location = new System.Drawing.Point(70, 54);
            this.brandSubtitle.Name = "brandSubtitle";
            this.brandSubtitle.Size = new System.Drawing.Size(150, 18);
            this.brandSubtitle.TabIndex = 2;
            this.brandSubtitle.Text = "Canteen Management";
            this.brandSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // workspaceTitle
            // 
            this.workspaceTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.workspaceTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(191)))), ((int)(((byte)(180)))));
            this.workspaceTitle.Location = new System.Drawing.Point(26, 102);
            this.workspaceTitle.Name = "workspaceTitle";
            this.workspaceTitle.Size = new System.Drawing.Size(160, 38);
            this.workspaceTitle.TabIndex = 3;
            this.workspaceTitle.Text = "WORKSPACE";
            this.workspaceTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // navigation
            // 
            this.navigation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.navigation.AutoScroll = true;
            this.navigation.Controls.Add(this.btnPOS);
            this.navigation.Controls.Add(this.btnInventory);
            this.navigation.Controls.Add(this.btnHistory);
            this.navigation.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.navigation.Location = new System.Drawing.Point(16, 145);
            this.navigation.Name = "navigation";
            this.navigation.Size = new System.Drawing.Size(210, 590);
            this.navigation.TabIndex = 4;
            this.navigation.WrapContents = false;
            // 
            // btnPOS
            // 
            this.btnPOS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.btnPOS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPOS.FlatAppearance.BorderSize = 0;
            this.btnPOS.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPOS.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.btnPOS.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.btnPOS.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminPointOfSale;
            this.btnPOS.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPOS.Location = new System.Drawing.Point(0, 0);
            this.btnPOS.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnPOS.Name = "btnPOS";
            this.btnPOS.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnPOS.Size = new System.Drawing.Size(194, 42);
            this.btnPOS.TabIndex = 0;
            this.btnPOS.Text = "  Point of Sale";
            this.btnPOS.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPOS.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPOS.UseVisualStyleBackColor = false;
            this.btnPOS.Click += new System.EventHandler(this.btnPOS_Click);
            // 
            // btnInventory
            // 
            this.btnInventory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.btnInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInventory.FlatAppearance.BorderSize = 0;
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.btnInventory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.btnInventory.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminInventory;
            this.btnInventory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventory.Location = new System.Drawing.Point(0, 47);
            this.btnInventory.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnInventory.Size = new System.Drawing.Size(194, 42);
            this.btnInventory.TabIndex = 1;
            this.btnInventory.Text = "  Inventory";
            this.btnInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventory.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.btnHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistory.FlatAppearance.BorderSize = 0;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Font = new System.Drawing.Font("Segoe UI", 10.25F);
            this.btnHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.btnHistory.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminTransactions;
            this.btnHistory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHistory.Location = new System.Drawing.Point(0, 94);
            this.btnHistory.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnHistory.Size = new System.Drawing.Size(194, 42);
            this.btnHistory.TabIndex = 2;
            this.btnHistory.Text = "  Transactions";
            this.btnHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHistory.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnHistory.UseVisualStyleBackColor = false;
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // profileButton
            // 
            this.profileButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.profileButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(49)))), ((int)(((byte)(45)))));
            this.profileButton.ContextMenuStrip = this.profileMenu;
            this.profileButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.profileButton.FlatAppearance.BorderSize = 0;
            this.profileButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.profileButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.profileButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(191)))), ((int)(((byte)(180)))));
            this.profileButton.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminProfile;
            this.profileButton.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.profileButton.Location = new System.Drawing.Point(16, 764);
            this.profileButton.Name = "profileButton";
            this.profileButton.Padding = new System.Windows.Forms.Padding(12, 0, 10, 0);
            this.profileButton.Size = new System.Drawing.Size(194, 56);
            this.profileButton.TabIndex = 5;
            this.profileButton.Text = "  Cashier";
            this.profileButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.profileButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.profileButton.UseVisualStyleBackColor = false;
            this.profileButton.Click += new System.EventHandler(this.OpenProfileMenu);
            // 
            // profileMenu
            // 
            this.profileMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.logoutMenuItem});
            this.profileMenu.Name = "profileMenu";
            this.profileMenu.ShowImageMargin = false;
            this.profileMenu.Size = new System.Drawing.Size(88, 26);
            // 
            // logoutMenuItem
            // 
            this.logoutMenuItem.Name = "logoutMenuItem";
            this.logoutMenuItem.Size = new System.Drawing.Size(87, 22);
            this.logoutMenuItem.Text = "Logout";
            this.logoutMenuItem.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(226, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1214, 844);
            this.pnlContent.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1440, 844);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.sidebar);
            this.MinimumSize = new System.Drawing.Size(810, 629);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UMVC Canteen · Cashier";
            this.sidebar.ResumeLayout(false);
            this.brandTile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.brandLogo)).EndInit();
            this.navigation.ResumeLayout(false);
            this.profileMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.Panel brandTile;
        private System.Windows.Forms.PictureBox brandLogo;
        private System.Windows.Forms.Label brandName;
        private System.Windows.Forms.Label brandSubtitle;
        private System.Windows.Forms.Label workspaceTitle;
        private System.Windows.Forms.FlowLayoutPanel navigation;
        private System.Windows.Forms.Button btnPOS;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button profileButton;
        private System.Windows.Forms.ContextMenuStrip profileMenu;
        private System.Windows.Forms.ToolStripMenuItem logoutMenuItem;
        private System.Windows.Forms.Panel pnlContent;
    }
}
