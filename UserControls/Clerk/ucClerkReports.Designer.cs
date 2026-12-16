namespace UMVC_Canteen_InventorySystem.UserControls.Clerk
{
    partial class ucClerkReports
    {
        private System.ComponentModel.IContainer components;
        private UMVC_Canteen_InventorySystem.Utilities.RoundedCorners roundedCorners;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.FlowLayoutPanel flpBreadcrumb;
        private System.Windows.Forms.Label lblBreadcrumbHome;
        private System.Windows.Forms.Label lblBreadcrumbSeparator;
        private System.Windows.Forms.Label lblBreadcrumbCurrent;
        private System.Windows.Forms.Panel pnlHeaderDivider;
        private System.Windows.Forms.Panel pnlReportsContent;
        private System.Windows.Forms.TableLayoutPanel tlpSections;
        private System.Windows.Forms.Panel pnlPageHeading;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageDescription;
        private System.Windows.Forms.Button btnGenerateReport;
        private System.Windows.Forms.TableLayoutPanel tlpReportSummary;
        private System.Windows.Forms.Panel pnlActiveProducts;
        private System.Windows.Forms.Panel pnlActiveProductsSurface;
        private System.Windows.Forms.Label lblActiveProductsTitle;
        private System.Windows.Forms.Label lblActiveProductsValue;
        private System.Windows.Forms.Panel pnlUnitsOnHand;
        private System.Windows.Forms.Panel pnlUnitsOnHandSurface;
        private System.Windows.Forms.Label lblUnitsOnHandTitle;
        private System.Windows.Forms.Label lblUnitsOnHandValue;
        private System.Windows.Forms.Panel pnlCriticalStock;
        private System.Windows.Forms.Panel pnlCriticalStockSurface;
        private System.Windows.Forms.Label lblCriticalStockTitle;
        private System.Windows.Forms.Label lblCriticalStockValue;
        private System.Windows.Forms.Panel pnlTotalStockValue;
        private System.Windows.Forms.Panel pnlTotalStockValueSurface;
        private System.Windows.Forms.Label lblTotalStockValueTitle;
        private System.Windows.Forms.Label lblTotalStockValue;
        private System.Windows.Forms.Panel pnlReportSettings;
        private System.Windows.Forms.Panel pnlSettingsSurface;
        private System.Windows.Forms.Label lblReportSettings;
        private System.Windows.Forms.TableLayoutPanel tlpReportSettings;
        private System.Windows.Forms.Label lblReportType;
        private System.Windows.Forms.Panel pnlReportTypeBorder;
        private System.Windows.Forms.Panel pnlReportTypeInput;
        private global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox cmbReportType;
        private System.Windows.Forms.Label lblSnapshotDate;
        private System.Windows.Forms.Panel pnlSnapshotDateBorder;
        private System.Windows.Forms.Panel pnlSnapshotDateInput;
        private System.Windows.Forms.DateTimePicker dtpSnapshotDate;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Panel pnlCategoryBorder;
        private System.Windows.Forms.Panel pnlCategoryInput;
        private global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox cmbCategory;
        private System.Windows.Forms.Panel pnlReportPreviewHeader;
        private System.Windows.Forms.Label lblReportPreview;
        private System.Windows.Forms.Button btnDownloadCSV;
        private System.Windows.Forms.Panel pnlReportTable;
        private System.Windows.Forms.DataGridView dgvInventoryReport;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCriticalStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rowStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle productStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle priceStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.components = new System.ComponentModel.Container();
            this.roundedCorners = new UMVC_Canteen_InventorySystem.Utilities.RoundedCorners(this.components);
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.flpBreadcrumb = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBreadcrumbHome = new System.Windows.Forms.Label();
            this.lblBreadcrumbSeparator = new System.Windows.Forms.Label();
            this.lblBreadcrumbCurrent = new System.Windows.Forms.Label();
            this.pnlHeaderDivider = new System.Windows.Forms.Panel();
            this.pnlReportsContent = new System.Windows.Forms.Panel();
            this.tlpSections = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPageHeading = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageDescription = new System.Windows.Forms.Label();
            this.btnGenerateReport = new System.Windows.Forms.Button();
            this.tlpReportSummary = new System.Windows.Forms.TableLayoutPanel();
            this.pnlActiveProducts = new System.Windows.Forms.Panel();
            this.pnlActiveProductsSurface = new System.Windows.Forms.Panel();
            this.lblActiveProductsTitle = new System.Windows.Forms.Label();
            this.lblActiveProductsValue = new System.Windows.Forms.Label();
            this.pnlUnitsOnHand = new System.Windows.Forms.Panel();
            this.pnlUnitsOnHandSurface = new System.Windows.Forms.Panel();
            this.lblUnitsOnHandTitle = new System.Windows.Forms.Label();
            this.lblUnitsOnHandValue = new System.Windows.Forms.Label();
            this.pnlCriticalStock = new System.Windows.Forms.Panel();
            this.pnlCriticalStockSurface = new System.Windows.Forms.Panel();
            this.lblCriticalStockTitle = new System.Windows.Forms.Label();
            this.lblCriticalStockValue = new System.Windows.Forms.Label();
            this.pnlTotalStockValue = new System.Windows.Forms.Panel();
            this.pnlTotalStockValueSurface = new System.Windows.Forms.Panel();
            this.lblTotalStockValueTitle = new System.Windows.Forms.Label();
            this.lblTotalStockValue = new System.Windows.Forms.Label();
            this.pnlReportSettings = new System.Windows.Forms.Panel();
            this.pnlSettingsSurface = new System.Windows.Forms.Panel();
            this.lblReportSettings = new System.Windows.Forms.Label();
            this.tlpReportSettings = new System.Windows.Forms.TableLayoutPanel();
            this.lblReportType = new System.Windows.Forms.Label();
            this.pnlReportTypeBorder = new System.Windows.Forms.Panel();
            this.pnlReportTypeInput = new System.Windows.Forms.Panel();
            this.cmbReportType = new global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox();
            this.lblSnapshotDate = new System.Windows.Forms.Label();
            this.pnlSnapshotDateBorder = new System.Windows.Forms.Panel();
            this.pnlSnapshotDateInput = new System.Windows.Forms.Panel();
            this.dtpSnapshotDate = new System.Windows.Forms.DateTimePicker();
            this.lblCategory = new System.Windows.Forms.Label();
            this.pnlCategoryBorder = new System.Windows.Forms.Panel();
            this.pnlCategoryInput = new System.Windows.Forms.Panel();
            this.cmbCategory = new global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox();
            this.pnlReportPreviewHeader = new System.Windows.Forms.Panel();
            this.lblReportPreview = new System.Windows.Forms.Label();
            this.btnDownloadCSV = new System.Windows.Forms.Button();
            this.pnlReportTable = new System.Windows.Forms.Panel();
            this.dgvInventoryReport = new UMVC_Canteen_InventorySystem.Utilities.CanteenDataGridView();
            this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCriticalStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnitCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHeader.SuspendLayout();
            this.flpBreadcrumb.SuspendLayout();
            this.pnlHeaderDivider.SuspendLayout();
            this.pnlReportsContent.SuspendLayout();
            this.tlpSections.SuspendLayout();
            this.pnlPageHeading.SuspendLayout();
            this.tlpReportSummary.SuspendLayout();
            this.pnlActiveProducts.SuspendLayout();
            this.pnlActiveProductsSurface.SuspendLayout();
            this.pnlUnitsOnHand.SuspendLayout();
            this.pnlUnitsOnHandSurface.SuspendLayout();
            this.pnlCriticalStock.SuspendLayout();
            this.pnlCriticalStockSurface.SuspendLayout();
            this.pnlTotalStockValue.SuspendLayout();
            this.pnlTotalStockValueSurface.SuspendLayout();
            this.pnlReportSettings.SuspendLayout();
            this.pnlSettingsSurface.SuspendLayout();
            this.tlpReportSettings.SuspendLayout();
            this.pnlReportTypeBorder.SuspendLayout();
            this.pnlReportTypeInput.SuspendLayout();
            this.pnlSnapshotDateBorder.SuspendLayout();
            this.pnlSnapshotDateInput.SuspendLayout();
            this.pnlCategoryBorder.SuspendLayout();
            this.pnlCategoryInput.SuspendLayout();
            this.pnlReportPreviewHeader.SuspendLayout();
            this.pnlReportTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryReport)).BeginInit();
            this.SuspendLayout();
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.Padding = new System.Windows.Forms.Padding(9, 0, 1, 0);
            headerStyle.BackColor = System.Drawing.Color.FromArgb(239, 236, 230);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            headerStyle.Font = new System.Drawing.Font("Poppins Medium", 9F);
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(239, 236, 230);
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            rowStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            rowStyle.Padding = new System.Windows.Forms.Padding(9, 0, 1, 0);
            rowStyle.BackColor = System.Drawing.Color.White;
            rowStyle.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            rowStyle.Font = new System.Drawing.Font("Poppins", 10F);
            rowStyle.SelectionBackColor = System.Drawing.Color.FromArgb(255, 242, 207);
            rowStyle.SelectionForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            productStyle.Font = new System.Drawing.Font("Poppins", 10F);
            priceStyle.Format = "C2";
            priceStyle.FormatProvider = UMVC_Canteen_InventorySystem.Utilities.Peso.Culture;
            //
            // pnlHeader
            //
            this.pnlHeader.Controls.Add(this.flpBreadcrumb);
            this.pnlHeader.Controls.Add(this.pnlHeaderDivider);
            this.pnlHeader.Size = new System.Drawing.Size(1215, 72);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(28);
            this.pnlHeader.Name = "pnlHeader";
            //
            // flpBreadcrumb
            //
            this.flpBreadcrumb.Controls.Add(this.lblBreadcrumbHome);
            this.flpBreadcrumb.Controls.Add(this.lblBreadcrumbSeparator);
            this.flpBreadcrumb.Controls.Add(this.lblBreadcrumbCurrent);
            this.flpBreadcrumb.AutoSize = true;
            this.flpBreadcrumb.Location = new System.Drawing.Point(28, 25);
            this.flpBreadcrumb.WrapContents = false;
            this.flpBreadcrumb.Name = "flpBreadcrumb";
            //
            // lblBreadcrumbHome
            //
            this.lblBreadcrumbHome.AutoSize = true;
            this.lblBreadcrumbHome.Location = new System.Drawing.Point(0, 0);
            this.lblBreadcrumbHome.Font = new System.Drawing.Font("Poppins", 10F);
            this.lblBreadcrumbHome.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblBreadcrumbHome.Text = "UMVC Canteen";
            this.lblBreadcrumbHome.UseCompatibleTextRendering = true;
            this.lblBreadcrumbHome.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.lblBreadcrumbHome.Name = "lblBreadcrumbHome";
            //
            // lblBreadcrumbSeparator
            //
            this.lblBreadcrumbSeparator.AutoSize = true;
            this.lblBreadcrumbSeparator.Location = new System.Drawing.Point(0, 0);
            this.lblBreadcrumbSeparator.Font = new System.Drawing.Font("Poppins", 10F);
            this.lblBreadcrumbSeparator.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblBreadcrumbSeparator.Text = "/";
            this.lblBreadcrumbSeparator.UseCompatibleTextRendering = true;
            this.lblBreadcrumbSeparator.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.lblBreadcrumbSeparator.Name = "lblBreadcrumbSeparator";
            //
            // lblBreadcrumbCurrent
            //
            this.lblBreadcrumbCurrent.AutoSize = true;
            this.lblBreadcrumbCurrent.Location = new System.Drawing.Point(0, 0);
            this.lblBreadcrumbCurrent.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.lblBreadcrumbCurrent.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.lblBreadcrumbCurrent.Text = "Reports";
            this.lblBreadcrumbCurrent.UseCompatibleTextRendering = true;
            this.lblBreadcrumbCurrent.Name = "lblBreadcrumbCurrent";
            //
            // pnlHeaderDivider
            //
            this.pnlHeaderDivider.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlHeaderDivider.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlHeaderDivider.Location = new System.Drawing.Point(0, 71);
            this.pnlHeaderDivider.Size = new System.Drawing.Size(1215, 1);
            this.pnlHeaderDivider.Name = "pnlHeaderDivider";
            //
            // pnlReportsContent
            //
            this.pnlReportsContent.Controls.Add(this.tlpSections);
            this.pnlReportsContent.AutoScroll = true;
            this.pnlReportsContent.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlReportsContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportsContent.Padding = new System.Windows.Forms.Padding(28);
            this.pnlReportsContent.Size = new System.Drawing.Size(1215, 888);
            this.pnlReportsContent.Name = "pnlReportsContent";
            //
            // tlpSections
            //
            this.tlpSections.ColumnCount = 1;
            this.tlpSections.RowCount = 9;
            this.tlpSections.Size = new System.Drawing.Size(1159, 752);
            this.tlpSections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSections.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSections.Name = "tlpSections";
            this.tlpSections.Controls.Add(this.pnlPageHeading, 0, 0);
            this.tlpSections.Controls.Add(this.pnlReportSettings, 0, 2);
            this.tlpSections.Controls.Add(this.pnlReportPreviewHeader, 0, 4);
            this.tlpSections.Controls.Add(this.tlpReportSummary, 0, 6);
            this.tlpSections.Controls.Add(this.pnlReportTable, 0, 8);
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 19F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 148F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSections.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            //
            // pnlPageHeading
            //
            this.pnlPageHeading.Controls.Add(this.lblPageTitle);
            this.pnlPageHeading.Controls.Add(this.lblPageDescription);
            this.pnlPageHeading.Controls.Add(this.btnGenerateReport);
            this.pnlPageHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPageHeading.Size = new System.Drawing.Size(1159, 68);
            this.pnlPageHeading.Margin = new System.Windows.Forms.Padding(0);
            this.pnlPageHeading.Name = "pnlPageHeading";
            //
            // lblPageTitle
            //
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Font = new System.Drawing.Font("Poppins", 26F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.lblPageTitle.Text = "Generate inventory reports";
            this.lblPageTitle.UseCompatibleTextRendering = true;
            this.lblPageTitle.Name = "lblPageTitle";
            //
            // lblPageDescription
            //
            this.lblPageDescription.AutoSize = true;
            this.lblPageDescription.Location = new System.Drawing.Point(0, 46);
            this.lblPageDescription.Font = new System.Drawing.Font("Poppins", 10F);
            this.lblPageDescription.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblPageDescription.Text = "Create a stock snapshot and export quantities, stock values, and low-stock items.";
            this.lblPageDescription.UseCompatibleTextRendering = true;
            this.lblPageDescription.Name = "lblPageDescription";
            //
            // btnGenerateReport
            //
            this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnGenerateReport.BackColor = System.Drawing.Color.FromArgb(255, 216, 95);
            this.btnGenerateReport.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.btnGenerateReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerateReport.FlatAppearance.BorderSize = 0;
            this.btnGenerateReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerateReport.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.btnGenerateReport.Location = new System.Drawing.Point(1009, 13);
            this.btnGenerateReport.Size = new System.Drawing.Size(150, 42);
            this.btnGenerateReport.Text = "Generate report";
            this.btnGenerateReport.UseCompatibleTextRendering = true;
            this.btnGenerateReport.UseVisualStyleBackColor = false;
            this.btnGenerateReport.Name = "btnGenerateReport";
            //
            // tlpReportSummary
            //
            this.tlpReportSummary.ColumnCount = 4;
            this.tlpReportSummary.RowCount = 1;
            this.tlpReportSummary.Size = new System.Drawing.Size(1159, 92);
            this.tlpReportSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpReportSummary.Margin = new System.Windows.Forms.Padding(0);
            this.tlpReportSummary.Name = "tlpReportSummary";
            this.tlpReportSummary.Controls.Add(this.pnlActiveProducts, 0, 0);
            this.tlpReportSummary.Controls.Add(this.pnlUnitsOnHand, 1, 0);
            this.tlpReportSummary.Controls.Add(this.pnlCriticalStock, 2, 0);
            this.tlpReportSummary.Controls.Add(this.pnlTotalStockValue, 3, 0);
            this.tlpReportSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tlpReportSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpReportSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpReportSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpReportSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            //
            // pnlActiveProducts
            //
            this.pnlActiveProducts.Controls.Add(this.pnlActiveProductsSurface);
            this.pnlActiveProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActiveProducts.Size = new System.Drawing.Size(275, 92);
            this.pnlActiveProducts.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            this.pnlActiveProducts.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlActiveProducts.Padding = new System.Windows.Forms.Padding(1);
            this.pnlActiveProducts.Name = "pnlActiveProducts";
            //
            // pnlActiveProductsSurface
            //
            this.pnlActiveProductsSurface.Controls.Add(this.lblActiveProductsTitle);
            this.pnlActiveProductsSurface.Controls.Add(this.lblActiveProductsValue);
            this.pnlActiveProductsSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActiveProductsSurface.Size = new System.Drawing.Size(273, 90);
            this.pnlActiveProductsSurface.Margin = new System.Windows.Forms.Padding(0);
            this.pnlActiveProductsSurface.BackColor = System.Drawing.Color.White;
            this.pnlActiveProductsSurface.Padding = new System.Windows.Forms.Padding(16);
            this.pnlActiveProductsSurface.Name = "pnlActiveProductsSurface";
            //
            // lblActiveProductsTitle
            //
            this.lblActiveProductsTitle.AutoSize = false;
            this.lblActiveProductsTitle.Location = new System.Drawing.Point(13, 14);
            this.lblActiveProductsTitle.Font = new System.Drawing.Font("Poppins Medium", 10F);
            this.lblActiveProductsTitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblActiveProductsTitle.Text = "Active products";
            this.lblActiveProductsTitle.UseCompatibleTextRendering = true;
            this.lblActiveProductsTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblActiveProductsTitle.Size = new System.Drawing.Size(247, 34);
            this.lblActiveProductsTitle.Name = "lblActiveProductsTitle";
            //
            // lblActiveProductsValue
            //
            this.lblActiveProductsValue.AutoSize = true;
            this.lblActiveProductsValue.Location = new System.Drawing.Point(13, 46);
            this.lblActiveProductsValue.Font = new System.Drawing.Font("Poppins", 20F, System.Drawing.FontStyle.Bold);
            this.lblActiveProductsValue.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.lblActiveProductsValue.Text = "6";
            this.lblActiveProductsValue.UseCompatibleTextRendering = true;
            this.lblActiveProductsValue.Name = "lblActiveProductsValue";
            //
            // pnlUnitsOnHand
            //
            this.pnlUnitsOnHand.Controls.Add(this.pnlUnitsOnHandSurface);
            this.pnlUnitsOnHand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUnitsOnHand.Size = new System.Drawing.Size(275, 92);
            this.pnlUnitsOnHand.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.pnlUnitsOnHand.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlUnitsOnHand.Padding = new System.Windows.Forms.Padding(1);
            this.pnlUnitsOnHand.Name = "pnlUnitsOnHand";
            //
            // pnlUnitsOnHandSurface
            //
            this.pnlUnitsOnHandSurface.Controls.Add(this.lblUnitsOnHandTitle);
            this.pnlUnitsOnHandSurface.Controls.Add(this.lblUnitsOnHandValue);
            this.pnlUnitsOnHandSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUnitsOnHandSurface.Size = new System.Drawing.Size(273, 90);
            this.pnlUnitsOnHandSurface.Margin = new System.Windows.Forms.Padding(0);
            this.pnlUnitsOnHandSurface.BackColor = System.Drawing.Color.White;
            this.pnlUnitsOnHandSurface.Padding = new System.Windows.Forms.Padding(16);
            this.pnlUnitsOnHandSurface.Name = "pnlUnitsOnHandSurface";
            //
            // lblUnitsOnHandTitle
            //
            this.lblUnitsOnHandTitle.AutoSize = false;
            this.lblUnitsOnHandTitle.Location = new System.Drawing.Point(13, 14);
            this.lblUnitsOnHandTitle.Font = new System.Drawing.Font("Poppins Medium", 10F);
            this.lblUnitsOnHandTitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblUnitsOnHandTitle.Text = "Units on hand";
            this.lblUnitsOnHandTitle.UseCompatibleTextRendering = true;
            this.lblUnitsOnHandTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblUnitsOnHandTitle.Size = new System.Drawing.Size(247, 34);
            this.lblUnitsOnHandTitle.Name = "lblUnitsOnHandTitle";
            //
            // lblUnitsOnHandValue
            //
            this.lblUnitsOnHandValue.AutoSize = true;
            this.lblUnitsOnHandValue.Location = new System.Drawing.Point(13, 46);
            this.lblUnitsOnHandValue.Font = new System.Drawing.Font("Poppins", 20F, System.Drawing.FontStyle.Bold);
            this.lblUnitsOnHandValue.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.lblUnitsOnHandValue.Text = "125";
            this.lblUnitsOnHandValue.UseCompatibleTextRendering = true;
            this.lblUnitsOnHandValue.Name = "lblUnitsOnHandValue";
            //
            // pnlCriticalStock
            //
            this.pnlCriticalStock.Controls.Add(this.pnlCriticalStockSurface);
            this.pnlCriticalStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCriticalStock.Size = new System.Drawing.Size(275, 92);
            this.pnlCriticalStock.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.pnlCriticalStock.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlCriticalStock.Padding = new System.Windows.Forms.Padding(1);
            this.pnlCriticalStock.Name = "pnlCriticalStock";
            //
            // pnlCriticalStockSurface
            //
            this.pnlCriticalStockSurface.Controls.Add(this.lblCriticalStockTitle);
            this.pnlCriticalStockSurface.Controls.Add(this.lblCriticalStockValue);
            this.pnlCriticalStockSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCriticalStockSurface.Size = new System.Drawing.Size(273, 90);
            this.pnlCriticalStockSurface.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCriticalStockSurface.BackColor = System.Drawing.Color.FromArgb(255, 242, 207);
            this.pnlCriticalStockSurface.Padding = new System.Windows.Forms.Padding(16);
            this.pnlCriticalStockSurface.Name = "pnlCriticalStockSurface";
            //
            // lblCriticalStockTitle
            //
            this.lblCriticalStockTitle.AutoSize = false;
            this.lblCriticalStockTitle.Location = new System.Drawing.Point(13, 14);
            this.lblCriticalStockTitle.Font = new System.Drawing.Font("Poppins Medium", 10F);
            this.lblCriticalStockTitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblCriticalStockTitle.Text = "At or below critical";
            this.lblCriticalStockTitle.UseCompatibleTextRendering = true;
            this.lblCriticalStockTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblCriticalStockTitle.Size = new System.Drawing.Size(247, 34);
            this.lblCriticalStockTitle.Name = "lblCriticalStockTitle";
            //
            // lblCriticalStockValue
            //
            this.lblCriticalStockValue.AutoSize = true;
            this.lblCriticalStockValue.Location = new System.Drawing.Point(13, 46);
            this.lblCriticalStockValue.Font = new System.Drawing.Font("Poppins", 20F, System.Drawing.FontStyle.Bold);
            this.lblCriticalStockValue.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.lblCriticalStockValue.Text = "1";
            this.lblCriticalStockValue.UseCompatibleTextRendering = true;
            this.lblCriticalStockValue.Name = "lblCriticalStockValue";
            //
            // pnlTotalStockValue
            //
            this.pnlTotalStockValue.Controls.Add(this.pnlTotalStockValueSurface);
            this.pnlTotalStockValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalStockValue.Size = new System.Drawing.Size(275, 92);
            this.pnlTotalStockValue.Margin = new System.Windows.Forms.Padding(7, 0, 0, 0);
            this.pnlTotalStockValue.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlTotalStockValue.Padding = new System.Windows.Forms.Padding(1);
            this.pnlTotalStockValue.Name = "pnlTotalStockValue";
            //
            // pnlTotalStockValueSurface
            //
            this.pnlTotalStockValueSurface.Controls.Add(this.lblTotalStockValueTitle);
            this.pnlTotalStockValueSurface.Controls.Add(this.lblTotalStockValue);
            this.pnlTotalStockValueSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTotalStockValueSurface.Size = new System.Drawing.Size(273, 90);
            this.pnlTotalStockValueSurface.Margin = new System.Windows.Forms.Padding(0);
            this.pnlTotalStockValueSurface.BackColor = System.Drawing.Color.White;
            this.pnlTotalStockValueSurface.Padding = new System.Windows.Forms.Padding(16);
            this.pnlTotalStockValueSurface.Name = "pnlTotalStockValueSurface";
            //
            // lblTotalStockValueTitle
            //
            this.lblTotalStockValueTitle.AutoSize = false;
            this.lblTotalStockValueTitle.Location = new System.Drawing.Point(13, 14);
            this.lblTotalStockValueTitle.Font = new System.Drawing.Font("Poppins Medium", 10F);
            this.lblTotalStockValueTitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblTotalStockValueTitle.Text = "Total stock value";
            this.lblTotalStockValueTitle.UseCompatibleTextRendering = true;
            this.lblTotalStockValueTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblTotalStockValueTitle.Size = new System.Drawing.Size(247, 34);
            this.lblTotalStockValueTitle.Name = "lblTotalStockValueTitle";
            //
            // lblTotalStockValue
            //
            this.lblTotalStockValue.AutoSize = true;
            this.lblTotalStockValue.Location = new System.Drawing.Point(13, 46);
            this.lblTotalStockValue.Font = new System.Drawing.Font("Poppins", 20F, System.Drawing.FontStyle.Bold);
            this.lblTotalStockValue.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.lblTotalStockValue.Text = "₱2,406.00";
            this.lblTotalStockValue.UseCompatibleTextRendering = true;
            this.lblTotalStockValue.Name = "lblTotalStockValue";
            //
            // pnlReportSettings
            //
            this.pnlReportSettings.Controls.Add(this.pnlSettingsSurface);
            this.pnlReportSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportSettings.Size = new System.Drawing.Size(1159, 148);
            this.pnlReportSettings.Margin = new System.Windows.Forms.Padding(0);
            this.pnlReportSettings.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlReportSettings.Padding = new System.Windows.Forms.Padding(1);
            this.pnlReportSettings.Name = "pnlReportSettings";
            //
            // pnlSettingsSurface
            //
            this.pnlSettingsSurface.Controls.Add(this.tlpReportSettings);
            this.pnlSettingsSurface.Controls.Add(this.lblReportSettings);
            this.pnlSettingsSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSettingsSurface.Size = new System.Drawing.Size(1157, 146);
            this.pnlSettingsSurface.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSettingsSurface.BackColor = System.Drawing.Color.White;
            this.pnlSettingsSurface.Padding = new System.Windows.Forms.Padding(20);
            this.pnlSettingsSurface.Name = "pnlSettingsSurface";
            //
            // lblReportSettings
            //
            this.lblReportSettings.AutoSize = false;
            this.lblReportSettings.Location = new System.Drawing.Point(0, 0);
            this.lblReportSettings.Font = new System.Drawing.Font("Poppins SemiBold", 14F);
            this.lblReportSettings.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.lblReportSettings.Text = "Report settings";
            this.lblReportSettings.UseCompatibleTextRendering = true;
            this.lblReportSettings.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReportSettings.Size = new System.Drawing.Size(1117, 38);
            this.lblReportSettings.Name = "lblReportSettings";
            //
            // tlpReportSettings
            //
            this.tlpReportSettings.ColumnCount = 3;
            this.tlpReportSettings.RowCount = 2;
            this.tlpReportSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpReportSettings.Size = new System.Drawing.Size(1117, 68);
            this.tlpReportSettings.Margin = new System.Windows.Forms.Padding(0);
            this.tlpReportSettings.BackColor = System.Drawing.Color.White;
            this.tlpReportSettings.Name = "tlpReportSettings";
            this.tlpReportSettings.Controls.Add(this.lblReportType, 0, 0);
            this.tlpReportSettings.Controls.Add(this.pnlReportTypeBorder, 0, 1);
            this.tlpReportSettings.Controls.Add(this.lblSnapshotDate, 1, 0);
            this.tlpReportSettings.Controls.Add(this.pnlSnapshotDateBorder, 1, 1);
            this.tlpReportSettings.Controls.Add(this.lblCategory, 2, 0);
            this.tlpReportSettings.Controls.Add(this.pnlCategoryBorder, 2, 1);
            this.tlpReportSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpReportSettings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpReportSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tlpReportSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tlpReportSettings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            //
            // lblReportType
            //
            this.lblReportType.AutoSize = false;
            this.lblReportType.Location = new System.Drawing.Point(0, 0);
            this.lblReportType.Font = new System.Drawing.Font("Poppins Medium", 9F);
            this.lblReportType.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.lblReportType.Text = "Report type";
            this.lblReportType.UseCompatibleTextRendering = true;
            this.lblReportType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReportType.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.lblReportType.Name = "lblReportType";
            //
            // pnlReportTypeBorder
            //
            this.pnlReportTypeBorder.Controls.Add(this.pnlReportTypeInput);
            this.pnlReportTypeBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportTypeBorder.Size = new System.Drawing.Size(365, 44);
            this.pnlReportTypeBorder.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlReportTypeBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlReportTypeBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlReportTypeBorder.Name = "pnlReportTypeBorder";
            //
            // pnlReportTypeInput
            //
            this.pnlReportTypeInput.Controls.Add(this.cmbReportType);
            this.pnlReportTypeInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportTypeInput.Size = new System.Drawing.Size(363, 42);
            this.pnlReportTypeInput.Margin = new System.Windows.Forms.Padding(0);
            this.pnlReportTypeInput.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlReportTypeInput.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlReportTypeInput.Name = "pnlReportTypeInput";
            //
            // cmbReportType
            //
            this.cmbReportType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbReportType.AccessibleName = "Report type";
            this.cmbReportType.Font = new System.Drawing.Font("Poppins", 10F);
            this.cmbReportType.TabIndex = 0;
            this.cmbReportType.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.cmbReportType.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.cmbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReportType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbReportType.Name = "cmbReportType";
            this.cmbReportType.Items.AddRange(new object[] { "Stock snapshot", "Low-stock report", "Out-of-stock report", "Stock valuation report" });
            //
            // lblSnapshotDate
            //
            this.lblSnapshotDate.AutoSize = false;
            this.lblSnapshotDate.Location = new System.Drawing.Point(0, 0);
            this.lblSnapshotDate.Font = new System.Drawing.Font("Poppins Medium", 9F);
            this.lblSnapshotDate.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.lblSnapshotDate.Text = "Snapshot date";
            this.lblSnapshotDate.UseCompatibleTextRendering = true;
            this.lblSnapshotDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSnapshotDate.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblSnapshotDate.Name = "lblSnapshotDate";
            //
            // pnlSnapshotDateBorder
            //
            this.pnlSnapshotDateBorder.Controls.Add(this.pnlSnapshotDateInput);
            this.pnlSnapshotDateBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSnapshotDateBorder.Size = new System.Drawing.Size(365, 44);
            this.pnlSnapshotDateBorder.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.pnlSnapshotDateBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlSnapshotDateBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlSnapshotDateBorder.Name = "pnlSnapshotDateBorder";
            //
            // pnlSnapshotDateInput
            //
            this.pnlSnapshotDateInput.Controls.Add(this.dtpSnapshotDate);
            this.pnlSnapshotDateInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSnapshotDateInput.Size = new System.Drawing.Size(363, 42);
            this.pnlSnapshotDateInput.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSnapshotDateInput.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlSnapshotDateInput.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlSnapshotDateInput.Name = "pnlSnapshotDateInput";
            //
            // dtpSnapshotDate
            //
            this.dtpSnapshotDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpSnapshotDate.AccessibleName = "Snapshot date";
            this.dtpSnapshotDate.Font = new System.Drawing.Font("Poppins", 10F);
            this.dtpSnapshotDate.TabIndex = 0;
            this.dtpSnapshotDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSnapshotDate.CustomFormat = "dd MMM yyyy";
            this.dtpSnapshotDate.Value = new System.DateTime(2026, 12, 5);
            this.dtpSnapshotDate.ShowUpDown = false;
            this.dtpSnapshotDate.ShowCheckBox = false;
            this.dtpSnapshotDate.Name = "dtpSnapshotDate";
            //
            // lblCategory
            //
            this.lblCategory.AutoSize = false;
            this.lblCategory.Location = new System.Drawing.Point(0, 0);
            this.lblCategory.Font = new System.Drawing.Font("Poppins Medium", 9F);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.lblCategory.Text = "Category";
            this.lblCategory.UseCompatibleTextRendering = true;
            this.lblCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCategory.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCategory.Name = "lblCategory";
            //
            // pnlCategoryBorder
            //
            this.pnlCategoryBorder.Controls.Add(this.pnlCategoryInput);
            this.pnlCategoryBorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCategoryBorder.Size = new System.Drawing.Size(365, 44);
            this.pnlCategoryBorder.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlCategoryBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlCategoryBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlCategoryBorder.Name = "pnlCategoryBorder";
            //
            // pnlCategoryInput
            //
            this.pnlCategoryInput.Controls.Add(this.cmbCategory);
            this.pnlCategoryInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCategoryInput.Size = new System.Drawing.Size(363, 42);
            this.pnlCategoryInput.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCategoryInput.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlCategoryInput.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.pnlCategoryInput.Name = "pnlCategoryInput";
            //
            // cmbCategory
            //
            this.cmbCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCategory.AccessibleName = "Category";
            this.cmbCategory.Font = new System.Drawing.Font("Poppins", 10F);
            this.cmbCategory.TabIndex = 0;
            this.cmbCategory.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Items.AddRange(new object[] { "All categories", "Beverages", "Snacks", "Bakery", "Essentials", "Meals" });
            //
            // pnlReportPreviewHeader
            //
            this.pnlReportPreviewHeader.Controls.Add(this.lblReportPreview);
            this.pnlReportPreviewHeader.Controls.Add(this.btnDownloadCSV);
            this.pnlReportPreviewHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportPreviewHeader.Size = new System.Drawing.Size(1159, 48);
            this.pnlReportPreviewHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlReportPreviewHeader.Name = "pnlReportPreviewHeader";
            //
            // lblReportPreview
            //
            this.lblReportPreview.AutoSize = true;
            this.lblReportPreview.Location = new System.Drawing.Point(0, 10);
            this.lblReportPreview.Font = new System.Drawing.Font("Poppins SemiBold", 14F);
            this.lblReportPreview.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.lblReportPreview.Text = "Report preview";
            this.lblReportPreview.UseCompatibleTextRendering = true;
            this.lblReportPreview.Name = "lblReportPreview";
            //
            // btnDownloadCSV
            //
            this.btnDownloadCSV.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnDownloadCSV.BackColor = System.Drawing.Color.White;
            this.btnDownloadCSV.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.btnDownloadCSV.Size = new System.Drawing.Size(120, 42);
            this.btnDownloadCSV.Location = new System.Drawing.Point(1039, 0);
            this.btnDownloadCSV.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.btnDownloadCSV.Text = "Download CSV";
            this.btnDownloadCSV.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDownloadCSV.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDownloadCSV.FlatAppearance.BorderSize = 1;
            this.btnDownloadCSV.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.btnDownloadCSV.UseCompatibleTextRendering = true;
            this.btnDownloadCSV.UseVisualStyleBackColor = false;
            this.btnDownloadCSV.Name = "btnDownloadCSV";
            //
            // pnlReportTable
            //
            this.pnlReportTable.Controls.Add(this.dgvInventoryReport);
            this.pnlReportTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportTable.Size = new System.Drawing.Size(1159, 325);
            this.pnlReportTable.Margin = new System.Windows.Forms.Padding(0);
            this.pnlReportTable.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlReportTable.Padding = new System.Windows.Forms.Padding(1);
            this.pnlReportTable.Name = "pnlReportTable";
            //
            // dgvInventoryReport
            //
            this.dgvInventoryReport.AllowUserToAddRows = false;
            this.dgvInventoryReport.AllowUserToDeleteRows = false;
            this.dgvInventoryReport.AllowUserToResizeColumns = false;
            this.dgvInventoryReport.AllowUserToResizeRows = false;
            this.dgvInventoryReport.AutoGenerateColumns = false;
            this.dgvInventoryReport.EnableHeadersVisualStyles = false;
            this.dgvInventoryReport.MultiSelect = false;
            this.dgvInventoryReport.RowHeadersVisible = false;
            this.dgvInventoryReport.AccessibleName = "Inventory report preview";
            this.dgvInventoryReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInventoryReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvInventoryReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvInventoryReport.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvInventoryReport.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvInventoryReport.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvInventoryReport.ColumnHeadersHeight = 35;
            this.dgvInventoryReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvInventoryReport.DefaultCellStyle = rowStyle;
            this.dgvInventoryReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInventoryReport.GridColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.dgvInventoryReport.ReadOnly = true;
            this.dgvInventoryReport.RowTemplate.Height = 48;
            this.dgvInventoryReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventoryReport.Size = new System.Drawing.Size(1157, 323);
            this.dgvInventoryReport.Name = "dgvInventoryReport";
            this.dgvInventoryReport.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colProductName, this.colProductCode, this.colBarcode, this.colCategory, this.colStockQuantity, this.colCriticalStock, this.colUnitCost, this.colStockValue, this.colStatus });
            this.dgvInventoryReport.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvInventoryReport_CellFormatting);
            this.dgvInventoryReport.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvInventoryReport_CellPainting);
            //
            // colProductName
            //
            this.colProductName.HeaderText = "Product";
            this.colProductName.FillWeight = 20F;
            this.colProductName.MinimumWidth = 100;
            this.colProductName.ReadOnly = true;
            this.colProductName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colProductName.DefaultCellStyle = productStyle;
            this.colProductName.Name = "colProductName";
            //
            // colProductCode
            //
            this.colProductCode.HeaderText = "SKU";
            this.colBarcode.Name = "colBarcode";
            this.colBarcode.HeaderText = "Barcode";
            this.colBarcode.FillWeight = 14F;
            this.colBarcode.MinimumWidth = 95;
            this.colBarcode.ReadOnly = true;
            this.colProductCode.FillWeight = 11F;
            this.colProductCode.MinimumWidth = 65;
            this.colProductCode.ReadOnly = true;
            this.colProductCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colProductCode.Name = "colProductCode";
            //
            // colCategory
            //
            this.colCategory.HeaderText = "Category";
            this.colCategory.FillWeight = 14F;
            this.colCategory.MinimumWidth = 78;
            this.colCategory.ReadOnly = true;
            this.colCategory.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCategory.Name = "colCategory";
            //
            // colStockQuantity
            //
            this.colStockQuantity.HeaderText = "On hand";
            this.colStockQuantity.FillWeight = 10F;
            this.colStockQuantity.MinimumWidth = 64;
            this.colStockQuantity.ReadOnly = true;
            this.colStockQuantity.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStockQuantity.Name = "colStockQuantity";
            //
            // colCriticalStock
            //
            this.colCriticalStock.HeaderText = "Auto level";
            this.colCriticalStock.FillWeight = 12F;
            this.colCriticalStock.MinimumWidth = 82;
            this.colCriticalStock.ReadOnly = true;
            this.colCriticalStock.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colCriticalStock.Name = "colCriticalStock";
            //
            // colUnitCost
            //
            this.colUnitCost.HeaderText = "Unit cost";
            this.colUnitCost.FillWeight = 10F;
            this.colUnitCost.MinimumWidth = 75;
            this.colUnitCost.ReadOnly = true;
            this.colUnitCost.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colUnitCost.DefaultCellStyle = priceStyle;
            this.colUnitCost.Name = "colUnitCost";
            //
            // colStockValue
            //
            this.colStockValue.HeaderText = "Stock value";
            this.colStockValue.FillWeight = 12F;
            this.colStockValue.MinimumWidth = 92;
            this.colStockValue.ReadOnly = true;
            this.colStockValue.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStockValue.DefaultCellStyle = priceStyle;
            this.colStockValue.Name = "colStockValue";
            //
            // colStatus
            //
            this.colStatus.HeaderText = "Status";
            this.colStatus.FillWeight = 11F;
            this.colStatus.MinimumWidth = 94;
            this.colStatus.ReadOnly = true;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colStatus.Name = "colStatus";
            this.btnGenerateReport.Click += new System.EventHandler(this.btnGenerateReport_Click);
            this.btnDownloadCSV.Click += new System.EventHandler(this.btnDownloadCSV_Click);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = false;
            this.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Font = new System.Drawing.Font("Poppins", 10F);
            this.Name = "ucClerkReports";
            this.Size = new System.Drawing.Size(1215, 960);
            this.Controls.Add(this.pnlReportsContent);
            this.Controls.Add(this.pnlHeader);
            this.roundedCorners.SetCornerRadius(this.btnGenerateReport, 8);
            this.roundedCorners.SetCornerRadius(this.btnDownloadCSV, 8);
            this.roundedCorners.SetCornerRadius(this.pnlReportSettings, 12);
            this.roundedCorners.SetCornerRadius(this.pnlSettingsSurface, 11);
            this.roundedCorners.SetCornerRadius(this.pnlReportTable, 12);
            this.roundedCorners.SetCornerRadius(this.pnlReportTypeBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlReportTypeInput, 7);
            this.roundedCorners.SetCornerRadius(this.pnlSnapshotDateBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlSnapshotDateInput, 7);
            this.roundedCorners.SetCornerRadius(this.pnlCategoryBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlCategoryInput, 7);
            this.roundedCorners.SetCornerRadius(this.pnlActiveProducts, 12);
            this.roundedCorners.SetCornerRadius(this.pnlActiveProductsSurface, 11);
            this.roundedCorners.SetCornerRadius(this.pnlUnitsOnHand, 12);
            this.roundedCorners.SetCornerRadius(this.pnlUnitsOnHandSurface, 11);
            this.roundedCorners.SetCornerRadius(this.pnlCriticalStock, 12);
            this.roundedCorners.SetCornerRadius(this.pnlCriticalStockSurface, 11);
            this.roundedCorners.SetCornerRadius(this.pnlTotalStockValue, 12);
            this.roundedCorners.SetCornerRadius(this.pnlTotalStockValueSurface, 11);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventoryReport)).EndInit();
            this.pnlReportTable.ResumeLayout(false);
            this.pnlReportPreviewHeader.ResumeLayout(true);
            this.pnlCategoryInput.ResumeLayout(false);
            this.pnlCategoryBorder.ResumeLayout(false);
            this.pnlSnapshotDateInput.ResumeLayout(false);
            this.pnlSnapshotDateBorder.ResumeLayout(false);
            this.pnlReportTypeInput.ResumeLayout(false);
            this.pnlReportTypeBorder.ResumeLayout(false);
            this.tlpReportSettings.ResumeLayout(false);
            this.pnlSettingsSurface.ResumeLayout(false);
            this.pnlReportSettings.ResumeLayout(false);
            this.pnlTotalStockValueSurface.ResumeLayout(false);
            this.pnlTotalStockValue.ResumeLayout(false);
            this.pnlCriticalStockSurface.ResumeLayout(false);
            this.pnlCriticalStock.ResumeLayout(false);
            this.pnlUnitsOnHandSurface.ResumeLayout(false);
            this.pnlUnitsOnHand.ResumeLayout(false);
            this.pnlActiveProductsSurface.ResumeLayout(false);
            this.pnlActiveProducts.ResumeLayout(false);
            this.tlpReportSummary.ResumeLayout(false);
            this.pnlPageHeading.ResumeLayout(true);
            this.tlpSections.ResumeLayout(false);
            this.pnlReportsContent.ResumeLayout(false);
            this.pnlHeaderDivider.ResumeLayout(false);
            this.flpBreadcrumb.ResumeLayout(true);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
