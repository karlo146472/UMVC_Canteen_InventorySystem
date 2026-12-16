namespace UMVC_Canteen_InventorySystem.UserControls.Clerk
{
    partial class ucClerkInventory
    {
        private const int ProductTableDesignHeight = Utilities.TransactionTableStyle.CardHeight * 120 / 96;
        private System.ComponentModel.IContainer components = null;
        private UMVC_Canteen_InventorySystem.Utilities.RoundedCorners roundedCorners;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.FlowLayoutPanel flpBreadcrumb;
        private System.Windows.Forms.Label lblBreadcrumbHome;
        private System.Windows.Forms.Label lblBreadcrumbSeparator;
        private System.Windows.Forms.Label lblBreadcrumbCurrent;
        private System.Windows.Forms.Panel pnlHeaderDivider;
        private System.Windows.Forms.Panel pnlInventoryContent;
        private System.Windows.Forms.TableLayoutPanel tlpSections;
        private System.Windows.Forms.Panel pnlPageHeading;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageDescription;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.TableLayoutPanel tlpInventorySummary;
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
        private System.Windows.Forms.Panel pnlOutOfStock;
        private System.Windows.Forms.Panel pnlOutOfStockSurface;
        private System.Windows.Forms.Label lblOutOfStockTitle;
        private System.Windows.Forms.Label lblOutOfStockValue;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.TableLayoutPanel tlpFilters;
        private System.Windows.Forms.Panel pnlSearchContainer;
        private System.Windows.Forms.TextBox txtSearchProduct;
        private System.Windows.Forms.Panel pnlCategoryContainer;
        private global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox cmbCategoryFilter;
        private System.Windows.Forms.Panel pnlStockContainer;
        private global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox cmbStockLevelFilter;
        private System.Windows.Forms.Panel pnlProductTable;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBarcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSellingPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCostPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCriticalStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewButtonColumn colEdit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.roundedCorners = new UMVC_Canteen_InventorySystem.Utilities.RoundedCorners(this.components);
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.pnlSearchContainer = new System.Windows.Forms.Panel();
            this.txtSearchProduct = new System.Windows.Forms.TextBox();
            this.pnlCategoryContainer = new System.Windows.Forms.Panel();
            this.cmbCategoryFilter = new global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox();
            this.pnlStockContainer = new System.Windows.Forms.Panel();
            this.cmbStockLevelFilter = new global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox();
            this.pnlProductTable = new System.Windows.Forms.Panel();
            this.dgvProducts = new UMVC_Canteen_InventorySystem.Utilities.CanteenDataGridView();
            this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBarcode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupplier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSellingPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCostPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCriticalStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEdit = new System.Windows.Forms.DataGridViewButtonColumn();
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
            this.pnlOutOfStock = new System.Windows.Forms.Panel();
            this.pnlOutOfStockSurface = new System.Windows.Forms.Panel();
            this.lblOutOfStockTitle = new System.Windows.Forms.Label();
            this.lblOutOfStockValue = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.flpBreadcrumb = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBreadcrumbHome = new System.Windows.Forms.Label();
            this.lblBreadcrumbSeparator = new System.Windows.Forms.Label();
            this.lblBreadcrumbCurrent = new System.Windows.Forms.Label();
            this.pnlHeaderDivider = new System.Windows.Forms.Panel();
            this.pnlInventoryContent = new System.Windows.Forms.Panel();
            this.tlpSections = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPageHeading = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageDescription = new System.Windows.Forms.Label();
            this.tlpInventorySummary = new System.Windows.Forms.TableLayoutPanel();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.tlpFilters = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSearchContainer.SuspendLayout();
            this.pnlCategoryContainer.SuspendLayout();
            this.pnlStockContainer.SuspendLayout();
            this.pnlProductTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlActiveProducts.SuspendLayout();
            this.pnlActiveProductsSurface.SuspendLayout();
            this.pnlUnitsOnHand.SuspendLayout();
            this.pnlUnitsOnHandSurface.SuspendLayout();
            this.pnlCriticalStock.SuspendLayout();
            this.pnlCriticalStockSurface.SuspendLayout();
            this.pnlOutOfStock.SuspendLayout();
            this.pnlOutOfStockSurface.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.flpBreadcrumb.SuspendLayout();
            this.pnlInventoryContent.SuspendLayout();
            this.tlpSections.SuspendLayout();
            this.pnlPageHeading.SuspendLayout();
            this.tlpInventorySummary.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.tlpFilters.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.roundedCorners.SetCornerRadius(this.btnAddProduct, 10);
            this.btnAddProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddProduct.FlatAppearance.BorderSize = 0;
            this.btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProduct.Font = new System.Drawing.Font("Poppins Medium", 10F);
            this.btnAddProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.btnAddProduct.Location = new System.Drawing.Point(892, 16);
            this.btnAddProduct.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(163, 55);
            this.btnAddProduct.TabIndex = 2;
            this.btnAddProduct.Text = "+ Add product";
            this.btnAddProduct.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddProduct.Enabled = true;
            this.btnAddProduct.Visible = true;
            this.btnAddProduct.UseCompatibleTextRendering = true;
            this.btnAddProduct.UseVisualStyleBackColor = false;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // pnlSearchContainer
            // 
            this.pnlSearchContainer.BackColor = System.Drawing.Color.White;
            this.pnlSearchContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearchContainer.Controls.Add(this.txtSearchProduct);
            this.roundedCorners.SetCornerRadius(this.pnlSearchContainer, 8);
            this.pnlSearchContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSearchContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlSearchContainer.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlSearchContainer.Name = "pnlSearchContainer";
            this.pnlSearchContainer.Size = new System.Drawing.Size(296, 55);
            this.pnlSearchContainer.TabIndex = 0;
            // 
            // txtSearchProduct
            // 
            this.txtSearchProduct.AccessibleName = "Search by product name or code";
            this.txtSearchProduct.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchProduct.BackColor = System.Drawing.Color.White;
            this.txtSearchProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearchProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtSearchProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.txtSearchProduct.Location = new System.Drawing.Point(12, 15);
            this.txtSearchProduct.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSearchProduct.Name = "txtSearchProduct";
            this.txtSearchProduct.Size = new System.Drawing.Size(269, 19);
            this.txtSearchProduct.TabIndex = 0;
            // 
            // pnlCategoryContainer
            // 
            this.pnlCategoryContainer.BackColor = System.Drawing.Color.White;
            this.pnlCategoryContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCategoryContainer.Controls.Add(this.cmbCategoryFilter);
            this.roundedCorners.SetCornerRadius(this.pnlCategoryContainer, 8);
            this.pnlCategoryContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCategoryContainer.Location = new System.Drawing.Point(711, 0);
            this.pnlCategoryContainer.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlCategoryContainer.Name = "pnlCategoryContainer";
            this.pnlCategoryContainer.Size = new System.Drawing.Size(158, 55);
            this.pnlCategoryContainer.TabIndex = 1;
            // 
            // cmbCategoryFilter
            // 
            this.cmbCategoryFilter.AccessibleName = "Category filter";
            this.cmbCategoryFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbCategoryFilter.BackColor = System.Drawing.Color.White;
            this.cmbCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategoryFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategoryFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cmbCategoryFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.cmbCategoryFilter.Items.AddRange(new object[] {
            "All categories",
            "Beverages",
            "Snacks",
            "Bakery",
            "Essentials",
            "Meals"});
            this.cmbCategoryFilter.Location = new System.Drawing.Point(6, 10);
            this.cmbCategoryFilter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbCategoryFilter.Name = "cmbCategoryFilter";
            this.cmbCategoryFilter.Size = new System.Drawing.Size(143, 28);
            this.cmbCategoryFilter.TabIndex = 0;
            // 
            // pnlStockContainer
            // 
            this.pnlStockContainer.BackColor = System.Drawing.Color.White;
            this.pnlStockContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStockContainer.Controls.Add(this.cmbStockLevelFilter);
            this.roundedCorners.SetCornerRadius(this.pnlStockContainer, 8);
            this.pnlStockContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStockContainer.Location = new System.Drawing.Point(879, 0);
            this.pnlStockContainer.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStockContainer.Name = "pnlStockContainer";
            this.pnlStockContainer.Size = new System.Drawing.Size(176, 55);
            this.pnlStockContainer.TabIndex = 2;
            // 
            // cmbStockLevelFilter
            // 
            this.cmbStockLevelFilter.AccessibleName = "Stock level filter";
            this.cmbStockLevelFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbStockLevelFilter.BackColor = System.Drawing.Color.White;
            this.cmbStockLevelFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStockLevelFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStockLevelFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.cmbStockLevelFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.cmbStockLevelFilter.Items.AddRange(new object[] {
            "All stock levels",
            "In stock",
            "Low stock",
            "Out of stock"});
            this.cmbStockLevelFilter.Location = new System.Drawing.Point(6, 10);
            this.cmbStockLevelFilter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbStockLevelFilter.Name = "cmbStockLevelFilter";
            this.cmbStockLevelFilter.Size = new System.Drawing.Size(161, 28);
            this.cmbStockLevelFilter.TabIndex = 0;
            // 
            // pnlProductTable
            // 
            this.pnlProductTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(221)))), ((int)(((byte)(214)))));
            this.pnlProductTable.Controls.Add(this.dgvProducts);
            this.roundedCorners.SetCornerRadius(this.pnlProductTable, 13);
            this.pnlProductTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProductTable.Location = new System.Drawing.Point(0, 323);
            this.pnlProductTable.Margin = new System.Windows.Forms.Padding(0);
            this.pnlProductTable.Name = "pnlProductTable";
            this.pnlProductTable.Padding = new System.Windows.Forms.Padding(1);
            this.pnlProductTable.Size = new System.Drawing.Size(1055, ProductTableDesignHeight);
            this.pnlProductTable.TabIndex = 3;
            // 
            // dgvProducts
            // 
            this.dgvProducts.AccessibleName = "Product inventory";
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AllowUserToResizeColumns = false;
            this.dgvProducts.AllowUserToResizeRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProducts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvProducts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(236)))), ((int)(((byte)(230)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(9, 0, 1, 0);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(236)))), ((int)(((byte)(230)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvProducts.ColumnHeadersHeight = Utilities.TransactionTableStyle.HeaderHeight;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProductName,
            this.colProductCode, this.colBarcode,
            this.colCategory,
            this.colSupplier,
            this.colSellingPrice,
            this.colCostPrice,
            this.colStockQuantity,
            this.colCriticalStock,
            this.colStatus,
            this.colEdit});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(9, 0, 1, 0);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(242)))), ((int)(((byte)(207)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvProducts.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(221)))), ((int)(((byte)(214)))));
            this.dgvProducts.Location = new System.Drawing.Point(1, 1);
            this.dgvProducts.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvProducts.MultiSelect = false;
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.RowTemplate.Height = Utilities.TransactionTableStyle.RowHeight;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(1053, ProductTableDesignHeight - 2);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.EditProduct);
            this.dgvProducts.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvProducts_CellFormatting);
            this.dgvProducts.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.dgvProducts_CellPainting);
            // 
            // colProductName
            // 
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.colProductName.DefaultCellStyle = dataGridViewCellStyle2;
            this.colProductName.FillWeight = 19F;
            this.colProductName.HeaderText = "Product";
            this.colProductName.MinimumWidth = 100;
            this.colProductName.Name = "colProductName";
            this.colProductName.ReadOnly = true;
            this.colProductName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colProductCode
            // 
            this.colProductCode.FillWeight = 10F;
            this.colProductCode.HeaderText = "SKU";
            this.colBarcode.Name = "colBarcode";
            this.colBarcode.HeaderText = "Barcode";
            this.colBarcode.FillWeight = 14F;
            this.colBarcode.MinimumWidth = 95;
            this.colBarcode.ReadOnly = true;
            this.colProductCode.MinimumWidth = 65;
            this.colProductCode.Name = "colProductCode";
            this.colProductCode.ReadOnly = true;
            this.colProductCode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCategory
            // 
            this.colCategory.FillWeight = 12F;
            this.colCategory.HeaderText = "Category";
            this.colCategory.MinimumWidth = 77;
            this.colCategory.Name = "colCategory";
            this.colCategory.ReadOnly = true;
            this.colCategory.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colSupplier.Name = "colSupplier";
            this.colSupplier.HeaderText = "Supplier";
            this.colSupplier.FillWeight = 15F;
            this.colSupplier.MinimumWidth = 104;
            this.colSupplier.ReadOnly = true;
            this.colSupplier.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSellingPrice
            // 
            dataGridViewCellStyle3.Format = "C2";
            dataGridViewCellStyle3.FormatProvider = UMVC_Canteen_InventorySystem.Utilities.Peso.Culture;
            this.colSellingPrice.DefaultCellStyle = dataGridViewCellStyle3;
            this.colSellingPrice.FillWeight = 10F;
            this.colSellingPrice.HeaderText = "Unit price";
            this.colSellingPrice.MinimumWidth = 69;
            this.colSellingPrice.Name = "colSellingPrice";
            this.colSellingPrice.ReadOnly = true;
            this.colSellingPrice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCostPrice
            // 
            this.colCostPrice.DefaultCellStyle = dataGridViewCellStyle3;
            this.colCostPrice.FillWeight = 10F;
            this.colCostPrice.HeaderText = "Cost price";
            this.colCostPrice.MinimumWidth = 69;
            this.colCostPrice.Name = "colCostPrice";
            this.colCostPrice.ReadOnly = true;
            this.colCostPrice.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colStockQuantity
            // 
            this.colStockQuantity.FillWeight = 10F;
            this.colStockQuantity.HeaderText = "On hand";
            this.colStockQuantity.MinimumWidth = 61;
            this.colStockQuantity.Name = "colStockQuantity";
            this.colStockQuantity.ReadOnly = true;
            this.colStockQuantity.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colCriticalStock
            // 
            this.colCriticalStock.FillWeight = 9F;
            this.colCriticalStock.HeaderText = "Auto level";
            this.colCriticalStock.MinimumWidth = 56;
            this.colCriticalStock.Name = "colCriticalStock";
            this.colCriticalStock.ReadOnly = true;
            this.colCriticalStock.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 11F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 89;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colEdit.Name = "colEdit";
            this.colEdit.HeaderText = "Action";
            this.colEdit.Text = "Edit";
            this.colEdit.UseColumnTextForButtonValue = true;
            this.colEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colEdit.FillWeight = 9F;
            this.colEdit.MinimumWidth = 65;
            this.colEdit.ReadOnly = true;
            this.colStatus.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlActiveProducts
            // 
            this.pnlActiveProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(221)))), ((int)(((byte)(214)))));
            this.pnlActiveProducts.Controls.Add(this.pnlActiveProductsSurface);
            this.roundedCorners.SetCornerRadius(this.pnlActiveProducts, 12);
            this.pnlActiveProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActiveProducts.Location = new System.Drawing.Point(0, 0);
            this.pnlActiveProducts.Margin = new System.Windows.Forms.Padding(0, 0, 9, 0);
            this.pnlActiveProducts.Name = "pnlActiveProducts";
            this.pnlActiveProducts.Padding = new System.Windows.Forms.Padding(1);
            this.pnlActiveProducts.Size = new System.Drawing.Size(254, 115);
            this.pnlActiveProducts.TabIndex = 0;
            // 
            // pnlActiveProductsSurface
            // 
            this.pnlActiveProductsSurface.BackColor = System.Drawing.Color.White;
            this.pnlActiveProductsSurface.Controls.Add(this.lblActiveProductsTitle);
            this.pnlActiveProductsSurface.Controls.Add(this.lblActiveProductsValue);
            this.roundedCorners.SetCornerRadius(this.pnlActiveProductsSurface, 11);
            this.pnlActiveProductsSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActiveProductsSurface.Location = new System.Drawing.Point(1, 1);
            this.pnlActiveProductsSurface.Margin = new System.Windows.Forms.Padding(0);
            this.pnlActiveProductsSurface.Name = "pnlActiveProductsSurface";
            this.pnlActiveProductsSurface.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.pnlActiveProductsSurface.Size = new System.Drawing.Size(252, 113);
            this.pnlActiveProductsSurface.TabIndex = 0;
            // 
            // lblActiveProductsTitle
            // 
            this.lblActiveProductsTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblActiveProductsTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblActiveProductsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblActiveProductsTitle.Location = new System.Drawing.Point(16, 18);
            this.lblActiveProductsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblActiveProductsTitle.Name = "lblActiveProductsTitle";
            this.lblActiveProductsTitle.Size = new System.Drawing.Size(220, 42);
            this.lblActiveProductsTitle.TabIndex = 0;
            this.lblActiveProductsTitle.Text = "Active products";
            this.lblActiveProductsTitle.UseCompatibleTextRendering = true;
            this.lblActiveProductsTitle.Click += new System.EventHandler(this.lblActiveProductsTitle_Click);
            // 
            // lblActiveProductsValue
            // 
            this.lblActiveProductsValue.AutoSize = true;
            this.lblActiveProductsValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblActiveProductsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblActiveProductsValue.Location = new System.Drawing.Point(16, 58);
            this.lblActiveProductsValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblActiveProductsValue.Name = "lblActiveProductsValue";
            this.lblActiveProductsValue.Size = new System.Drawing.Size(31, 45);
            this.lblActiveProductsValue.TabIndex = 1;
            this.lblActiveProductsValue.Text = "6";
            this.lblActiveProductsValue.UseCompatibleTextRendering = true;
            // 
            // pnlUnitsOnHand
            // 
            this.pnlUnitsOnHand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(221)))), ((int)(((byte)(214)))));
            this.pnlUnitsOnHand.Controls.Add(this.pnlUnitsOnHandSurface);
            this.roundedCorners.SetCornerRadius(this.pnlUnitsOnHand, 12);
            this.pnlUnitsOnHand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUnitsOnHand.Location = new System.Drawing.Point(272, 0);
            this.pnlUnitsOnHand.Margin = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.pnlUnitsOnHand.Name = "pnlUnitsOnHand";
            this.pnlUnitsOnHand.Padding = new System.Windows.Forms.Padding(1);
            this.pnlUnitsOnHand.Size = new System.Drawing.Size(245, 115);
            this.pnlUnitsOnHand.TabIndex = 1;
            // 
            // pnlUnitsOnHandSurface
            // 
            this.pnlUnitsOnHandSurface.BackColor = System.Drawing.Color.White;
            this.pnlUnitsOnHandSurface.Controls.Add(this.lblUnitsOnHandTitle);
            this.pnlUnitsOnHandSurface.Controls.Add(this.lblUnitsOnHandValue);
            this.roundedCorners.SetCornerRadius(this.pnlUnitsOnHandSurface, 11);
            this.pnlUnitsOnHandSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlUnitsOnHandSurface.Location = new System.Drawing.Point(1, 1);
            this.pnlUnitsOnHandSurface.Margin = new System.Windows.Forms.Padding(0);
            this.pnlUnitsOnHandSurface.Name = "pnlUnitsOnHandSurface";
            this.pnlUnitsOnHandSurface.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.pnlUnitsOnHandSurface.Size = new System.Drawing.Size(243, 113);
            this.pnlUnitsOnHandSurface.TabIndex = 0;
            // 
            // lblUnitsOnHandTitle
            // 
            this.lblUnitsOnHandTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUnitsOnHandTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblUnitsOnHandTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblUnitsOnHandTitle.Location = new System.Drawing.Point(16, 18);
            this.lblUnitsOnHandTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUnitsOnHandTitle.Name = "lblUnitsOnHandTitle";
            this.lblUnitsOnHandTitle.Size = new System.Drawing.Size(211, 42);
            this.lblUnitsOnHandTitle.TabIndex = 0;
            this.lblUnitsOnHandTitle.Text = "Units on hand";
            this.lblUnitsOnHandTitle.UseCompatibleTextRendering = true;
            // 
            // lblUnitsOnHandValue
            // 
            this.lblUnitsOnHandValue.AutoSize = true;
            this.lblUnitsOnHandValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblUnitsOnHandValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblUnitsOnHandValue.Location = new System.Drawing.Point(16, 58);
            this.lblUnitsOnHandValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUnitsOnHandValue.Name = "lblUnitsOnHandValue";
            this.lblUnitsOnHandValue.Size = new System.Drawing.Size(71, 45);
            this.lblUnitsOnHandValue.TabIndex = 1;
            this.lblUnitsOnHandValue.Text = "125";
            this.lblUnitsOnHandValue.UseCompatibleTextRendering = true;
            // 
            // pnlCriticalStock
            // 
            this.pnlCriticalStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(221)))), ((int)(((byte)(214)))));
            this.pnlCriticalStock.Controls.Add(this.pnlCriticalStockSurface);
            this.roundedCorners.SetCornerRadius(this.pnlCriticalStock, 12);
            this.pnlCriticalStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCriticalStock.Location = new System.Drawing.Point(535, 0);
            this.pnlCriticalStock.Margin = new System.Windows.Forms.Padding(9, 0, 9, 0);
            this.pnlCriticalStock.Name = "pnlCriticalStock";
            this.pnlCriticalStock.Padding = new System.Windows.Forms.Padding(1);
            this.pnlCriticalStock.Size = new System.Drawing.Size(245, 115);
            this.pnlCriticalStock.TabIndex = 2;
            // 
            // pnlCriticalStockSurface
            // 
            this.pnlCriticalStockSurface.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(242)))), ((int)(((byte)(207)))));
            this.pnlCriticalStockSurface.Controls.Add(this.lblCriticalStockTitle);
            this.pnlCriticalStockSurface.Controls.Add(this.lblCriticalStockValue);
            this.roundedCorners.SetCornerRadius(this.pnlCriticalStockSurface, 11);
            this.pnlCriticalStockSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCriticalStockSurface.Location = new System.Drawing.Point(1, 1);
            this.pnlCriticalStockSurface.Margin = new System.Windows.Forms.Padding(0);
            this.pnlCriticalStockSurface.Name = "pnlCriticalStockSurface";
            this.pnlCriticalStockSurface.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.pnlCriticalStockSurface.Size = new System.Drawing.Size(243, 113);
            this.pnlCriticalStockSurface.TabIndex = 0;
            // 
            // lblCriticalStockTitle
            // 
            this.lblCriticalStockTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCriticalStockTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblCriticalStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblCriticalStockTitle.Location = new System.Drawing.Point(16, 18);
            this.lblCriticalStockTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCriticalStockTitle.Name = "lblCriticalStockTitle";
            this.lblCriticalStockTitle.Size = new System.Drawing.Size(211, 42);
            this.lblCriticalStockTitle.TabIndex = 0;
            this.lblCriticalStockTitle.Text = "At or below critical";
            this.lblCriticalStockTitle.UseCompatibleTextRendering = true;
            // 
            // lblCriticalStockValue
            // 
            this.lblCriticalStockValue.AutoSize = true;
            this.lblCriticalStockValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblCriticalStockValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblCriticalStockValue.Location = new System.Drawing.Point(16, 58);
            this.lblCriticalStockValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCriticalStockValue.Name = "lblCriticalStockValue";
            this.lblCriticalStockValue.Size = new System.Drawing.Size(31, 45);
            this.lblCriticalStockValue.TabIndex = 1;
            this.lblCriticalStockValue.Text = "1";
            this.lblCriticalStockValue.UseCompatibleTextRendering = true;
            // 
            // pnlOutOfStock
            // 
            this.pnlOutOfStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(221)))), ((int)(((byte)(214)))));
            this.pnlOutOfStock.Controls.Add(this.pnlOutOfStockSurface);
            this.roundedCorners.SetCornerRadius(this.pnlOutOfStock, 12);
            this.pnlOutOfStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOutOfStock.Location = new System.Drawing.Point(798, 0);
            this.pnlOutOfStock.Margin = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.pnlOutOfStock.Name = "pnlOutOfStock";
            this.pnlOutOfStock.Padding = new System.Windows.Forms.Padding(1);
            this.pnlOutOfStock.Size = new System.Drawing.Size(257, 115);
            this.pnlOutOfStock.TabIndex = 3;
            // 
            // pnlOutOfStockSurface
            // 
            this.pnlOutOfStockSurface.BackColor = System.Drawing.Color.White;
            this.pnlOutOfStockSurface.Controls.Add(this.lblOutOfStockTitle);
            this.pnlOutOfStockSurface.Controls.Add(this.lblOutOfStockValue);
            this.roundedCorners.SetCornerRadius(this.pnlOutOfStockSurface, 11);
            this.pnlOutOfStockSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOutOfStockSurface.Location = new System.Drawing.Point(1, 1);
            this.pnlOutOfStockSurface.Margin = new System.Windows.Forms.Padding(0);
            this.pnlOutOfStockSurface.Name = "pnlOutOfStockSurface";
            this.pnlOutOfStockSurface.Padding = new System.Windows.Forms.Padding(20, 20, 20, 20);
            this.pnlOutOfStockSurface.Size = new System.Drawing.Size(255, 113);
            this.pnlOutOfStockSurface.TabIndex = 0;
            // 
            // lblOutOfStockTitle
            // 
            this.lblOutOfStockTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOutOfStockTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblOutOfStockTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblOutOfStockTitle.Location = new System.Drawing.Point(16, 18);
            this.lblOutOfStockTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOutOfStockTitle.Name = "lblOutOfStockTitle";
            this.lblOutOfStockTitle.Size = new System.Drawing.Size(222, 42);
            this.lblOutOfStockTitle.TabIndex = 0;
            this.lblOutOfStockTitle.Text = "Out of stock";
            this.lblOutOfStockTitle.UseCompatibleTextRendering = true;
            // 
            // lblOutOfStockValue
            // 
            this.lblOutOfStockValue.AutoSize = true;
            this.lblOutOfStockValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.lblOutOfStockValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblOutOfStockValue.Location = new System.Drawing.Point(16, 58);
            this.lblOutOfStockValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOutOfStockValue.Name = "lblOutOfStockValue";
            this.lblOutOfStockValue.Size = new System.Drawing.Size(31, 45);
            this.lblOutOfStockValue.TabIndex = 1;
            this.lblOutOfStockValue.Text = "0";
            this.lblOutOfStockValue.UseCompatibleTextRendering = true;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.flpBreadcrumb);
            this.pnlHeader.Controls.Add(this.pnlHeaderDivider);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(35, 35, 35, 35);
            this.pnlHeader.Size = new System.Drawing.Size(1146, 90);
            this.pnlHeader.TabIndex = 1;
            // 
            // flpBreadcrumb
            // 
            this.flpBreadcrumb.AutoSize = true;
            this.flpBreadcrumb.Controls.Add(this.lblBreadcrumbHome);
            this.flpBreadcrumb.Controls.Add(this.lblBreadcrumbSeparator);
            this.flpBreadcrumb.Controls.Add(this.lblBreadcrumbCurrent);
            this.flpBreadcrumb.Location = new System.Drawing.Point(35, 31);
            this.flpBreadcrumb.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.flpBreadcrumb.Name = "flpBreadcrumb";
            this.flpBreadcrumb.Size = new System.Drawing.Size(298, 125);
            this.flpBreadcrumb.TabIndex = 0;
            this.flpBreadcrumb.WrapContents = false;
            // 
            // lblBreadcrumbHome
            // 
            this.lblBreadcrumbHome.AutoSize = true;
            this.lblBreadcrumbHome.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblBreadcrumbHome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblBreadcrumbHome.Location = new System.Drawing.Point(0, 0);
            this.lblBreadcrumbHome.Margin = new System.Windows.Forms.Padding(0, 0, 11, 0);
            this.lblBreadcrumbHome.Name = "lblBreadcrumbHome";
            this.lblBreadcrumbHome.Size = new System.Drawing.Size(126, 24);
            this.lblBreadcrumbHome.TabIndex = 0;
            this.lblBreadcrumbHome.Text = "UMVC Canteen";
            this.lblBreadcrumbHome.UseCompatibleTextRendering = true;
            // 
            // lblBreadcrumbSeparator
            // 
            this.lblBreadcrumbSeparator.AutoSize = true;
            this.lblBreadcrumbSeparator.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblBreadcrumbSeparator.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblBreadcrumbSeparator.Location = new System.Drawing.Point(137, 0);
            this.lblBreadcrumbSeparator.Margin = new System.Windows.Forms.Padding(0, 0, 11, 0);
            this.lblBreadcrumbSeparator.Name = "lblBreadcrumbSeparator";
            this.lblBreadcrumbSeparator.Size = new System.Drawing.Size(11, 24);
            this.lblBreadcrumbSeparator.TabIndex = 1;
            this.lblBreadcrumbSeparator.Text = "/";
            this.lblBreadcrumbSeparator.UseCompatibleTextRendering = true;
            // 
            // lblBreadcrumbCurrent
            // 
            this.lblBreadcrumbCurrent.AutoSize = true;
            this.lblBreadcrumbCurrent.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblBreadcrumbCurrent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblBreadcrumbCurrent.Location = new System.Drawing.Point(163, 0);
            this.lblBreadcrumbCurrent.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBreadcrumbCurrent.Name = "lblBreadcrumbCurrent";
            this.lblBreadcrumbCurrent.Size = new System.Drawing.Size(77, 24);
            this.lblBreadcrumbCurrent.TabIndex = 2;
            this.lblBreadcrumbCurrent.Text = "Inventory";
            this.lblBreadcrumbCurrent.UseCompatibleTextRendering = true;
            // 
            // pnlHeaderDivider
            // 
            this.pnlHeaderDivider.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlHeaderDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(221)))), ((int)(((byte)(214)))));
            this.pnlHeaderDivider.Location = new System.Drawing.Point(0, 89);
            this.pnlHeaderDivider.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlHeaderDivider.Name = "pnlHeaderDivider";
            this.pnlHeaderDivider.Size = new System.Drawing.Size(1146, 1);
            this.pnlHeaderDivider.TabIndex = 1;
            // 
            // pnlInventoryContent
            // 
            this.pnlInventoryContent.AutoScroll = true;
            this.pnlInventoryContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.pnlInventoryContent.Controls.Add(this.tlpSections);
            this.pnlInventoryContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInventoryContent.Location = new System.Drawing.Point(0, 90);
            this.pnlInventoryContent.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pnlInventoryContent.Name = "pnlInventoryContent";
            this.pnlInventoryContent.Padding = new System.Windows.Forms.Padding(35, 35, 35, 35);
            this.pnlInventoryContent.Size = new System.Drawing.Size(1146, 445);
            this.pnlInventoryContent.TabIndex = 0;
            // 
            // tlpSections
            // 
            this.tlpSections.ColumnCount = 1;
            this.tlpSections.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSections.Controls.Add(this.pnlPageHeading, 0, 0);
            this.tlpSections.Controls.Add(this.tlpInventorySummary, 0, 2);
            this.tlpSections.Controls.Add(this.pnlFilters, 0, 4);
            this.tlpSections.Controls.Add(this.pnlProductTable, 0, 6);
            this.tlpSections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSections.Location = new System.Drawing.Point(35, 35);
            this.tlpSections.Margin = new System.Windows.Forms.Padding(0);
            this.tlpSections.Name = "tlpSections";
            this.tlpSections.RowCount = 7;
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 85F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.tlpSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSections.Size = new System.Drawing.Size(1055, 323 + ProductTableDesignHeight);
            this.tlpSections.TabIndex = 0;
            // 
            // pnlPageHeading
            // 
            this.pnlPageHeading.Controls.Add(this.lblPageTitle);
            this.pnlPageHeading.Controls.Add(this.lblPageDescription);
            this.pnlPageHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPageHeading.Location = new System.Drawing.Point(0, 0);
            this.pnlPageHeading.Margin = new System.Windows.Forms.Padding(0);
            this.pnlPageHeading.Name = "pnlPageHeading";
            this.pnlPageHeading.Size = new System.Drawing.Size(1055, 85);
            this.pnlPageHeading.Controls.Add(this.btnAddProduct);
            this.pnlPageHeading.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(376, 58);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Product inventory";
            this.lblPageTitle.UseCompatibleTextRendering = true;
            // 
            // lblPageDescription
            // 
            this.lblPageDescription.AutoSize = true;
            this.lblPageDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblPageDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblPageDescription.Location = new System.Drawing.Point(0, 58);
            this.lblPageDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPageDescription.Name = "lblPageDescription";
            this.lblPageDescription.Size = new System.Drawing.Size(464, 24);
            this.lblPageDescription.TabIndex = 1;
            this.lblPageDescription.Text = "Monitor stock levels, product details, and reorder thresholds.";
            this.lblPageDescription.UseCompatibleTextRendering = true;
            // 
            // tlpInventorySummary
            // 
            this.tlpInventorySummary.ColumnCount = 4;
            this.tlpInventorySummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpInventorySummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpInventorySummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpInventorySummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpInventorySummary.Controls.Add(this.pnlActiveProducts, 0, 0);
            this.tlpInventorySummary.Controls.Add(this.pnlUnitsOnHand, 1, 0);
            this.tlpInventorySummary.Controls.Add(this.pnlCriticalStock, 2, 0);
            this.tlpInventorySummary.Controls.Add(this.pnlOutOfStock, 3, 0);
            this.tlpInventorySummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpInventorySummary.Location = new System.Drawing.Point(0, 109);
            this.tlpInventorySummary.Margin = new System.Windows.Forms.Padding(0);
            this.tlpInventorySummary.Name = "tlpInventorySummary";
            this.tlpInventorySummary.RowCount = 1;
            this.tlpInventorySummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 115F));
            this.tlpInventorySummary.Size = new System.Drawing.Size(1055, 115);
            this.tlpInventorySummary.TabIndex = 1;
            // 
            // pnlFilters
            // 
            this.pnlFilters.Controls.Add(this.tlpFilters);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFilters.Location = new System.Drawing.Point(0, 246);
            this.pnlFilters.Margin = new System.Windows.Forms.Padding(0);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Size = new System.Drawing.Size(1055, 55);
            this.pnlFilters.TabIndex = 2;
            // 
            // tlpFilters
            // 
            this.tlpFilters.ColumnCount = 4;
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 43F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 57F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 168F));
            this.tlpFilters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 175F));
            this.tlpFilters.Controls.Add(this.pnlSearchContainer, 0, 0);
            this.tlpFilters.Controls.Add(this.pnlCategoryContainer, 2, 0);
            this.tlpFilters.Controls.Add(this.pnlStockContainer, 3, 0);
            this.tlpFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpFilters.Location = new System.Drawing.Point(0, 0);
            this.tlpFilters.Margin = new System.Windows.Forms.Padding(0);
            this.tlpFilters.Name = "tlpFilters";
            this.tlpFilters.RowCount = 1;
            this.tlpFilters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tlpFilters.Size = new System.Drawing.Size(1055, 55);
            this.tlpFilters.TabIndex = 0;
            // 
            // ucClerkInventory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(244)))), ((int)(((byte)(238)))));
            this.Controls.Add(this.pnlInventoryContent);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ucClerkInventory";
            this.Size = new System.Drawing.Size(1146, 535);
            this.pnlSearchContainer.ResumeLayout(false);
            this.pnlSearchContainer.PerformLayout();
            this.pnlCategoryContainer.ResumeLayout(false);
            this.pnlStockContainer.ResumeLayout(false);
            this.pnlProductTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlActiveProducts.ResumeLayout(false);
            this.pnlActiveProductsSurface.ResumeLayout(false);
            this.pnlActiveProductsSurface.PerformLayout();
            this.pnlUnitsOnHand.ResumeLayout(false);
            this.pnlUnitsOnHandSurface.ResumeLayout(false);
            this.pnlUnitsOnHandSurface.PerformLayout();
            this.pnlCriticalStock.ResumeLayout(false);
            this.pnlCriticalStockSurface.ResumeLayout(false);
            this.pnlCriticalStockSurface.PerformLayout();
            this.pnlOutOfStock.ResumeLayout(false);
            this.pnlOutOfStockSurface.ResumeLayout(false);
            this.pnlOutOfStockSurface.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.flpBreadcrumb.ResumeLayout(false);
            this.flpBreadcrumb.PerformLayout();
            this.pnlInventoryContent.ResumeLayout(false);
            this.tlpSections.ResumeLayout(false);
            this.pnlPageHeading.ResumeLayout(false);
            this.pnlPageHeading.PerformLayout();
            this.tlpInventorySummary.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.tlpFilters.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
