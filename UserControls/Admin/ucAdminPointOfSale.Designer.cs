namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    partial class ucAdminPointOfSale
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
            this.header = new System.Windows.Forms.Panel();
            this.breadcrumb = new System.Windows.Forms.Label();
            this.workspace = new System.Windows.Forms.TableLayoutPanel();
            this.catalog = new System.Windows.Forms.Panel();
            this.sale = new System.Windows.Forms.Panel();
            this.title = new System.Windows.Forms.Label();
            this.instruction = new System.Windows.Forms.Label();
            this.search = new System.Windows.Forms.Panel();
            this.searchIcon = new System.Windows.Forms.PictureBox();
            this.searchInput = new System.Windows.Forms.TextBox();
            this.searchKey = new System.Windows.Forms.Label();
            this.categoryPickerBox = new System.Windows.Forms.Panel();
            this.categoryPicker = new global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox();
            this.catalogHeading = new System.Windows.Forms.Label();
            this.results = new System.Windows.Forms.Panel();
            this.columnHeadings = new System.Windows.Forms.TableLayoutPanel();
            this.columnProduct = new System.Windows.Forms.Label();
            this.columnCode = new System.Windows.Forms.Label();
            this.columnBarcode = new System.Windows.Forms.Label();
            this.columnPrice = new System.Windows.Forms.Label();
            this.columnStock = new System.Windows.Forms.Label();
            this.columnAdd = new System.Windows.Forms.Label();
            this.shortcuts = new System.Windows.Forms.Label();
            this.saleHeading = new System.Windows.Forms.Label();
            this.openBadge = new System.Windows.Forms.Label();
            this.saleDivider = new System.Windows.Forms.Panel();
            this.subtotal = new System.Windows.Forms.Label();
            this.salesTax = new System.Windows.Forms.Label();
            this.totalDivider = new System.Windows.Forms.Panel();
            this.totalDue = new System.Windows.Forms.Label();
            this.btnPayment = new System.Windows.Forms.Button();
            this.btnVoid = new System.Windows.Forms.Button();
            this.voidKey = new System.Windows.Forms.Label();
            this.SuspendLayout();
            this.header.SuspendLayout();
            this.workspace.SuspendLayout();
            this.catalog.SuspendLayout();
            this.sale.SuspendLayout();
            this.search.SuspendLayout();
            this.results.SuspendLayout();
            this.columnHeadings.SuspendLayout();
            this.saleDivider.SuspendLayout();
            this.totalDivider.SuspendLayout();
            // header
            this.header.Name = "header";
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Size = new System.Drawing.Size(1214, 72);
            this.header.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.header.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // breadcrumb
            this.breadcrumb.Name = "breadcrumb";
            this.breadcrumb.Location = new System.Drawing.Point(28, 0);
            this.breadcrumb.Size = new System.Drawing.Size(350, 72);
            this.breadcrumb.Text = "UMVC Canteen   /   Point of Sale";
            this.breadcrumb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.breadcrumb.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.breadcrumb.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // workspace
            this.workspace.Name = "workspace";
            this.workspace.Location = new System.Drawing.Point(28, 100);
            this.workspace.Size = new System.Drawing.Size(1158, 832);
            this.workspace.ColumnCount = 2;
            this.workspace.RowCount = 1;
            this.workspace.Margin = new System.Windows.Forms.Padding(0);
            this.workspace.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.workspace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61.65F));
            this.workspace.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.35F));
            this.workspace.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // catalog
            this.catalog.Name = "catalog";
            this.catalog.Location = new System.Drawing.Point(0, 0);
            this.catalog.Size = new System.Drawing.Size(702, 832);
            this.catalog.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.catalog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.catalog.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            // sale
            this.sale.Name = "sale";
            this.sale.Location = new System.Drawing.Point(0, 0);
            this.sale.Size = new System.Drawing.Size(432, 832);
            this.sale.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.sale.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sale.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            // title
            this.title.Name = "title";
            this.title.Location = new System.Drawing.Point(0, 0);
            this.title.Size = new System.Drawing.Size(500, 48);
            this.title.Text = "Point of Sale";
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.title.Font = new System.Drawing.Font("Poppins", 27F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // instruction
            this.instruction.Name = "instruction";
            this.instruction.Location = new System.Drawing.Point(0, 49);
            this.instruction.Size = new System.Drawing.Size(702, 26);
            this.instruction.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.instruction.AutoEllipsis = true;
            this.instruction.Text = "Scan a barcode or find a product to start a sale.";
            this.instruction.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.instruction.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.instruction.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            // search
            this.search.Name = "search";
            this.search.Location = new System.Drawing.Point(0, 86);
            this.search.Size = new System.Drawing.Size(702, 51);
            this.search.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.search.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // searchIcon
            this.searchIcon.Name = "searchIcon";
            this.searchIcon.Location = new System.Drawing.Point(14, 16);
            this.searchIcon.Size = new System.Drawing.Size(19, 19);
            this.searchIcon.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.PosSearchIcon;
            this.searchIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.searchIcon.TabStop = false;
            // searchInput
            this.searchInput.Name = "searchInput";
            this.searchInput.Location = new System.Drawing.Point(43, 15);
            this.searchInput.Size = new System.Drawing.Size(600, 24);
            this.searchInput.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.searchInput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.searchInput.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular);
            this.searchInput.AccessibleName = "Scan a barcode or search by name or SKU";
            // searchKey
            this.searchKey.Name = "searchKey";
            this.searchKey.Location = new System.Drawing.Point(660, 14);
            this.searchKey.Size = new System.Drawing.Size(27, 23);
            this.searchKey.Text = "F2";
            this.searchKey.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.searchKey.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
            this.searchKey.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.searchKey.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.searchKey.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            // categoryPickerBox
            this.categoryPickerBox.Name = "categoryPickerBox";
            this.categoryPickerBox.Location = new System.Drawing.Point(0, 151);
            this.categoryPickerBox.Size = new System.Drawing.Size(224, 36);
            this.categoryPickerBox.BackColor = System.Drawing.Color.White;
            // categoryPicker
            this.categoryPicker.Name = "categoryPicker";
            this.categoryPicker.AccessibleName = "Filter products by category";
            this.categoryPicker.Location = new System.Drawing.Point(8, 6);
            this.categoryPicker.Size = new System.Drawing.Size(208, 24);
            this.categoryPicker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.categoryPicker.DropDownWidth = 280;
            this.categoryPicker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.categoryPicker.BackColor = System.Drawing.Color.White;
            this.categoryPicker.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.categoryPicker.Font = new System.Drawing.Font("Segoe UI", 10F);
            // catalogHeading
            this.catalogHeading.Name = "catalogHeading";
            this.catalogHeading.Location = new System.Drawing.Point(0, 194);
            this.catalogHeading.Size = new System.Drawing.Size(240, 40);
            this.catalogHeading.Text = "Product catalog";
            this.catalogHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.catalogHeading.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.catalogHeading.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // results
            this.results.Name = "results";
            this.results.Location = new System.Drawing.Point(0, 234);
            this.results.Size = new System.Drawing.Size(702, 384);
            this.results.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.results.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // columnHeadings
            this.columnHeadings.Name = "columnHeadings";
            this.columnHeadings.Location = new System.Drawing.Point(0, 0);
            this.columnHeadings.Size = new System.Drawing.Size(702, 34);
            this.columnHeadings.ColumnCount = 6;
            this.columnHeadings.RowCount = 1;
            this.columnHeadings.Margin = new System.Windows.Forms.Padding(0);
            this.columnHeadings.Dock = System.Windows.Forms.DockStyle.Top;
            this.columnHeadings.BackColor = System.Drawing.Color.FromArgb(240, 237, 230);
            this.columnHeadings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.columnHeadings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16F));
            this.columnHeadings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.columnHeadings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.columnHeadings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 9F));
            this.columnHeadings.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12F));
            this.columnHeadings.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // columnProduct
            this.columnProduct.Name = "columnProduct";
            this.columnProduct.Location = new System.Drawing.Point(0, 0);
            this.columnProduct.Size = new System.Drawing.Size(100, 34);
            this.columnProduct.Text = "Product";
            this.columnProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.columnProduct.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.columnProduct.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.columnProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columnProduct.Margin = new System.Windows.Forms.Padding(0);
            this.columnProduct.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            // columnCode
            this.columnCode.Name = "columnCode";
            this.columnCode.Location = new System.Drawing.Point(0, 0);
            this.columnCode.Size = new System.Drawing.Size(100, 34);
            this.columnCode.Text = "SKU";
            this.columnCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.columnCode.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.columnCode.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.columnCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columnCode.Margin = new System.Windows.Forms.Padding(0);
            this.columnCode.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            // columnBarcode
            this.columnBarcode.Name = "columnBarcode";
            this.columnBarcode.Location = new System.Drawing.Point(0, 0);
            this.columnBarcode.Size = new System.Drawing.Size(100, 34);
            this.columnBarcode.Text = "Barcode";
            this.columnBarcode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.columnBarcode.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.columnBarcode.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.columnBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columnBarcode.Margin = new System.Windows.Forms.Padding(0);
            this.columnBarcode.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            // columnPrice
            this.columnPrice.Name = "columnPrice";
            this.columnPrice.Location = new System.Drawing.Point(0, 0);
            this.columnPrice.Size = new System.Drawing.Size(100, 34);
            this.columnPrice.Text = "Price";
            this.columnPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.columnPrice.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.columnPrice.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.columnPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columnPrice.Margin = new System.Windows.Forms.Padding(0);
            this.columnPrice.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            // columnStock
            this.columnStock.Name = "columnStock";
            this.columnStock.Location = new System.Drawing.Point(0, 0);
            this.columnStock.Size = new System.Drawing.Size(100, 34);
            this.columnStock.Text = "Stock";
            this.columnStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.columnStock.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.columnStock.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.columnStock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columnStock.Margin = new System.Windows.Forms.Padding(0);
            this.columnStock.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            // columnAdd
            this.columnAdd.Name = "columnAdd";
            this.columnAdd.Location = new System.Drawing.Point(0, 0);
            this.columnAdd.Size = new System.Drawing.Size(100, 34);
            this.columnAdd.Text = "Add";
            this.columnAdd.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.columnAdd.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.columnAdd.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.columnAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.columnAdd.Margin = new System.Windows.Forms.Padding(0);
            this.columnAdd.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            // shortcuts
            this.shortcuts.Name = "shortcuts";
            this.shortcuts.Location = new System.Drawing.Point(0, 627);
            this.shortcuts.Size = new System.Drawing.Size(380, 32);
            this.shortcuts.Text = "F2  Search   ·   F4  Scan   ·   F9  Void";
            this.shortcuts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.shortcuts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.shortcuts.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            // saleHeading
            this.saleHeading.Name = "saleHeading";
            this.saleHeading.Location = new System.Drawing.Point(22, 18);
            this.saleHeading.Size = new System.Drawing.Size(215, 45);
            this.saleHeading.Text = "Current sale";
            this.saleHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.saleHeading.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.saleHeading.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // openBadge
            this.openBadge.Name = "openBadge";
            this.openBadge.Location = new System.Drawing.Point(364, 26);
            this.openBadge.Size = new System.Drawing.Size(46, 23);
            this.openBadge.Text = "OPEN";
            this.openBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.openBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
            this.openBadge.ForeColor = System.Drawing.Color.FromArgb(38, 99, 68);
            this.openBadge.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.openBadge.BackColor = System.Drawing.Color.FromArgb(231, 242, 233);
            // saleDivider
            this.saleDivider.Name = "saleDivider";
            this.saleDivider.Location = new System.Drawing.Point(22, 100);
            this.saleDivider.Size = new System.Drawing.Size(388, 1);
            this.saleDivider.BackColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.saleDivider.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // subtotal
            this.subtotal.Name = "subtotal";
            this.subtotal.Location = new System.Drawing.Point(22, 569);
            this.subtotal.Size = new System.Drawing.Size(250, 30);
            this.subtotal.Text = "Subtotal";
            this.subtotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.subtotal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.subtotal.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.subtotal.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // salesTax
            this.salesTax.Name = "salesTax";
            this.salesTax.Location = new System.Drawing.Point(22, 600);
            this.salesTax.Size = new System.Drawing.Size(250, 30);
            this.salesTax.Text = "Sales tax (8%)";
            this.salesTax.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.salesTax.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.salesTax.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.salesTax.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // totalDivider
            this.totalDivider.Name = "totalDivider";
            this.totalDivider.Location = new System.Drawing.Point(22, 641);
            this.totalDivider.Size = new System.Drawing.Size(388, 1);
            this.totalDivider.BackColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.totalDivider.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // totalDue
            this.totalDue.Name = "totalDue";
            this.totalDue.Location = new System.Drawing.Point(22, 653);
            this.totalDue.Size = new System.Drawing.Size(190, 43);
            this.totalDue.Text = "Total due";
            this.totalDue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.totalDue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.totalDue.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.totalDue.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            // btnPayment
            this.btnPayment.Name = "btnPayment";
            this.btnPayment.Location = new System.Drawing.Point(22, 707);
            this.btnPayment.Size = new System.Drawing.Size(388, 48);
            this.btnPayment.Text = "  Confirm payment";
            this.btnPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayment.FlatAppearance.BorderSize = 0;
            this.btnPayment.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.btnPayment.UseVisualStyleBackColor = false;
            this.btnPayment.BackColor = System.Drawing.Color.FromArgb(255, 216, 95);
            this.btnPayment.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.btnPayment.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.btnPayment.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.PosArrowIcon;
            this.btnPayment.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // btnVoid
            this.btnVoid.Name = "btnVoid";
            this.btnVoid.Location = new System.Drawing.Point(19, 769);
            this.btnVoid.Size = new System.Drawing.Size(100, 40);
            this.btnVoid.Text = "Void sale";
            this.btnVoid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoid.FlatAppearance.BorderSize = 0;
            this.btnVoid.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.btnVoid.UseVisualStyleBackColor = false;
            this.btnVoid.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnVoid.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.btnVoid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVoid.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            // voidKey
            this.voidKey.Name = "voidKey";
            this.voidKey.Location = new System.Drawing.Point(383, 777);
            this.voidKey.Size = new System.Drawing.Size(27, 23);
            this.voidKey.Text = "F9";
            this.voidKey.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.voidKey.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular);
            this.voidKey.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.voidKey.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.voidKey.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Controls.Add(this.header);
            this.header.Controls.Add(this.breadcrumb);
            this.Controls.Add(this.workspace);
            this.workspace.Controls.Add(this.catalog, 0, 0);
            this.workspace.Controls.Add(this.sale, 1, 0);
            this.catalog.Controls.Add(this.title);
            this.catalog.Controls.Add(this.instruction);
            this.catalog.Controls.Add(this.search);
            this.search.Controls.Add(this.searchIcon);
            this.search.Controls.Add(this.searchInput);
            this.search.Controls.Add(this.searchKey);
            this.catalog.Controls.Add(this.categoryPickerBox);
            this.categoryPickerBox.Controls.Add(this.categoryPicker);
            this.catalog.Controls.Add(this.catalogHeading);
            this.catalog.Controls.Add(this.results);
            this.results.Controls.Add(this.columnHeadings);
            this.columnHeadings.Controls.Add(this.columnProduct, 0, 0);
            this.columnHeadings.Controls.Add(this.columnCode, 1, 0);
            this.columnHeadings.Controls.Add(this.columnBarcode, 2, 0);
            this.columnHeadings.Controls.Add(this.columnPrice, 3, 0);
            this.columnHeadings.Controls.Add(this.columnStock, 4, 0);
            this.columnHeadings.Controls.Add(this.columnAdd, 5, 0);
            this.catalog.Controls.Add(this.shortcuts);
            this.sale.Controls.Add(this.saleHeading);
            this.sale.Controls.Add(this.openBadge);
            this.sale.Controls.Add(this.saleDivider);
            this.sale.Controls.Add(this.subtotal);
            this.sale.Controls.Add(this.salesTax);
            this.sale.Controls.Add(this.totalDivider);
            this.sale.Controls.Add(this.totalDue);
            this.sale.Controls.Add(this.btnPayment);
            this.sale.Controls.Add(this.btnVoid);
            this.sale.Controls.Add(this.voidKey);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(780, 790);
            this.Size = new System.Drawing.Size(1214, 960);
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.Name = "ucAdminPointOfSale";
            this.totalDivider.ResumeLayout(false);
            this.saleDivider.ResumeLayout(false);
            this.columnHeadings.ResumeLayout(false);
            this.results.ResumeLayout(false);
            this.search.ResumeLayout(false);
            this.sale.ResumeLayout(false);
            this.catalog.ResumeLayout(false);
            this.workspace.ResumeLayout(false);
            this.header.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label breadcrumb;
        private System.Windows.Forms.TableLayoutPanel workspace;
        private System.Windows.Forms.Panel catalog;
        private System.Windows.Forms.Panel sale;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label instruction;
        private System.Windows.Forms.Panel search;
        private System.Windows.Forms.PictureBox searchIcon;
        private System.Windows.Forms.TextBox searchInput;
        private System.Windows.Forms.Label searchKey;
        private System.Windows.Forms.Panel categoryPickerBox;
        private global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox categoryPicker;
        private System.Windows.Forms.Label catalogHeading;
        private System.Windows.Forms.Panel results;
        private System.Windows.Forms.TableLayoutPanel columnHeadings;
        private System.Windows.Forms.Label columnProduct;
        private System.Windows.Forms.Label columnCode;
        private System.Windows.Forms.Label columnBarcode;
        private System.Windows.Forms.Label columnPrice;
        private System.Windows.Forms.Label columnStock;
        private System.Windows.Forms.Label columnAdd;
        private System.Windows.Forms.Label shortcuts;
        private System.Windows.Forms.Label saleHeading;
        private System.Windows.Forms.Label openBadge;
        private System.Windows.Forms.Panel saleDivider;
        private System.Windows.Forms.Label subtotal;
        private System.Windows.Forms.Label salesTax;
        private System.Windows.Forms.Panel totalDivider;
        private System.Windows.Forms.Label totalDue;
        private System.Windows.Forms.Button btnPayment;
        private System.Windows.Forms.Button btnVoid;
        private System.Windows.Forms.Label voidKey;
    }

}
