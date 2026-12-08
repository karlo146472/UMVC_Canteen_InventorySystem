namespace UMVC_Canteen_InventorySystem.UserControls
{
    partial class ucPOS
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlRegister;
        private System.Windows.Forms.Panel pnlBreadcrumb;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.TableLayoutPanel tlpRegister;
        private System.Windows.Forms.TableLayoutPanel tlpCatalog;
        private System.Windows.Forms.Panel pnlPageHeading;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSubtitle;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.PictureBox lblSearchIcon;
        private System.Windows.Forms.TextBox txtProductSearch;
        private System.Windows.Forms.Label lblSearchShortcut;
        private System.Windows.Forms.FlowLayoutPanel flpCategories;
        private System.Windows.Forms.Button btnCategoryAll;
        private System.Windows.Forms.Button btnCategoryDrinks;
        private System.Windows.Forms.Button btnCategorySnacks;
        private System.Windows.Forms.Button btnCategoryBakery;
        private System.Windows.Forms.Button btnCategoryEssentials;
        private System.Windows.Forms.TableLayoutPanel tlpCatalogHeading;
        private System.Windows.Forms.Label lblCatalogTitle;
        private System.Windows.Forms.Label lblProductCount;
        private System.Windows.Forms.Panel pnlProductList;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStock;
        private System.Windows.Forms.DataGridViewButtonColumn colAdd;
        private System.Windows.Forms.Label lblKeyboardHints;
        private System.Windows.Forms.Panel pnlSaleCard;
        private System.Windows.Forms.TableLayoutPanel tlpSale;
        private System.Windows.Forms.TableLayoutPanel tlpSaleHeader;
        private System.Windows.Forms.Label lblCurrentSale;
        private System.Windows.Forms.Label lblSaleStatus;
        private System.Windows.Forms.TableLayoutPanel tlpSaleMeta;
        private System.Windows.Forms.Label saleNumber;
        private System.Windows.Forms.Label lblSaleItemCount;
        private System.Windows.Forms.Panel pnlSaleDivider;
        private System.Windows.Forms.FlowLayoutPanel cartRows;
        private System.Windows.Forms.TableLayoutPanel tlpTotals;
        private System.Windows.Forms.Label lblSubtotalCaption;
        private System.Windows.Forms.Label lblSubtotalValue;
        private System.Windows.Forms.Label lblTaxCaption;
        private System.Windows.Forms.Label lblTaxValue;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Button btnConfirmPayment;
        private System.Windows.Forms.Button btnVoidSale;
        private System.Windows.Forms.Label lblVoidShortcut;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlRegister = new System.Windows.Forms.Panel();
            this.tlpRegister = new System.Windows.Forms.TableLayoutPanel();
            this.tlpCatalog = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPageHeading = new System.Windows.Forms.Panel();
            this.lblPageSubtitle = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.txtProductSearch = new System.Windows.Forms.TextBox();
            this.lblSearchShortcut = new System.Windows.Forms.Label();
            this.lblSearchIcon = new System.Windows.Forms.PictureBox();
            this.flpCategories = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCategoryAll = new System.Windows.Forms.Button();
            this.btnCategoryDrinks = new System.Windows.Forms.Button();
            this.btnCategorySnacks = new System.Windows.Forms.Button();
            this.btnCategoryBakery = new System.Windows.Forms.Button();
            this.btnCategoryEssentials = new System.Windows.Forms.Button();
            this.tlpCatalogHeading = new System.Windows.Forms.TableLayoutPanel();
            this.lblCatalogTitle = new System.Windows.Forms.Label();
            this.lblProductCount = new System.Windows.Forms.Label();
            this.pnlProductList = new System.Windows.Forms.Panel();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.colProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAdd = new System.Windows.Forms.DataGridViewButtonColumn();
            this.lblKeyboardHints = new System.Windows.Forms.Label();
            this.pnlSaleCard = new System.Windows.Forms.Panel();
            this.tlpSale = new System.Windows.Forms.TableLayoutPanel();
            this.tlpSaleHeader = new System.Windows.Forms.TableLayoutPanel();
            this.lblCurrentSale = new System.Windows.Forms.Label();
            this.lblSaleStatus = new System.Windows.Forms.Label();
            this.tlpSaleMeta = new System.Windows.Forms.TableLayoutPanel();
            this.saleNumber = new System.Windows.Forms.Label();
            this.lblSaleItemCount = new System.Windows.Forms.Label();
            this.pnlSaleDivider = new System.Windows.Forms.Panel();
            this.cartRows = new System.Windows.Forms.FlowLayoutPanel();
            this.tlpTotals = new System.Windows.Forms.TableLayoutPanel();
            this.lblSubtotalCaption = new System.Windows.Forms.Label();
            this.lblSubtotalValue = new System.Windows.Forms.Label();
            this.lblTaxCaption = new System.Windows.Forms.Label();
            this.lblTaxValue = new System.Windows.Forms.Label();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotalValue = new System.Windows.Forms.Label();
            this.btnConfirmPayment = new System.Windows.Forms.Button();
            this.btnVoidSale = new System.Windows.Forms.Button();
            this.lblVoidShortcut = new System.Windows.Forms.Label();
            this.pnlBreadcrumb = new System.Windows.Forms.Panel();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.pnlRegister.SuspendLayout();
            this.tlpRegister.SuspendLayout();
            this.tlpCatalog.SuspendLayout();
            this.pnlPageHeading.SuspendLayout();
            this.pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblSearchIcon)).BeginInit();
            this.flpCategories.SuspendLayout();
            this.tlpCatalogHeading.SuspendLayout();
            this.pnlProductList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.pnlSaleCard.SuspendLayout();
            this.tlpSale.SuspendLayout();
            this.tlpSaleHeader.SuspendLayout();
            this.tlpSaleMeta.SuspendLayout();
            this.tlpTotals.SuspendLayout();
            this.pnlBreadcrumb.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRegister
            // 
            this.pnlRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.pnlRegister.Controls.Add(this.tlpRegister);
            this.pnlRegister.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRegister.Location = new System.Drawing.Point(0, 70);
            this.pnlRegister.Name = "pnlRegister";
            this.pnlRegister.Padding = new System.Windows.Forms.Padding(28, 22, 28, 18);
            this.pnlRegister.Size = new System.Drawing.Size(1200, 730);
            this.pnlRegister.TabIndex = 0;
            // 
            // tlpRegister
            // 
            this.tlpRegister.ColumnCount = 2;
            this.tlpRegister.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 63F));
            this.tlpRegister.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37F));
            this.tlpRegister.Controls.Add(this.tlpCatalog, 0, 0);
            this.tlpRegister.Controls.Add(this.pnlSaleCard, 1, 0);
            this.tlpRegister.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRegister.Location = new System.Drawing.Point(28, 22);
            this.tlpRegister.Margin = new System.Windows.Forms.Padding(0);
            this.tlpRegister.Name = "tlpRegister";
            this.tlpRegister.RowCount = 1;
            this.tlpRegister.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRegister.Size = new System.Drawing.Size(1144, 690);
            this.tlpRegister.TabIndex = 0;
            // 
            // tlpCatalog
            // 
            this.tlpCatalog.ColumnCount = 1;
            this.tlpCatalog.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCatalog.Controls.Add(this.pnlPageHeading, 0, 0);
            this.tlpCatalog.Controls.Add(this.pnlSearch, 0, 1);
            this.tlpCatalog.Controls.Add(this.flpCategories, 0, 2);
            this.tlpCatalog.Controls.Add(this.tlpCatalogHeading, 0, 3);
            this.tlpCatalog.Controls.Add(this.pnlProductList, 0, 4);
            this.tlpCatalog.Controls.Add(this.lblKeyboardHints, 0, 5);
            this.tlpCatalog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCatalog.Location = new System.Drawing.Point(0, 0);
            this.tlpCatalog.Margin = new System.Windows.Forms.Padding(0, 0, 24, 0);
            this.tlpCatalog.Name = "tlpCatalog";
            this.tlpCatalog.RowCount = 6;
            this.tlpCatalog.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpCatalog.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tlpCatalog.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tlpCatalog.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tlpCatalog.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 390F));
            this.tlpCatalog.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpCatalog.Size = new System.Drawing.Size(696, 690);
            this.tlpCatalog.TabIndex = 0;
            // 
            // pnlPageHeading
            // 
            this.pnlPageHeading.BackColor = System.Drawing.Color.Transparent;
            this.pnlPageHeading.Controls.Add(this.lblPageSubtitle);
            this.pnlPageHeading.Controls.Add(this.lblPageTitle);
            this.pnlPageHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPageHeading.Location = new System.Drawing.Point(3, 3);
            this.pnlPageHeading.Name = "pnlPageHeading";
            this.pnlPageHeading.Size = new System.Drawing.Size(690, 82);
            this.pnlPageHeading.TabIndex = 0;
            // 
            // lblPageSubtitle
            // 
            this.lblPageSubtitle.AutoSize = true;
            this.lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblPageSubtitle.Location = new System.Drawing.Point(2, 53);
            this.lblPageSubtitle.Name = "lblPageSubtitle";
            this.lblPageSubtitle.Size = new System.Drawing.Size(334, 21);
            this.lblPageSubtitle.TabIndex = 0;
            this.lblPageSubtitle.Text = "Scan a barcode or find a product to start a sale.";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(246, 51);
            this.lblPageTitle.TabIndex = 1;
            this.lblPageTitle.Text = "Point of Sale";
            // 
            // pnlSearch
            // 
            this.pnlSearch.BackColor = System.Drawing.Color.White;
            this.pnlSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearch.Controls.Add(this.txtProductSearch);
            this.pnlSearch.Controls.Add(this.lblSearchShortcut);
            this.pnlSearch.Controls.Add(this.lblSearchIcon);
            this.pnlSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSearch.Location = new System.Drawing.Point(0, 88);
            this.pnlSearch.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(696, 54);
            this.pnlSearch.TabIndex = 1;
            // 
            // txtProductSearch
            // 
            this.txtProductSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtProductSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProductSearch.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtProductSearch.Location = new System.Drawing.Point(44, 0);
            this.txtProductSearch.Margin = new System.Windows.Forms.Padding(0);
            this.txtProductSearch.Name = "txtProductSearch";
            this.txtProductSearch.Size = new System.Drawing.Size(604, 22);
            this.txtProductSearch.TabIndex = 0;
            // 
            // lblSearchShortcut
            // 
            this.lblSearchShortcut.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblSearchShortcut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSearchShortcut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblSearchShortcut.Location = new System.Drawing.Point(648, 0);
            this.lblSearchShortcut.Name = "lblSearchShortcut";
            this.lblSearchShortcut.Size = new System.Drawing.Size(46, 52);
            this.lblSearchShortcut.TabIndex = 1;
            this.lblSearchShortcut.Text = "F2";
            this.lblSearchShortcut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSearchIcon
            // 
            this.lblSearchIcon.BackColor = System.Drawing.Color.White;
            this.lblSearchIcon.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblSearchIcon.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.PosSearchIcon;
            this.lblSearchIcon.Location = new System.Drawing.Point(0, 0);
            this.lblSearchIcon.Name = "lblSearchIcon";
            this.lblSearchIcon.Size = new System.Drawing.Size(44, 52);
            this.lblSearchIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.lblSearchIcon.TabIndex = 2;
            this.lblSearchIcon.TabStop = false;
            // 
            // flpCategories
            // 
            this.flpCategories.BackColor = System.Drawing.Color.Transparent;
            this.flpCategories.Controls.Add(this.btnCategoryAll);
            this.flpCategories.Controls.Add(this.btnCategoryDrinks);
            this.flpCategories.Controls.Add(this.btnCategorySnacks);
            this.flpCategories.Controls.Add(this.btnCategoryBakery);
            this.flpCategories.Controls.Add(this.btnCategoryEssentials);
            this.flpCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpCategories.Location = new System.Drawing.Point(0, 152);
            this.flpCategories.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this.flpCategories.Name = "flpCategories";
            this.flpCategories.Size = new System.Drawing.Size(696, 54);
            this.flpCategories.TabIndex = 2;
            this.flpCategories.WrapContents = false;
            // 
            // btnCategoryAll
            // 
            this.btnCategoryAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.btnCategoryAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnCategoryAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCategoryAll.ForeColor = System.Drawing.Color.White;
            this.btnCategoryAll.Location = new System.Drawing.Point(0, 0);
            this.btnCategoryAll.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCategoryAll.Name = "btnCategoryAll";
            this.btnCategoryAll.Size = new System.Drawing.Size(104, 42);
            this.btnCategoryAll.TabIndex = 0;
            this.btnCategoryAll.Tag = "All products";
            this.btnCategoryAll.Text = "All products";
            this.btnCategoryAll.UseVisualStyleBackColor = false;
            // 
            // btnCategoryDrinks
            // 
            this.btnCategoryDrinks.BackColor = System.Drawing.Color.White;
            this.btnCategoryDrinks.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnCategoryDrinks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryDrinks.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCategoryDrinks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.btnCategoryDrinks.Location = new System.Drawing.Point(112, 0);
            this.btnCategoryDrinks.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCategoryDrinks.Name = "btnCategoryDrinks";
            this.btnCategoryDrinks.Size = new System.Drawing.Size(92, 42);
            this.btnCategoryDrinks.TabIndex = 1;
            this.btnCategoryDrinks.Tag = "Drinks";
            this.btnCategoryDrinks.Text = "Drinks";
            this.btnCategoryDrinks.UseVisualStyleBackColor = false;
            // 
            // btnCategorySnacks
            // 
            this.btnCategorySnacks.BackColor = System.Drawing.Color.White;
            this.btnCategorySnacks.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnCategorySnacks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategorySnacks.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCategorySnacks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.btnCategorySnacks.Location = new System.Drawing.Point(212, 0);
            this.btnCategorySnacks.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCategorySnacks.Name = "btnCategorySnacks";
            this.btnCategorySnacks.Size = new System.Drawing.Size(92, 42);
            this.btnCategorySnacks.TabIndex = 2;
            this.btnCategorySnacks.Tag = "Snacks";
            this.btnCategorySnacks.Text = "Snacks";
            this.btnCategorySnacks.UseVisualStyleBackColor = false;
            // 
            // btnCategoryBakery
            // 
            this.btnCategoryBakery.BackColor = System.Drawing.Color.White;
            this.btnCategoryBakery.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnCategoryBakery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryBakery.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCategoryBakery.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.btnCategoryBakery.Location = new System.Drawing.Point(312, 0);
            this.btnCategoryBakery.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCategoryBakery.Name = "btnCategoryBakery";
            this.btnCategoryBakery.Size = new System.Drawing.Size(92, 42);
            this.btnCategoryBakery.TabIndex = 3;
            this.btnCategoryBakery.Tag = "Bakery";
            this.btnCategoryBakery.Text = "Bakery";
            this.btnCategoryBakery.UseVisualStyleBackColor = false;
            // 
            // btnCategoryEssentials
            // 
            this.btnCategoryEssentials.BackColor = System.Drawing.Color.White;
            this.btnCategoryEssentials.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.btnCategoryEssentials.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategoryEssentials.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCategoryEssentials.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.btnCategoryEssentials.Location = new System.Drawing.Point(412, 0);
            this.btnCategoryEssentials.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnCategoryEssentials.Name = "btnCategoryEssentials";
            this.btnCategoryEssentials.Size = new System.Drawing.Size(112, 42);
            this.btnCategoryEssentials.TabIndex = 4;
            this.btnCategoryEssentials.Tag = "Essentials";
            this.btnCategoryEssentials.Text = "Essentials";
            this.btnCategoryEssentials.UseVisualStyleBackColor = false;
            // 
            // tlpCatalogHeading
            // 
            this.tlpCatalogHeading.ColumnCount = 2;
            this.tlpCatalogHeading.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpCatalogHeading.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpCatalogHeading.Controls.Add(this.lblCatalogTitle, 0, 0);
            this.tlpCatalogHeading.Controls.Add(this.lblProductCount, 1, 0);
            this.tlpCatalogHeading.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCatalogHeading.Location = new System.Drawing.Point(3, 213);
            this.tlpCatalogHeading.Name = "tlpCatalogHeading";
            this.tlpCatalogHeading.Size = new System.Drawing.Size(690, 48);
            this.tlpCatalogHeading.TabIndex = 3;
            // 
            // lblCatalogTitle
            // 
            this.lblCatalogTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCatalogTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCatalogTitle.Location = new System.Drawing.Point(3, 0);
            this.lblCatalogTitle.Name = "lblCatalogTitle";
            this.lblCatalogTitle.Size = new System.Drawing.Size(442, 48);
            this.lblCatalogTitle.TabIndex = 0;
            this.lblCatalogTitle.Text = "Product catalog";
            this.lblCatalogTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProductCount
            // 
            this.lblProductCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProductCount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblProductCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblProductCount.Location = new System.Drawing.Point(451, 0);
            this.lblProductCount.Name = "lblProductCount";
            this.lblProductCount.Size = new System.Drawing.Size(236, 48);
            this.lblProductCount.TabIndex = 1;
            this.lblProductCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlProductList
            // 
            this.pnlProductList.BackColor = System.Drawing.Color.White;
            this.pnlProductList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlProductList.Controls.Add(this.dgvProducts);
            this.pnlProductList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProductList.Location = new System.Drawing.Point(0, 264);
            this.pnlProductList.Margin = new System.Windows.Forms.Padding(0);
            this.pnlProductList.Name = "pnlProductList";
            this.pnlProductList.Size = new System.Drawing.Size(696, 390);
            this.pnlProductList.TabIndex = 4;
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AllowUserToResizeRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProducts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvProducts.ColumnHeadersVisible = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(238)))), ((int)(((byte)(231)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvProducts.ColumnHeadersHeight = 40;
            this.dgvProducts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProduct,
            this.colCode,
            this.colPrice,
            this.colStock,
            this.colAdd});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(8, 4, 4, 4);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(219)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProducts.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.dgvProducts.Location = new System.Drawing.Point(0, 0);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowTemplate.Height = 58;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(694, 388);
            this.dgvProducts.TabIndex = 0;
            // 
            // colProduct
            // 
            this.colProduct.FillWeight = 42F;
            this.colProduct.HeaderText = "Product";
            this.colProduct.Name = "colProduct";
            this.colProduct.ReadOnly = true;
            // 
            // colCode
            // 
            this.colCode.FillWeight = 18F;
            this.colCode.HeaderText = "Code";
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            // 
            // colPrice
            // 
            this.colPrice.FillWeight = 15F;
            this.colPrice.HeaderText = "Price";
            this.colPrice.Name = "colPrice";
            this.colPrice.ReadOnly = true;
            // 
            // colStock
            // 
            this.colStock.FillWeight = 13F;
            this.colStock.HeaderText = "Stock";
            this.colStock.Name = "colStock";
            this.colStock.ReadOnly = true;
            // 
            // colAdd
            // 
            this.colAdd.FillWeight = 12F;
            this.colAdd.HeaderText = "Add";
            this.colAdd.Name = "colAdd";
            this.colAdd.Text = "+";
            this.colAdd.UseColumnTextForButtonValue = true;
            // 
            // lblKeyboardHints
            // 
            this.lblKeyboardHints.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKeyboardHints.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblKeyboardHints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblKeyboardHints.Location = new System.Drawing.Point(3, 654);
            this.lblKeyboardHints.Name = "lblKeyboardHints";
            this.lblKeyboardHints.Size = new System.Drawing.Size(690, 36);
            this.lblKeyboardHints.TabIndex = 5;
            this.lblKeyboardHints.Text = "F2  Search   ·   F4  Scan   ·   F9  Void";
            this.lblKeyboardHints.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlSaleCard
            // 
            this.pnlSaleCard.BackColor = System.Drawing.Color.White;
            this.pnlSaleCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSaleCard.Controls.Add(this.tlpSale);
            this.pnlSaleCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSaleCard.Location = new System.Drawing.Point(720, 0);
            this.pnlSaleCard.Margin = new System.Windows.Forms.Padding(0);
            this.pnlSaleCard.Name = "pnlSaleCard";
            this.pnlSaleCard.Padding = new System.Windows.Forms.Padding(22, 18, 22, 18);
            this.pnlSaleCard.Size = new System.Drawing.Size(424, 690);
            this.pnlSaleCard.TabIndex = 1;
            // 
            // tlpSale
            // 
            this.tlpSale.ColumnCount = 1;
            this.tlpSale.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSale.Controls.Add(this.tlpSaleHeader, 0, 0);
            this.tlpSale.Controls.Add(this.tlpSaleMeta, 0, 1);
            this.tlpSale.Controls.Add(this.pnlSaleDivider, 0, 2);
            this.tlpSale.Controls.Add(this.cartRows, 0, 3);
            this.tlpSale.Controls.Add(this.tlpTotals, 0, 4);
            this.tlpSale.Controls.Add(this.btnConfirmPayment, 0, 5);
            this.tlpSale.Controls.Add(this.btnVoidSale, 0, 6);
            this.tlpSale.Controls.Add(this.lblVoidShortcut, 0, 7);
            this.tlpSale.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSale.Location = new System.Drawing.Point(22, 18);
            this.tlpSale.Name = "tlpSale";
            this.tlpSale.RowCount = 8;
            this.tlpSale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tlpSale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpSale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this.tlpSale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 124F));
            this.tlpSale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tlpSale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpSale.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tlpSale.Size = new System.Drawing.Size(378, 652);
            this.tlpSale.TabIndex = 0;
            // 
            // tlpSaleHeader
            // 
            this.tlpSaleHeader.ColumnCount = 2;
            this.tlpSaleHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tlpSaleHeader.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tlpSaleHeader.Controls.Add(this.lblCurrentSale, 0, 0);
            this.tlpSaleHeader.Controls.Add(this.lblSaleStatus, 1, 0);
            this.tlpSaleHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSaleHeader.Location = new System.Drawing.Point(3, 3);
            this.tlpSaleHeader.Name = "tlpSaleHeader";
            this.tlpSaleHeader.Size = new System.Drawing.Size(372, 48);
            this.tlpSaleHeader.TabIndex = 0;
            // 
            // lblCurrentSale
            // 
            this.lblCurrentSale.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentSale.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCurrentSale.Location = new System.Drawing.Point(3, 0);
            this.lblCurrentSale.Name = "lblCurrentSale";
            this.lblCurrentSale.Size = new System.Drawing.Size(254, 54);
            this.lblCurrentSale.TabIndex = 0;
            this.lblCurrentSale.Text = "Current sale";
            this.lblCurrentSale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSaleStatus
            // 
            this.lblSaleStatus.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.lblSaleStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(243)))), ((int)(((byte)(235)))));
            this.lblSaleStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSaleStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(107)))), ((int)(((byte)(80)))));
            this.lblSaleStatus.Location = new System.Drawing.Point(308, 13);
            this.lblSaleStatus.Margin = new System.Windows.Forms.Padding(0, 13, 0, 13);
            this.lblSaleStatus.Name = "lblSaleStatus";
            this.lblSaleStatus.Size = new System.Drawing.Size(64, 28);
            this.lblSaleStatus.TabIndex = 1;
            this.lblSaleStatus.Text = "OPEN";
            this.lblSaleStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpSaleMeta
            // 
            this.tlpSaleMeta.ColumnCount = 2;
            this.tlpSaleMeta.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpSaleMeta.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpSaleMeta.Controls.Add(this.saleNumber, 0, 0);
            this.tlpSaleMeta.Controls.Add(this.lblSaleItemCount, 1, 0);
            this.tlpSaleMeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSaleMeta.Location = new System.Drawing.Point(3, 57);
            this.tlpSaleMeta.Name = "tlpSaleMeta";
            this.tlpSaleMeta.Size = new System.Drawing.Size(372, 40);
            this.tlpSaleMeta.TabIndex = 1;
            // 
            // saleNumber
            // 
            this.saleNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.saleNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.saleNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.saleNumber.Location = new System.Drawing.Point(3, 0);
            this.saleNumber.Name = "saleNumber";
            this.saleNumber.Size = new System.Drawing.Size(217, 40);
            this.saleNumber.TabIndex = 0;
            this.saleNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSaleItemCount
            // 
            this.lblSaleItemCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSaleItemCount.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSaleItemCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblSaleItemCount.Location = new System.Drawing.Point(226, 0);
            this.lblSaleItemCount.Name = "lblSaleItemCount";
            this.lblSaleItemCount.Size = new System.Drawing.Size(143, 40);
            this.lblSaleItemCount.TabIndex = 1;
            this.lblSaleItemCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlSaleDivider
            // 
            this.pnlSaleDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.pnlSaleDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSaleDivider.Location = new System.Drawing.Point(3, 103);
            this.pnlSaleDivider.Name = "pnlSaleDivider";
            this.pnlSaleDivider.Size = new System.Drawing.Size(372, 1);
            this.pnlSaleDivider.TabIndex = 2;
            // 
            // cartRows
            // 
            this.cartRows.AutoScroll = true;
            this.cartRows.BackColor = System.Drawing.Color.White;
            this.cartRows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cartRows.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cartRows.Location = new System.Drawing.Point(0, 112);
            this.cartRows.Margin = new System.Windows.Forms.Padding(0);
            this.cartRows.Name = "cartRows";
            this.cartRows.Size = new System.Drawing.Size(378, 288);
            this.cartRows.TabIndex = 3;
            this.cartRows.WrapContents = false;
            // 
            // tlpTotals
            // 
            this.tlpTotals.ColumnCount = 2;
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpTotals.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpTotals.Controls.Add(this.lblSubtotalCaption, 0, 0);
            this.tlpTotals.Controls.Add(this.lblSubtotalValue, 1, 0);
            this.tlpTotals.Controls.Add(this.lblTaxCaption, 0, 1);
            this.tlpTotals.Controls.Add(this.lblTaxValue, 1, 1);
            this.tlpTotals.Controls.Add(this.lblTotalCaption, 0, 2);
            this.tlpTotals.Controls.Add(this.lblTotalValue, 1, 2);
            this.tlpTotals.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpTotals.Location = new System.Drawing.Point(3, 403);
            this.tlpTotals.Name = "tlpTotals";
            this.tlpTotals.RowCount = 3;
            this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpTotals.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.tlpTotals.Size = new System.Drawing.Size(372, 118);
            this.tlpTotals.TabIndex = 4;
            // 
            // lblSubtotalCaption
            // 
            this.lblSubtotalCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtotalCaption.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblSubtotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblSubtotalCaption.Location = new System.Drawing.Point(3, 0);
            this.lblSubtotalCaption.Name = "lblSubtotalCaption";
            this.lblSubtotalCaption.Size = new System.Drawing.Size(209, 38);
            this.lblSubtotalCaption.TabIndex = 0;
            this.lblSubtotalCaption.Text = "Subtotal";
            this.lblSubtotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtotalValue
            // 
            this.lblSubtotalValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubtotalValue.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblSubtotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblSubtotalValue.Location = new System.Drawing.Point(218, 0);
            this.lblSubtotalValue.Name = "lblSubtotalValue";
            this.lblSubtotalValue.Size = new System.Drawing.Size(151, 38);
            this.lblSubtotalValue.TabIndex = 1;
            this.lblSubtotalValue.Text = "$0.00";
            this.lblSubtotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTaxCaption
            // 
            this.lblTaxCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTaxCaption.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblTaxCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblTaxCaption.Location = new System.Drawing.Point(3, 38);
            this.lblTaxCaption.Name = "lblTaxCaption";
            this.lblTaxCaption.Size = new System.Drawing.Size(209, 38);
            this.lblTaxCaption.TabIndex = 2;
            this.lblTaxCaption.Text = "Sales tax (8%)";
            this.lblTaxCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTaxValue
            // 
            this.lblTaxValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTaxValue.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblTaxValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblTaxValue.Location = new System.Drawing.Point(218, 38);
            this.lblTaxValue.Name = "lblTaxValue";
            this.lblTaxValue.Size = new System.Drawing.Size(151, 38);
            this.lblTaxValue.TabIndex = 3;
            this.lblTaxValue.Text = "$0.00";
            this.lblTaxValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblTotalCaption.Location = new System.Drawing.Point(3, 76);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(209, 42);
            this.lblTotalCaption.TabIndex = 4;
            this.lblTotalCaption.Text = "Total due";
            this.lblTotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalValue
            // 
            this.lblTotalValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalValue.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblTotalValue.Location = new System.Drawing.Point(218, 76);
            this.lblTotalValue.Name = "lblTotalValue";
            this.lblTotalValue.Size = new System.Drawing.Size(151, 42);
            this.lblTotalValue.TabIndex = 5;
            this.lblTotalValue.Text = "$0.00";
            this.lblTotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnConfirmPayment
            // 
            this.btnConfirmPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.btnConfirmPayment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnConfirmPayment.FlatAppearance.BorderSize = 0;
            this.btnConfirmPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmPayment.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnConfirmPayment.Location = new System.Drawing.Point(3, 527);
            this.btnConfirmPayment.Name = "btnConfirmPayment";
            this.btnConfirmPayment.Size = new System.Drawing.Size(372, 56);
            this.btnConfirmPayment.TabIndex = 5;
            this.btnConfirmPayment.Text = "→   Confirm payment";
            this.btnConfirmPayment.UseVisualStyleBackColor = false;
            // 
            // btnVoidSale
            // 
            this.btnVoidSale.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVoidSale.FlatAppearance.BorderSize = 0;
            this.btnVoidSale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoidSale.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnVoidSale.Location = new System.Drawing.Point(3, 589);
            this.btnVoidSale.Name = "btnVoidSale";
            this.btnVoidSale.Size = new System.Drawing.Size(372, 36);
            this.btnVoidSale.TabIndex = 6;
            this.btnVoidSale.Text = "Void sale";
            this.btnVoidSale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblVoidShortcut
            // 
            this.lblVoidShortcut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVoidShortcut.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblVoidShortcut.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblVoidShortcut.Location = new System.Drawing.Point(3, 628);
            this.lblVoidShortcut.Name = "lblVoidShortcut";
            this.lblVoidShortcut.Size = new System.Drawing.Size(372, 24);
            this.lblVoidShortcut.TabIndex = 7;
            this.lblVoidShortcut.Text = "F9";
            this.lblVoidShortcut.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlBreadcrumb
            // 
            this.pnlBreadcrumb.BackColor = System.Drawing.Color.White;
            this.pnlBreadcrumb.Controls.Add(this.lblBreadcrumb);
            this.pnlBreadcrumb.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBreadcrumb.Location = new System.Drawing.Point(0, 0);
            this.pnlBreadcrumb.Name = "pnlBreadcrumb";
            this.pnlBreadcrumb.Size = new System.Drawing.Size(1200, 70);
            this.pnlBreadcrumb.TabIndex = 1;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(0, 0);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Padding = new System.Windows.Forms.Padding(28, 0, 0, 0);
            this.lblBreadcrumb.Size = new System.Drawing.Size(1200, 70);
            this.lblBreadcrumb.TabIndex = 0;
            this.lblBreadcrumb.Text = "UMVC Canteen    /    Point of Sale";
            this.lblBreadcrumb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ucPOS
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.pnlRegister);
            this.Controls.Add(this.pnlBreadcrumb);
            this.Name = "ucPOS";
            this.Size = new System.Drawing.Size(1200, 800);
            this.pnlRegister.ResumeLayout(false);
            this.tlpRegister.ResumeLayout(false);
            this.tlpCatalog.ResumeLayout(false);
            this.pnlPageHeading.ResumeLayout(false);
            this.pnlPageHeading.PerformLayout();
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblSearchIcon)).EndInit();
            this.flpCategories.ResumeLayout(false);
            this.tlpCatalogHeading.ResumeLayout(false);
            this.pnlProductList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.pnlSaleCard.ResumeLayout(false);
            this.tlpSale.ResumeLayout(false);
            this.tlpSaleHeader.ResumeLayout(false);
            this.tlpSaleMeta.ResumeLayout(false);
            this.tlpTotals.ResumeLayout(false);
            this.pnlBreadcrumb.ResumeLayout(false);
            this.ResumeLayout(false);

        }

    }
}
