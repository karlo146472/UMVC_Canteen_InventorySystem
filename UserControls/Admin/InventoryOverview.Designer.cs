namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    partial class InventoryOverview
    {
        private System.Windows.Forms.DataGridViewTextBoxColumn productsProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn productsCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn productsCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn productsUnitprice;
        private System.Windows.Forms.DataGridViewTextBoxColumn productsCostprice;
        private System.Windows.Forms.DataGridViewTextBoxColumn productsOnhand;
        private System.Windows.Forms.DataGridViewTextBoxColumn productsCritical;
        private System.Windows.Forms.DataGridViewTextBoxColumn productsStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn productsAction;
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
            this.heading = new System.Windows.Forms.Label();
            this.subtitle = new System.Windows.Forms.Label();
            this.addProduct = new System.Windows.Forms.Button();
            this.metrics = new System.Windows.Forms.TableLayoutPanel();
            this.activeCard = new System.Windows.Forms.Panel();
            this.activeTitle = new System.Windows.Forms.Label();
            this.activeValue = new System.Windows.Forms.Label();
            this.unitsCard = new System.Windows.Forms.Panel();
            this.unitsTitle = new System.Windows.Forms.Label();
            this.unitsValue = new System.Windows.Forms.Label();
            this.criticalCard = new System.Windows.Forms.Panel();
            this.criticalTitle = new System.Windows.Forms.Label();
            this.criticalValue = new System.Windows.Forms.Label();
            this.emptyCard = new System.Windows.Forms.Panel();
            this.emptyTitle = new System.Windows.Forms.Label();
            this.emptyValue = new System.Windows.Forms.Label();
            this.searchField = new System.Windows.Forms.Panel();
            this.searchBox = new System.Windows.Forms.Panel();
            this.search = new System.Windows.Forms.TextBox();
            this.categoryFilterHolder = new System.Windows.Forms.Panel();
            this.categoryFilterBox = new System.Windows.Forms.Panel();
            this.categoryFilter = new System.Windows.Forms.ComboBox();
            this.stockFilterHolder = new System.Windows.Forms.Panel();
            this.stockFilterBox = new System.Windows.Forms.Panel();
            this.stockFilter = new System.Windows.Forms.ComboBox();
            this.productsFrame = new System.Windows.Forms.Panel();
            this.products = new System.Windows.Forms.DataGridView();
            this.editProduct = new System.Windows.Forms.Button();
            this.stockOperations = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.header.SuspendLayout();
            this.metrics.SuspendLayout();
            this.activeCard.SuspendLayout();
            this.unitsCard.SuspendLayout();
            this.criticalCard.SuspendLayout();
            this.emptyCard.SuspendLayout();
            this.searchField.SuspendLayout();
            this.searchBox.SuspendLayout();
            this.categoryFilterHolder.SuspendLayout();
            this.categoryFilterBox.SuspendLayout();
            this.stockFilterHolder.SuspendLayout();
            this.stockFilterBox.SuspendLayout();
            this.productsFrame.SuspendLayout();
            // header
            this.header.Name = "header";
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Size = new System.Drawing.Size(1214, 72);
            this.header.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.header.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // breadcrumb
            this.breadcrumb.Name = "breadcrumb";
            this.breadcrumb.Location = new System.Drawing.Point(28, 0);
            this.breadcrumb.Size = new System.Drawing.Size(400, 72);
            this.breadcrumb.Text = "UMVC Canteen   /   Inventory";
            this.breadcrumb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.breadcrumb.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.breadcrumb.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // heading
            this.heading.Name = "heading";
            this.heading.Location = new System.Drawing.Point(28, 99);
            this.heading.Size = new System.Drawing.Size(460, 50);
            this.heading.Text = "Product inventory";
            this.heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.heading.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.heading.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // subtitle
            this.subtitle.Name = "subtitle";
            this.subtitle.Location = new System.Drawing.Point(28, 147);
            this.subtitle.Size = new System.Drawing.Size(660, 31);
            this.subtitle.Text = "Monitor stock levels, product details, and reorder thresholds.";
            this.subtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.subtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.subtitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            // addProduct
            this.addProduct.Name = "addProduct";
            this.addProduct.Location = new System.Drawing.Point(1067, 113);
            this.addProduct.Size = new System.Drawing.Size(119, 43);
            this.addProduct.Text = "＋ Add product";
            this.addProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addProduct.FlatAppearance.BorderSize = 0;
            this.addProduct.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.addProduct.UseVisualStyleBackColor = false;
            this.addProduct.BackColor = System.Drawing.Color.FromArgb(255, 216, 95);
            this.addProduct.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.addProduct.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.addProduct.Click += new System.EventHandler(this.OpenAdd);
            // metrics
            this.metrics.Name = "metrics";
            this.metrics.Location = new System.Drawing.Point(28, 187);
            this.metrics.Size = new System.Drawing.Size(1158, 92);
            this.metrics.ColumnCount = 4;
            this.metrics.RowCount = 1;
            this.metrics.Margin = new System.Windows.Forms.Padding(0);
            this.metrics.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metrics.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // activeCard
            this.activeCard.Name = "activeCard";
            this.activeCard.Location = new System.Drawing.Point(0, 0);
            this.activeCard.Size = new System.Drawing.Size(280, 92);
            this.activeCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.activeCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.activeCard.Margin = new System.Windows.Forms.Padding(0, 0, 7, 0);
            // activeTitle
            this.activeTitle.Name = "activeTitle";
            this.activeTitle.Location = new System.Drawing.Point(17, 11);
            this.activeTitle.Size = new System.Drawing.Size(247, 29);
            this.activeTitle.Text = "Active products";
            this.activeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.activeTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.activeTitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.activeTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // activeValue
            this.activeValue.Name = "activeValue";
            this.activeValue.Location = new System.Drawing.Point(17, 40);
            this.activeValue.Size = new System.Drawing.Size(247, 39);
            this.activeValue.Text = "";
            this.activeValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.activeValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.activeValue.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.activeValue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // unitsCard
            this.unitsCard.Name = "unitsCard";
            this.unitsCard.Location = new System.Drawing.Point(0, 0);
            this.unitsCard.Size = new System.Drawing.Size(280, 92);
            this.unitsCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.unitsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.unitsCard.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            // unitsTitle
            this.unitsTitle.Name = "unitsTitle";
            this.unitsTitle.Location = new System.Drawing.Point(17, 11);
            this.unitsTitle.Size = new System.Drawing.Size(247, 29);
            this.unitsTitle.Text = "Units on hand";
            this.unitsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.unitsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.unitsTitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.unitsTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // unitsValue
            this.unitsValue.Name = "unitsValue";
            this.unitsValue.Location = new System.Drawing.Point(17, 40);
            this.unitsValue.Size = new System.Drawing.Size(247, 39);
            this.unitsValue.Text = "";
            this.unitsValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.unitsValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.unitsValue.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.unitsValue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // criticalCard
            this.criticalCard.Name = "criticalCard";
            this.criticalCard.Location = new System.Drawing.Point(0, 0);
            this.criticalCard.Size = new System.Drawing.Size(280, 92);
            this.criticalCard.BackColor = System.Drawing.Color.FromArgb(255, 244, 206);
            this.criticalCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.criticalCard.Margin = new System.Windows.Forms.Padding(7, 0, 7, 0);
            // criticalTitle
            this.criticalTitle.Name = "criticalTitle";
            this.criticalTitle.Location = new System.Drawing.Point(17, 11);
            this.criticalTitle.Size = new System.Drawing.Size(247, 29);
            this.criticalTitle.Text = "At or below critical";
            this.criticalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.criticalTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.criticalTitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.criticalTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // criticalValue
            this.criticalValue.Name = "criticalValue";
            this.criticalValue.Location = new System.Drawing.Point(17, 40);
            this.criticalValue.Size = new System.Drawing.Size(247, 39);
            this.criticalValue.Text = "";
            this.criticalValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.criticalValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.criticalValue.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.criticalValue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // emptyCard
            this.emptyCard.Name = "emptyCard";
            this.emptyCard.Location = new System.Drawing.Point(0, 0);
            this.emptyCard.Size = new System.Drawing.Size(280, 92);
            this.emptyCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.emptyCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.emptyCard.Margin = new System.Windows.Forms.Padding(7, 0, 0, 0);
            // emptyTitle
            this.emptyTitle.Name = "emptyTitle";
            this.emptyTitle.Location = new System.Drawing.Point(17, 11);
            this.emptyTitle.Size = new System.Drawing.Size(247, 29);
            this.emptyTitle.Text = "Out of stock";
            this.emptyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.emptyTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.emptyTitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.emptyTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // emptyValue
            this.emptyValue.Name = "emptyValue";
            this.emptyValue.Location = new System.Drawing.Point(17, 40);
            this.emptyValue.Size = new System.Drawing.Size(247, 39);
            this.emptyValue.Text = "";
            this.emptyValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.emptyValue.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.emptyValue.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.emptyValue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // searchField
            this.searchField.Name = "searchField";
            this.searchField.Location = new System.Drawing.Point(28, 297);
            this.searchField.Size = new System.Drawing.Size(365, 45);
            this.searchField.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            // searchBox
            this.searchBox.Name = "searchBox";
            this.searchBox.Location = new System.Drawing.Point(0, 0);
            this.searchBox.Size = new System.Drawing.Size(365, 45);
            this.searchBox.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.searchBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // search
            this.search.Name = "search";
            this.search.Location = new System.Drawing.Point(11, 12);
            this.search.Size = new System.Drawing.Size(343, 24);
            this.search.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.search.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.search.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.search.AccessibleName = "Search by product name or code";
            this.search.BorderStyle = System.Windows.Forms.BorderStyle.None;
            // categoryFilterHolder
            this.categoryFilterHolder.Name = "categoryFilterHolder";
            this.categoryFilterHolder.Location = new System.Drawing.Point(923, 297);
            this.categoryFilterHolder.Size = new System.Drawing.Size(128, 45);
            this.categoryFilterHolder.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.categoryFilterHolder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            // categoryFilterBox
            this.categoryFilterBox.Name = "categoryFilterBox";
            this.categoryFilterBox.Location = new System.Drawing.Point(0, 0);
            this.categoryFilterBox.Size = new System.Drawing.Size(128, 45);
            this.categoryFilterBox.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.categoryFilterBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // categoryFilter
            this.categoryFilter.Name = "categoryFilter";
            this.categoryFilter.Location = new System.Drawing.Point(11, 12);
            this.categoryFilter.Size = new System.Drawing.Size(106, 24);
            this.categoryFilter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.categoryFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.categoryFilter.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.categoryFilter.AccessibleName = "All categories";
            this.categoryFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.categoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // stockFilterHolder
            this.stockFilterHolder.Name = "stockFilterHolder";
            this.stockFilterHolder.Location = new System.Drawing.Point(1055, 297);
            this.stockFilterHolder.Size = new System.Drawing.Size(128, 45);
            this.stockFilterHolder.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.stockFilterHolder.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            // stockFilterBox
            this.stockFilterBox.Name = "stockFilterBox";
            this.stockFilterBox.Location = new System.Drawing.Point(0, 0);
            this.stockFilterBox.Size = new System.Drawing.Size(128, 45);
            this.stockFilterBox.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.stockFilterBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // stockFilter
            this.stockFilter.Name = "stockFilter";
            this.stockFilter.Location = new System.Drawing.Point(11, 12);
            this.stockFilter.Size = new System.Drawing.Size(106, 24);
            this.stockFilter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.stockFilter.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.stockFilter.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.stockFilter.AccessibleName = "All stock levels";
            this.stockFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.stockFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // productsFrame
            this.productsFrame.Name = "productsFrame";
            this.productsFrame.Location = new System.Drawing.Point(28, 359);
            this.productsFrame.Size = new System.Drawing.Size(1158, 322);
            this.productsFrame.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.productsFrame.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // products
            this.productsProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productsProduct.Name = "productsProduct";
            this.productsProduct.HeaderText = "Product";
            this.productsProduct.FillWeight = 18F;
            this.products.Columns.Add(this.productsProduct);
            this.productsCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productsCode.Name = "productsCode";
            this.productsCode.HeaderText = "Code";
            this.productsCode.FillWeight = 10F;
            this.products.Columns.Add(this.productsCode);
            this.productsCategory = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productsCategory.Name = "productsCategory";
            this.productsCategory.HeaderText = "Category";
            this.productsCategory.FillWeight = 12F;
            this.products.Columns.Add(this.productsCategory);
            this.productsUnitprice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productsUnitprice.Name = "productsUnitprice";
            this.productsUnitprice.HeaderText = "Unit price";
            this.productsUnitprice.FillWeight = 10F;
            this.products.Columns.Add(this.productsUnitprice);
            this.productsCostprice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productsCostprice.Name = "productsCostprice";
            this.productsCostprice.HeaderText = "Cost price";
            this.productsCostprice.FillWeight = 10F;
            this.products.Columns.Add(this.productsCostprice);
            this.productsOnhand = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productsOnhand.Name = "productsOnhand";
            this.productsOnhand.HeaderText = "On hand";
            this.productsOnhand.FillWeight = 9F;
            this.products.Columns.Add(this.productsOnhand);
            this.productsCritical = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productsCritical.Name = "productsCritical";
            this.productsCritical.HeaderText = "Critical";
            this.productsCritical.FillWeight = 9F;
            this.products.Columns.Add(this.productsCritical);
            this.productsStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productsStatus.Name = "productsStatus";
            this.productsStatus.HeaderText = "Status";
            this.productsStatus.FillWeight = 12F;
            this.products.Columns.Add(this.productsStatus);
            this.productsAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productsAction.Name = "productsAction";
            this.productsAction.HeaderText = "Action";
            this.productsAction.FillWeight = 10F;
            this.products.Columns.Add(this.productsAction);
            this.products.Name = "products";
            this.products.Dock = System.Windows.Forms.DockStyle.Fill;
            this.products.BackgroundColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.products.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.products.ReadOnly = true;
            this.products.AllowUserToAddRows = false;
            this.products.AllowUserToDeleteRows = false;
            this.products.AllowUserToResizeRows = false;
            this.products.RowHeadersVisible = false;
            this.products.MultiSelect = false;
            this.products.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.products.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.products.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.products.ColumnHeadersHeight = 35;
            this.products.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.products.EnableHeadersVisualStyles = false;
            this.products.GridColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.products.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 237, 230);
            this.products.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.products.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.products.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            // editProduct
            this.editProduct.Name = "editProduct";
            this.editProduct.Location = new System.Drawing.Point(890, 700);
            this.editProduct.Size = new System.Drawing.Size(146, 44);
            this.editProduct.Text = "  Edit product";
            this.editProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editProduct.FlatAppearance.BorderSize = 1;
            this.editProduct.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.editProduct.UseVisualStyleBackColor = false;
            this.editProduct.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.editProduct.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.editProduct.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.editProduct.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.InventoryEdit;
            this.editProduct.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.editProduct.Click += new System.EventHandler(this.OpenEdit);
            // stockOperations
            this.stockOperations.Name = "stockOperations";
            this.stockOperations.Location = new System.Drawing.Point(1050, 700);
            this.stockOperations.Size = new System.Drawing.Size(136, 44);
            this.stockOperations.Text = "Stock Operations";
            this.stockOperations.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.stockOperations.FlatAppearance.BorderSize = 1;
            this.stockOperations.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.stockOperations.UseVisualStyleBackColor = false;
            this.stockOperations.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.stockOperations.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.stockOperations.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.stockOperations.Click += new System.EventHandler(this.OpenStock);
            this.Controls.Add(this.header);
            this.header.Controls.Add(this.breadcrumb);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.subtitle);
            this.Controls.Add(this.addProduct);
            this.Controls.Add(this.metrics);
            this.metrics.Controls.Add(this.activeCard, 0, 0);
            this.activeCard.Controls.Add(this.activeTitle);
            this.activeCard.Controls.Add(this.activeValue);
            this.metrics.Controls.Add(this.unitsCard, 1, 0);
            this.unitsCard.Controls.Add(this.unitsTitle);
            this.unitsCard.Controls.Add(this.unitsValue);
            this.metrics.Controls.Add(this.criticalCard, 2, 0);
            this.criticalCard.Controls.Add(this.criticalTitle);
            this.criticalCard.Controls.Add(this.criticalValue);
            this.metrics.Controls.Add(this.emptyCard, 3, 0);
            this.emptyCard.Controls.Add(this.emptyTitle);
            this.emptyCard.Controls.Add(this.emptyValue);
            this.Controls.Add(this.searchField);
            this.searchField.Controls.Add(this.searchBox);
            this.searchBox.Controls.Add(this.search);
            this.Controls.Add(this.categoryFilterHolder);
            this.categoryFilterHolder.Controls.Add(this.categoryFilterBox);
            this.categoryFilterBox.Controls.Add(this.categoryFilter);
            this.Controls.Add(this.stockFilterHolder);
            this.stockFilterHolder.Controls.Add(this.stockFilterBox);
            this.stockFilterBox.Controls.Add(this.stockFilter);
            this.Controls.Add(this.productsFrame);
            this.productsFrame.Controls.Add(this.products);
            this.Controls.Add(this.editProduct);
            this.Controls.Add(this.stockOperations);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Name = "InventoryOverview";
            this.Size = new System.Drawing.Size(1214, 960);
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(755, 765);
            this.productsFrame.ResumeLayout(false);
            this.stockFilterBox.ResumeLayout(false);
            this.stockFilterHolder.ResumeLayout(false);
            this.categoryFilterBox.ResumeLayout(false);
            this.categoryFilterHolder.ResumeLayout(false);
            this.searchBox.ResumeLayout(false);
            this.searchField.ResumeLayout(false);
            this.emptyCard.ResumeLayout(false);
            this.criticalCard.ResumeLayout(false);
            this.unitsCard.ResumeLayout(false);
            this.activeCard.ResumeLayout(false);
            this.metrics.ResumeLayout(false);
            this.header.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label breadcrumb;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Label subtitle;
        private System.Windows.Forms.Button addProduct;
        private System.Windows.Forms.TableLayoutPanel metrics;
        private System.Windows.Forms.Panel activeCard;
        private System.Windows.Forms.Label activeTitle;
        private System.Windows.Forms.Label activeValue;
        private System.Windows.Forms.Panel unitsCard;
        private System.Windows.Forms.Label unitsTitle;
        private System.Windows.Forms.Label unitsValue;
        private System.Windows.Forms.Panel criticalCard;
        private System.Windows.Forms.Label criticalTitle;
        private System.Windows.Forms.Label criticalValue;
        private System.Windows.Forms.Panel emptyCard;
        private System.Windows.Forms.Label emptyTitle;
        private System.Windows.Forms.Label emptyValue;
        private System.Windows.Forms.Panel searchField;
        private System.Windows.Forms.Panel searchBox;
        private System.Windows.Forms.TextBox search;
        private System.Windows.Forms.Panel categoryFilterHolder;
        private System.Windows.Forms.Panel categoryFilterBox;
        private System.Windows.Forms.ComboBox categoryFilter;
        private System.Windows.Forms.Panel stockFilterHolder;
        private System.Windows.Forms.Panel stockFilterBox;
        private System.Windows.Forms.ComboBox stockFilter;
        private System.Windows.Forms.Panel productsFrame;
        private System.Windows.Forms.DataGridView products;
        private System.Windows.Forms.Button editProduct;
        private System.Windows.Forms.Button stockOperations;
    }

}
