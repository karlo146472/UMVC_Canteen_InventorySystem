namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    partial class ClerkMainForm
    {
        private System.ComponentModel.IContainer components = null;
        private UMVC_Canteen_InventorySystem.Utilities.RoundedCorners roundedCorners;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.FlowLayoutPanel flpBrandText;
        private System.Windows.Forms.Label lblSystemName;
        private System.Windows.Forms.Label lblSystemDescription;
        private System.Windows.Forms.Label lblWorkspace;
        private System.Windows.Forms.FlowLayoutPanel flpNavigation;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnStockLevels;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Panel pnlClerkProfile;
        private System.Windows.Forms.PictureBox picUserIcon;
        private System.Windows.Forms.Label lblClerkName;
        private System.Windows.Forms.Label lblClerkRole;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClerkMainForm));
            this.roundedCorners = new UMVC_Canteen_InventorySystem.Utilities.RoundedCorners(this.components);
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.flpBrandText = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSystemName = new System.Windows.Forms.Label();
            this.lblSystemDescription = new System.Windows.Forms.Label();
            this.lblWorkspace = new System.Windows.Forms.Label();
            this.flpNavigation = new System.Windows.Forms.FlowLayoutPanel();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnStockLevels = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.pnlClerkProfile = new System.Windows.Forms.Panel();
            this.picUserIcon = new System.Windows.Forms.PictureBox();
            this.lblClerkName = new System.Windows.Forms.Label();
            this.lblClerkRole = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.flpBrandText.SuspendLayout();
            this.flpNavigation.SuspendLayout();
            this.pnlClerkProfile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).BeginInit();
            this.SuspendLayout();
            //
            // pnlSidebar
            //
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Controls.Add(this.flpBrandText);
            this.pnlSidebar.Controls.Add(this.lblWorkspace);
            this.pnlSidebar.Controls.Add(this.flpNavigation);
            this.pnlSidebar.Controls.Add(this.pnlClerkProfile);
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(16);
            this.pnlSidebar.Size = new System.Drawing.Size(225, 960);
            this.pnlSidebar.Name = "pnlSidebar";
            //
            // pnlLogo
            //
            this.pnlLogo.Controls.Add(this.picLogo);
            this.pnlLogo.BackColor = System.Drawing.Color.FromArgb(239, 227, 125);
            this.pnlLogo.Location = new System.Drawing.Point(16, 28);
            this.pnlLogo.Size = new System.Drawing.Size(44, 51);
            this.pnlLogo.Name = "pnlLogo";
            //
            // picLogo
            //
            this.picLogo.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminBrand;
            this.picLogo.Location = new System.Drawing.Point(10, 13);
            this.picLogo.Size = new System.Drawing.Size(24, 24);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            this.picLogo.Name = "picLogo";
            //
            // flpBrandText
            //
            this.flpBrandText.AutoSize = true;
            this.flpBrandText.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpBrandText.Controls.Add(this.lblSystemName);
            this.flpBrandText.Controls.Add(this.lblSystemDescription);
            this.flpBrandText.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpBrandText.Location = new System.Drawing.Point(69, 32);
            this.flpBrandText.Name = "flpBrandText";
            this.flpBrandText.WrapContents = false;
            //
            // lblSystemName
            //
            this.lblSystemName.AutoSize = true;
            this.lblSystemName.Font = new System.Drawing.Font("Poppins", 15F, System.Drawing.FontStyle.Bold);
            this.lblSystemName.ForeColor = System.Drawing.Color.FromArgb(253, 249, 242);
            this.lblSystemName.Margin = System.Windows.Forms.Padding.Empty;
            this.lblSystemName.Text = "UMVC";
            this.lblSystemName.UseCompatibleTextRendering = true;
            this.lblSystemName.Name = "lblSystemName";
            //
            // lblSystemDescription
            //
            this.lblSystemDescription.AutoSize = true;
            this.lblSystemDescription.Font = new System.Drawing.Font("Poppins", 8.5F);
            this.lblSystemDescription.ForeColor = System.Drawing.Color.FromArgb(201, 191, 179);
            this.lblSystemDescription.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this.lblSystemDescription.Text = "Canteen Management";
            this.lblSystemDescription.UseCompatibleTextRendering = true;
            this.lblSystemDescription.Name = "lblSystemDescription";
            //
            // lblWorkspace
            //
            this.lblWorkspace.AutoSize = true;
            this.lblWorkspace.Font = new System.Drawing.Font("Poppins SemiBold", 8F);
            this.lblWorkspace.ForeColor = System.Drawing.Color.FromArgb(201, 191, 179);
            this.lblWorkspace.Location = new System.Drawing.Point(26, 116);
            this.lblWorkspace.Text = "WORKSPACE";
            this.lblWorkspace.UseCompatibleTextRendering = true;
            this.lblWorkspace.Name = "lblWorkspace";
            //
            // flpNavigation
            //
            this.flpNavigation.Controls.Add(this.btnInventory);
            this.flpNavigation.Controls.Add(this.btnStockLevels);
            this.flpNavigation.Controls.Add(this.btnReports);
            this.flpNavigation.AutoScroll = false;
            this.flpNavigation.BackColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.flpNavigation.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpNavigation.Location = new System.Drawing.Point(16, 145);
            this.flpNavigation.Size = new System.Drawing.Size(193, 150);
            this.flpNavigation.WrapContents = false;
            this.flpNavigation.Name = "flpNavigation";
            //
            // btnInventory
            //
            this.btnInventory.BackColor = System.Drawing.Color.FromArgb(255, 216, 95);
            this.btnInventory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInventory.FlatAppearance.BorderSize = 0;
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font = new System.Drawing.Font("Poppins Medium", 10F);
            this.btnInventory.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.btnInventory.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminInventory;
            this.btnInventory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventory.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnInventory.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnInventory.Size = new System.Drawing.Size(193, 42);
            this.btnInventory.TabIndex = 0;
            this.btnInventory.Text = "   Inventory";
            this.btnInventory.AccessibleName = "Inventory";
            this.btnInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventory.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnInventory.UseCompatibleTextRendering = true;
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Click += new System.EventHandler(this.btnInventory_Click);
            //
            // btnStockLevels
            //
            this.btnStockLevels.BackColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.btnStockLevels.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStockLevels.FlatAppearance.BorderSize = 0;
            this.btnStockLevels.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockLevels.Font = new System.Drawing.Font("Poppins Medium", 10F);
            this.btnStockLevels.ForeColor = System.Drawing.Color.FromArgb(253, 249, 242);
            this.btnStockLevels.Image = ((System.Drawing.Image)(resources.GetObject("btnStockLevels.Image")));
            this.btnStockLevels.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStockLevels.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnStockLevels.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnStockLevels.Size = new System.Drawing.Size(193, 42);
            this.btnStockLevels.TabIndex = 1;
            this.btnStockLevels.Text = "   Stock Levels";
            this.btnStockLevels.AccessibleName = "Stock Levels";
            this.btnStockLevels.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStockLevels.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnStockLevels.UseCompatibleTextRendering = true;
            this.btnStockLevels.UseVisualStyleBackColor = false;
            this.btnStockLevels.Name = "btnStockLevels";
            this.btnStockLevels.Click += new System.EventHandler(this.btnStockLevels_Click);
            //
            // btnReports
            //
            this.btnReports.BackColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.btnReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReports.FlatAppearance.BorderSize = 0;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Poppins Medium", 10F);
            this.btnReports.ForeColor = System.Drawing.Color.FromArgb(253, 249, 242);
            this.btnReports.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminReports;
            this.btnReports.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.btnReports.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnReports.Size = new System.Drawing.Size(193, 42);
            this.btnReports.TabIndex = 2;
            this.btnReports.Text = "   Reports";
            this.btnReports.AccessibleName = "Reports";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnReports.UseCompatibleTextRendering = true;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Name = "btnReports";
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            //
            // pnlClerkProfile
            //
            this.pnlClerkProfile.Controls.Add(this.picUserIcon);
            this.pnlClerkProfile.Controls.Add(this.lblClerkName);
            this.pnlClerkProfile.Controls.Add(this.lblClerkRole);
            this.pnlClerkProfile.BackColor = System.Drawing.Color.FromArgb(57, 50, 45);
            this.pnlClerkProfile.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlClerkProfile.Size = new System.Drawing.Size(193, 55);
            this.pnlClerkProfile.Name = "pnlClerkProfile";
            this.pnlClerkProfile.Click += new System.EventHandler(this.ClerkProfile_Click);
            this.pnlClerkProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            //
            // picUserIcon
            //
            this.picUserIcon.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.AdminProfile;
            this.picUserIcon.Location = new System.Drawing.Point(10, 18);
            this.picUserIcon.Size = new System.Drawing.Size(19, 19);
            this.picUserIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picUserIcon.TabStop = false;
            this.picUserIcon.Name = "picUserIcon";
            this.picUserIcon.Click += new System.EventHandler(this.ClerkProfile_Click);
            //
            // lblClerkName
            //
            this.lblClerkName.AutoSize = true;
            this.lblClerkName.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.lblClerkName.ForeColor = System.Drawing.Color.FromArgb(253, 249, 242);
            this.lblClerkName.Location = new System.Drawing.Point(38, 10);
            this.lblClerkName.Text = "Inventory Clerk";
            this.lblClerkName.UseCompatibleTextRendering = true;
            this.lblClerkName.Name = "lblClerkName";
            this.lblClerkName.Click += new System.EventHandler(this.ClerkProfile_Click);
            //
            // lblClerkRole
            //
            this.lblClerkRole.AutoSize = true;
            this.lblClerkRole.Font = new System.Drawing.Font("Poppins", 8.5F);
            this.lblClerkRole.ForeColor = System.Drawing.Color.FromArgb(201, 191, 179);
            this.lblClerkRole.Location = new System.Drawing.Point(38, 31);
            this.lblClerkRole.Text = "Clerk";
            this.lblClerkRole.UseCompatibleTextRendering = true;
            this.lblClerkRole.Name = "lblClerkRole";
            this.lblClerkRole.Click += new System.EventHandler(this.ClerkProfile_Click);
            //
            // pnlContent
            //
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Size = new System.Drawing.Size(1215, 960);
            this.pnlContent.Name = "pnlContent";
            //
            // ClerkMainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.ClientSize = new System.Drawing.Size(1440, 960);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Poppins", 10F);
            this.MinimumSize = new System.Drawing.Size(810, 480);
            this.Name = "ClerkMainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UMVC Canteen Management";
            this.roundedCorners.SetCornerRadius(this.pnlLogo, 22);
            this.roundedCorners.SetCornerRadius(this.btnInventory, 10);
            this.roundedCorners.SetCornerRadius(this.btnStockLevels, 10);
            this.roundedCorners.SetCornerRadius(this.btnReports, 10);
            this.roundedCorners.SetCornerRadius(this.pnlClerkProfile, 10);
            this.flpBrandText.ResumeLayout(false);
            this.flpBrandText.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.flpNavigation.ResumeLayout(false);
            this.pnlClerkProfile.ResumeLayout(false);
            this.pnlClerkProfile.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUserIcon)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
