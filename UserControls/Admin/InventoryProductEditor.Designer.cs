namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    partial class InventoryProductEditor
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
            this.heading = new System.Windows.Forms.Label();
            this.subtitle = new System.Windows.Forms.Label();
            this.cancel = new System.Windows.Forms.Button();
            this.save = new System.Windows.Forms.Button();
            this.editorColumns = new System.Windows.Forms.TableLayoutPanel();
            this.leftColumn = new System.Windows.Forms.Panel();
            this.rightColumn = new System.Windows.Forms.Panel();
            this.info = new System.Windows.Forms.Panel();
            this.infoTitle = new System.Windows.Forms.Label();
            this.identifiers = new System.Windows.Forms.TableLayoutPanel();
            this.codeField = new System.Windows.Forms.Panel();
            this.productNameField = new System.Windows.Forms.Panel();
            this.codeLabel = new System.Windows.Forms.Label();
            this.codeBox = new System.Windows.Forms.Panel();
            this.code = new System.Windows.Forms.TextBox();
            this.productNameLabel = new System.Windows.Forms.Label();
            this.productNameBox = new System.Windows.Forms.Panel();
            this.productName = new System.Windows.Forms.TextBox();
            this.sources = new System.Windows.Forms.TableLayoutPanel();
            this.categoryField = new System.Windows.Forms.Panel();
            this.barcodeField = new System.Windows.Forms.Panel();
            this.categoryLabel = new System.Windows.Forms.Label();
            this.addCategory = new System.Windows.Forms.Button();
            this.categoryBox = new System.Windows.Forms.Panel();
            this.category = new System.Windows.Forms.ComboBox();
            this.barcodeLabel = new System.Windows.Forms.Label();
            this.barcodeBox = new System.Windows.Forms.Panel();
            this.barcode = new System.Windows.Forms.TextBox();
            this.descriptionField = new System.Windows.Forms.Panel();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.descriptionBox = new System.Windows.Forms.Panel();
            this.description = new System.Windows.Forms.TextBox();
            this.imageCard = new System.Windows.Forms.Panel();
            this.imageTitle = new System.Windows.Forms.Label();
            this.imageNote = new System.Windows.Forms.Label();
            this.upload = new System.Windows.Forms.Button();
            this.pricing = new System.Windows.Forms.Panel();
            this.pricingTitle = new System.Windows.Forms.Label();
            this.managerBadge = new System.Windows.Forms.Label();
            this.prices = new System.Windows.Forms.TableLayoutPanel();
            this.unitField = new System.Windows.Forms.Panel();
            this.costField = new System.Windows.Forms.Panel();
            this.unitPriceLabel = new System.Windows.Forms.Label();
            this.unitPriceBox = new System.Windows.Forms.Panel();
            this.unitPrice = new System.Windows.Forms.TextBox();
            this.costPriceLabel = new System.Windows.Forms.Label();
            this.costPriceBox = new System.Windows.Forms.Panel();
            this.costPrice = new System.Windows.Forms.TextBox();
            this.settings = new System.Windows.Forms.Panel();
            this.settingsTitle = new System.Windows.Forms.Label();
            this.stockLabel = new System.Windows.Forms.Label();
            this.openingStockBox = new System.Windows.Forms.Panel();
            this.openingStock = new System.Windows.Forms.TextBox();
            this.thresholdField = new System.Windows.Forms.Panel();
            this.thresholdLabel = new System.Windows.Forms.Label();
            this.thresholdBox = new System.Windows.Forms.Panel();
            this.thresholdValue = new System.Windows.Forms.Label();
            this.afterCreation = new System.Windows.Forms.Panel();
            this.afterTitle = new System.Windows.Forms.Label();
            this.afterText = new System.Windows.Forms.Label();
            this.viewStock = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.header.SuspendLayout();
            this.editorColumns.SuspendLayout();
            this.leftColumn.SuspendLayout();
            this.rightColumn.SuspendLayout();
            this.info.SuspendLayout();
            this.identifiers.SuspendLayout();
            this.codeField.SuspendLayout();
            this.productNameField.SuspendLayout();
            this.codeBox.SuspendLayout();
            this.productNameBox.SuspendLayout();
            this.sources.SuspendLayout();
            this.categoryField.SuspendLayout();
            this.barcodeField.SuspendLayout();
            this.categoryBox.SuspendLayout();
            this.barcodeBox.SuspendLayout();
            this.descriptionField.SuspendLayout();
            this.descriptionBox.SuspendLayout();
            this.imageCard.SuspendLayout();
            this.pricing.SuspendLayout();
            this.prices.SuspendLayout();
            this.unitField.SuspendLayout();
            this.costField.SuspendLayout();
            this.unitPriceBox.SuspendLayout();
            this.costPriceBox.SuspendLayout();
            this.settings.SuspendLayout();
            this.thresholdField.SuspendLayout();
            this.thresholdBox.SuspendLayout();
            this.afterCreation.SuspendLayout();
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
            this.heading.Text = "Add product";
            this.heading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.heading.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.heading.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // subtitle
            this.subtitle.Name = "subtitle";
            this.subtitle.Location = new System.Drawing.Point(28, 147);
            this.subtitle.Size = new System.Drawing.Size(660, 31);
            this.subtitle.Text = "Create a catalog item and set its prices.";
            this.subtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.subtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.subtitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            // cancel
            this.cancel.Name = "cancel";
            this.cancel.Location = new System.Drawing.Point(982, 113);
            this.cancel.Size = new System.Drawing.Size(72, 43);
            this.cancel.Text = "Cancel";
            this.cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancel.FlatAppearance.BorderSize = 1;
            this.cancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.cancel.UseVisualStyleBackColor = false;
            this.cancel.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.cancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.cancel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.cancel.Click += new System.EventHandler(this.ReturnToInventory);
            // save
            this.save.Name = "save";
            this.save.Location = new System.Drawing.Point(1064, 113);
            this.save.Size = new System.Drawing.Size(122, 43);
            this.save.Text = "Create product";
            this.save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.save.FlatAppearance.BorderSize = 0;
            this.save.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.save.UseVisualStyleBackColor = false;
            this.save.BackColor = System.Drawing.Color.FromArgb(255, 216, 95);
            this.save.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.save.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            // editorColumns
            this.editorColumns.Name = "editorColumns";
            this.editorColumns.Location = new System.Drawing.Point(28, 187);
            this.editorColumns.Size = new System.Drawing.Size(1158, 540);
            this.editorColumns.ColumnCount = 2;
            this.editorColumns.RowCount = 1;
            this.editorColumns.Margin = new System.Windows.Forms.Padding(0);
            this.editorColumns.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.editorColumns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61.9F));
            this.editorColumns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.1F));
            this.editorColumns.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // leftColumn
            this.leftColumn.Name = "leftColumn";
            this.leftColumn.Location = new System.Drawing.Point(0, 0);
            this.leftColumn.Size = new System.Drawing.Size(710, 540);
            this.leftColumn.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.leftColumn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftColumn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            // rightColumn
            this.rightColumn.Name = "rightColumn";
            this.rightColumn.Location = new System.Drawing.Point(0, 0);
            this.rightColumn.Size = new System.Drawing.Size(432, 540);
            this.rightColumn.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.rightColumn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightColumn.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            // info
            this.info.Name = "info";
            this.info.Location = new System.Drawing.Point(0, 0);
            this.info.Size = new System.Drawing.Size(710, 305);
            this.info.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.info.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // infoTitle
            this.infoTitle.Name = "infoTitle";
            this.infoTitle.Location = new System.Drawing.Point(20, 15);
            this.infoTitle.Size = new System.Drawing.Size(350, 36);
            this.infoTitle.Text = "Product information";
            this.infoTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.infoTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.infoTitle.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // identifiers
            this.identifiers.Name = "identifiers";
            this.identifiers.Location = new System.Drawing.Point(20, 60);
            this.identifiers.Size = new System.Drawing.Size(670, 72);
            this.identifiers.ColumnCount = 2;
            this.identifiers.RowCount = 1;
            this.identifiers.Margin = new System.Windows.Forms.Padding(0);
            this.identifiers.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.identifiers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.identifiers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.identifiers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // codeField
            this.codeField.Name = "codeField";
            this.codeField.Location = new System.Drawing.Point(0, 0);
            this.codeField.Size = new System.Drawing.Size(329, 72);
            this.codeField.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.codeField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.codeField.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            // productNameField
            this.productNameField.Name = "productNameField";
            this.productNameField.Location = new System.Drawing.Point(0, 0);
            this.productNameField.Size = new System.Drawing.Size(329, 72);
            this.productNameField.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.productNameField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productNameField.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            // codeLabel
            this.codeLabel.Name = "codeLabel";
            this.codeLabel.Location = new System.Drawing.Point(0, 0);
            this.codeLabel.Size = new System.Drawing.Size(329, 22);
            this.codeLabel.Text = "Product code (SKU)";
            this.codeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.codeLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.codeLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // codeBox
            this.codeBox.Name = "codeBox";
            this.codeBox.Location = new System.Drawing.Point(0, 25);
            this.codeBox.Size = new System.Drawing.Size(329, 45);
            this.codeBox.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.codeBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // code
            this.code.Name = "code";
            this.code.Location = new System.Drawing.Point(11, 12);
            this.code.Size = new System.Drawing.Size(307, 24);
            this.code.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.code.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.code.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.code.AccessibleName = "Product code";
            this.code.BorderStyle = System.Windows.Forms.BorderStyle.None;
            // productNameLabel
            this.productNameLabel.Name = "productNameLabel";
            this.productNameLabel.Location = new System.Drawing.Point(0, 0);
            this.productNameLabel.Size = new System.Drawing.Size(329, 22);
            this.productNameLabel.Text = "Product name";
            this.productNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.productNameLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.productNameLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // productNameBox
            this.productNameBox.Name = "productNameBox";
            this.productNameBox.Location = new System.Drawing.Point(0, 25);
            this.productNameBox.Size = new System.Drawing.Size(329, 45);
            this.productNameBox.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.productNameBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // productName
            this.productName.Name = "productName";
            this.productName.Location = new System.Drawing.Point(11, 12);
            this.productName.Size = new System.Drawing.Size(307, 24);
            this.productName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.productName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.productName.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.productName.AccessibleName = "Product name";
            this.productName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            // sources
            this.sources.Name = "sources";
            this.sources.Location = new System.Drawing.Point(20, 139);
            this.sources.Size = new System.Drawing.Size(670, 72);
            this.sources.ColumnCount = 2;
            this.sources.RowCount = 1;
            this.sources.Margin = new System.Windows.Forms.Padding(0);
            this.sources.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.sources.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.sources.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.sources.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // categoryField
            this.categoryField.Name = "categoryField";
            this.categoryField.Location = new System.Drawing.Point(0, 0);
            this.categoryField.Size = new System.Drawing.Size(329, 72);
            this.categoryField.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.categoryField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.categoryField.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            // barcodeField
            this.barcodeField.Name = "barcodeField";
            this.barcodeField.Location = new System.Drawing.Point(0, 0);
            this.barcodeField.Size = new System.Drawing.Size(329, 72);
            this.barcodeField.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.barcodeField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.barcodeField.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            // categoryLabel
            this.categoryLabel.Name = "categoryLabel";
            this.categoryLabel.Location = new System.Drawing.Point(0, 0);
            this.categoryLabel.Size = new System.Drawing.Size(82, 22);
            this.categoryLabel.Text = "Category";
            this.categoryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.categoryLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.categoryLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // addCategory
            this.addCategory.Name = "addCategory";
            this.addCategory.Location = new System.Drawing.Point(216, 0);
            this.addCategory.Size = new System.Drawing.Size(113, 23);
            this.addCategory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.addCategory.Text = "+ Add category";
            this.addCategory.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.addCategory.ForeColor = System.Drawing.Color.FromArgb(156, 69, 28);
            this.addCategory.BackColor = System.Drawing.Color.White;
            this.addCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addCategory.FlatAppearance.BorderSize = 0;
            this.addCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            // categoryBox
            this.categoryBox.Name = "categoryBox";
            this.categoryBox.Location = new System.Drawing.Point(0, 25);
            this.categoryBox.Size = new System.Drawing.Size(329, 45);
            this.categoryBox.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.categoryBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // category
            this.category.Name = "category";
            this.category.Location = new System.Drawing.Point(11, 12);
            this.category.Size = new System.Drawing.Size(307, 24);
            this.category.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.category.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.category.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.category.AccessibleName = "Category";
            this.category.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.category.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // barcodeLabel
            this.barcodeLabel.Name = "barcodeLabel";
            this.barcodeLabel.Location = new System.Drawing.Point(0, 0);
            this.barcodeLabel.Size = new System.Drawing.Size(329, 22);
            this.barcodeLabel.Text = "Barcode (optional)";
            this.barcodeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.barcodeLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.barcodeLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // barcodeBox
            this.barcodeBox.Name = "barcodeBox";
            this.barcodeBox.Location = new System.Drawing.Point(0, 25);
            this.barcodeBox.Size = new System.Drawing.Size(329, 45);
            this.barcodeBox.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.barcodeBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // barcode
            this.barcode.Name = "barcode";
            this.barcode.Location = new System.Drawing.Point(11, 12);
            this.barcode.Size = new System.Drawing.Size(307, 24);
            this.barcode.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.barcode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.barcode.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.barcode.AccessibleName = "Barcode (optional)";
            this.barcode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            // descriptionField
            this.descriptionField.Name = "descriptionField";
            this.descriptionField.Location = new System.Drawing.Point(20, 218);
            this.descriptionField.Size = new System.Drawing.Size(670, 72);
            this.descriptionField.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.descriptionField.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // descriptionLabel
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Location = new System.Drawing.Point(0, 0);
            this.descriptionLabel.Size = new System.Drawing.Size(670, 22);
            this.descriptionLabel.Text = "Description";
            this.descriptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.descriptionLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.descriptionLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // descriptionBox
            this.descriptionBox.Name = "descriptionBox";
            this.descriptionBox.Location = new System.Drawing.Point(0, 25);
            this.descriptionBox.Size = new System.Drawing.Size(670, 45);
            this.descriptionBox.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.descriptionBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // description
            this.description.Name = "description";
            this.description.Location = new System.Drawing.Point(11, 12);
            this.description.Size = new System.Drawing.Size(648, 24);
            this.description.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.description.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.description.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.description.AccessibleName = "Description";
            this.description.BorderStyle = System.Windows.Forms.BorderStyle.None;
            // imageCard
            this.imageCard.Name = "imageCard";
            this.imageCard.Location = new System.Drawing.Point(0, 320);
            this.imageCard.Size = new System.Drawing.Size(710, 118);
            this.imageCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.imageCard.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // imageTitle
            this.imageTitle.Name = "imageTitle";
            this.imageTitle.Location = new System.Drawing.Point(20, 14);
            this.imageTitle.Size = new System.Drawing.Size(250, 32);
            this.imageTitle.Text = "Product image";
            this.imageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.imageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.imageTitle.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // imageNote
            this.imageNote.Name = "imageNote";
            this.imageNote.Location = new System.Drawing.Point(20, 58);
            this.imageNote.Size = new System.Drawing.Size(175, 34);
            this.imageNote.Text = "No image added";
            this.imageNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.imageNote.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.imageNote.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            // upload
            this.upload.Name = "upload";
            this.upload.Location = new System.Drawing.Point(575, 53);
            this.upload.Size = new System.Drawing.Size(115, 44);
            this.upload.Text = "Upload image";
            this.upload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.upload.FlatAppearance.BorderSize = 1;
            this.upload.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.upload.UseVisualStyleBackColor = false;
            this.upload.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.upload.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.upload.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            // pricing
            this.pricing.Name = "pricing";
            this.pricing.Location = new System.Drawing.Point(0, 0);
            this.pricing.Size = new System.Drawing.Size(432, 148);
            this.pricing.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pricing.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // pricingTitle
            this.pricingTitle.Name = "pricingTitle";
            this.pricingTitle.Location = new System.Drawing.Point(20, 15);
            this.pricingTitle.Size = new System.Drawing.Size(150, 34);
            this.pricingTitle.Text = "Pricing";
            this.pricingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.pricingTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.pricingTitle.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // managerBadge
            this.managerBadge.Name = "managerBadge";
            this.managerBadge.Location = new System.Drawing.Point(274, 22);
            this.managerBadge.Size = new System.Drawing.Size(138, 23);
            this.managerBadge.Text = "MANAGER ACCESS";
            this.managerBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.managerBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.managerBadge.ForeColor = System.Drawing.Color.FromArgb(156, 69, 28);
            this.managerBadge.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.managerBadge.BackColor = System.Drawing.Color.FromArgb(255, 244, 206);
            this.managerBadge.Visible = false;
            // prices
            this.prices.Name = "prices";
            this.prices.Location = new System.Drawing.Point(20, 60);
            this.prices.Size = new System.Drawing.Size(392, 70);
            this.prices.ColumnCount = 2;
            this.prices.RowCount = 1;
            this.prices.Margin = new System.Windows.Forms.Padding(0);
            this.prices.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.prices.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.prices.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.prices.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // unitField
            this.unitField.Name = "unitField";
            this.unitField.Location = new System.Drawing.Point(0, 0);
            this.unitField.Size = new System.Drawing.Size(190, 70);
            this.unitField.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.unitField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.unitField.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            // costField
            this.costField.Name = "costField";
            this.costField.Location = new System.Drawing.Point(0, 0);
            this.costField.Size = new System.Drawing.Size(190, 70);
            this.costField.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.costField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.costField.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            // unitPriceLabel
            this.unitPriceLabel.Name = "unitPriceLabel";
            this.unitPriceLabel.Location = new System.Drawing.Point(0, 0);
            this.unitPriceLabel.Size = new System.Drawing.Size(190, 22);
            this.unitPriceLabel.Text = "Unit price (₱)";
            this.unitPriceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.unitPriceLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.unitPriceLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // unitPriceBox
            this.unitPriceBox.Name = "unitPriceBox";
            this.unitPriceBox.Location = new System.Drawing.Point(0, 25);
            this.unitPriceBox.Size = new System.Drawing.Size(190, 45);
            this.unitPriceBox.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.unitPriceBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // unitPrice
            this.unitPrice.Name = "unitPrice";
            this.unitPrice.Location = new System.Drawing.Point(11, 12);
            this.unitPrice.Size = new System.Drawing.Size(168, 24);
            this.unitPrice.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.unitPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.unitPrice.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.unitPrice.AccessibleName = "Unit price (₱)";
            this.unitPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            // costPriceLabel
            this.costPriceLabel.Name = "costPriceLabel";
            this.costPriceLabel.Location = new System.Drawing.Point(0, 0);
            this.costPriceLabel.Size = new System.Drawing.Size(190, 22);
            this.costPriceLabel.Text = "Cost price (₱)";
            this.costPriceLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.costPriceLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.costPriceLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // costPriceBox
            this.costPriceBox.Name = "costPriceBox";
            this.costPriceBox.Location = new System.Drawing.Point(0, 25);
            this.costPriceBox.Size = new System.Drawing.Size(190, 45);
            this.costPriceBox.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.costPriceBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // costPrice
            this.costPrice.Name = "costPrice";
            this.costPrice.Location = new System.Drawing.Point(11, 12);
            this.costPrice.Size = new System.Drawing.Size(168, 24);
            this.costPrice.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.costPrice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.costPrice.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.costPrice.AccessibleName = "Cost price (₱)";
            this.costPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            // settings
            this.settings.Name = "settings";
            this.settings.Location = new System.Drawing.Point(0, 163);
            this.settings.Size = new System.Drawing.Size(432, 238);
            this.settings.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.settings.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // settingsTitle
            this.settingsTitle.Name = "settingsTitle";
            this.settingsTitle.Location = new System.Drawing.Point(20, 17);
            this.settingsTitle.Size = new System.Drawing.Size(270, 34);
            this.settingsTitle.Text = "Stock settings";
            this.settingsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.settingsTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.settingsTitle.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // stockLabel
            this.stockLabel.Name = "stockLabel";
            this.stockLabel.Location = new System.Drawing.Point(20, 57);
            this.stockLabel.Size = new System.Drawing.Size(260, 27);
            this.stockLabel.Text = "Stock on hand (units)";
            this.stockLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.stockLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.stockLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // openingStockBox
            this.openingStockBox.Name = "openingStockBox";
            this.openingStockBox.Location = new System.Drawing.Point(20, 88);
            this.openingStockBox.Size = new System.Drawing.Size(392, 45);
            this.openingStockBox.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.openingStockBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // openingStock
            this.openingStock.Name = "openingStock";
            this.openingStock.Location = new System.Drawing.Point(11, 12);
            this.openingStock.Size = new System.Drawing.Size(370, 24);
            this.openingStock.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.openingStock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.openingStock.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.openingStock.AccessibleName = "Stock on hand in units";
            this.openingStock.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.openingStock.Text = "0";
            // thresholdField
            this.thresholdField.Name = "thresholdField";
            this.thresholdField.Location = new System.Drawing.Point(20, 149);
            this.thresholdField.Size = new System.Drawing.Size(392, 70);
            this.thresholdField.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.thresholdField.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // thresholdLabel
            this.thresholdLabel.Name = "thresholdLabel";
            this.thresholdLabel.Location = new System.Drawing.Point(0, 0);
            this.thresholdLabel.Size = new System.Drawing.Size(392, 22);
            this.thresholdLabel.Text = "Critical stock level (automatic)";
            this.thresholdLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.thresholdLabel.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.thresholdLabel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            // thresholdBox
            this.thresholdBox.Name = "thresholdBox";
            this.thresholdBox.Location = new System.Drawing.Point(0, 25);
            this.thresholdBox.Size = new System.Drawing.Size(392, 45);
            this.thresholdBox.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.thresholdBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // threshold
            this.thresholdValue.Name = "thresholdValue";
            this.thresholdValue.Location = new System.Drawing.Point(11, 12);
            this.thresholdValue.Size = new System.Drawing.Size(370, 24);
            this.thresholdValue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.thresholdValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.thresholdValue.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.thresholdValue.AccessibleName = "Calculated critical stock level";
            // afterCreation
            this.afterCreation.Name = "afterCreation";
            this.afterCreation.Location = new System.Drawing.Point(0, 416);
            this.afterCreation.Size = new System.Drawing.Size(432, 120);
            this.afterCreation.BackColor = System.Drawing.Color.FromArgb(255, 244, 206);
            this.afterCreation.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // afterTitle
            this.afterTitle.Name = "afterTitle";
            this.afterTitle.Location = new System.Drawing.Point(20, 10);
            this.afterTitle.Size = new System.Drawing.Size(255, 27);
            this.afterTitle.Text = "Later stock changes";
            this.afterTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.afterTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.afterTitle.ForeColor = System.Drawing.Color.FromArgb(156, 69, 28);
            // afterText
            this.afterText.Name = "afterText";
            this.afterText.Location = new System.Drawing.Point(20, 36);
            this.afterText.Size = new System.Drawing.Size(392, 32);
            this.afterText.Text = "Use Stock operations for later receipts and adjustments.";
            this.afterText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.afterText.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.afterText.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.afterText.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            // viewStock
            this.viewStock.Name = "viewStock";
            this.viewStock.Location = new System.Drawing.Point(20, 73);
            this.viewStock.Size = new System.Drawing.Size(168, 36);
            this.viewStock.Text = "View stock operations";
            this.viewStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.viewStock.FlatAppearance.BorderSize = 1;
            this.viewStock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.viewStock.UseVisualStyleBackColor = false;
            this.viewStock.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.viewStock.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.viewStock.Click += new System.EventHandler(this.OpenStock);
            this.Controls.Add(this.header);
            this.header.Controls.Add(this.breadcrumb);
            this.Controls.Add(this.heading);
            this.Controls.Add(this.subtitle);
            this.Controls.Add(this.cancel);
            this.Controls.Add(this.save);
            this.Controls.Add(this.editorColumns);
            this.editorColumns.Controls.Add(this.leftColumn, 0, 0);
            this.editorColumns.Controls.Add(this.rightColumn, 1, 0);
            this.leftColumn.Controls.Add(this.info);
            this.info.Controls.Add(this.infoTitle);
            this.info.Controls.Add(this.identifiers);
            this.identifiers.Controls.Add(this.codeField, 0, 0);
            this.identifiers.Controls.Add(this.productNameField, 1, 0);
            this.codeField.Controls.Add(this.codeLabel);
            this.codeField.Controls.Add(this.codeBox);
            this.codeBox.Controls.Add(this.code);
            this.productNameField.Controls.Add(this.productNameLabel);
            this.productNameField.Controls.Add(this.productNameBox);
            this.productNameBox.Controls.Add(this.productName);
            this.info.Controls.Add(this.sources);
            this.sources.Controls.Add(this.categoryField, 0, 0);
            this.sources.Controls.Add(this.barcodeField, 1, 0);
            this.categoryField.Controls.Add(this.categoryLabel);
            this.categoryField.Controls.Add(this.addCategory);
            this.categoryField.Controls.Add(this.categoryBox);
            this.categoryBox.Controls.Add(this.category);
            this.barcodeField.Controls.Add(this.barcodeLabel);
            this.barcodeField.Controls.Add(this.barcodeBox);
            this.barcodeBox.Controls.Add(this.barcode);
            this.info.Controls.Add(this.descriptionField);
            this.descriptionField.Controls.Add(this.descriptionLabel);
            this.descriptionField.Controls.Add(this.descriptionBox);
            this.descriptionBox.Controls.Add(this.description);
            this.leftColumn.Controls.Add(this.imageCard);
            this.imageCard.Controls.Add(this.imageTitle);
            this.imageCard.Controls.Add(this.imageNote);
            this.imageCard.Controls.Add(this.upload);
            this.rightColumn.Controls.Add(this.pricing);
            this.pricing.Controls.Add(this.pricingTitle);
            this.pricing.Controls.Add(this.managerBadge);
            this.pricing.Controls.Add(this.prices);
            this.prices.Controls.Add(this.unitField, 0, 0);
            this.prices.Controls.Add(this.costField, 1, 0);
            this.unitField.Controls.Add(this.unitPriceLabel);
            this.unitField.Controls.Add(this.unitPriceBox);
            this.unitPriceBox.Controls.Add(this.unitPrice);
            this.costField.Controls.Add(this.costPriceLabel);
            this.costField.Controls.Add(this.costPriceBox);
            this.costPriceBox.Controls.Add(this.costPrice);
            this.rightColumn.Controls.Add(this.settings);
            this.settings.Controls.Add(this.settingsTitle);
            this.settings.Controls.Add(this.stockLabel);
            this.settings.Controls.Add(this.openingStockBox);
            this.openingStockBox.Controls.Add(this.openingStock);
            this.settings.Controls.Add(this.thresholdField);
            this.thresholdField.Controls.Add(this.thresholdLabel);
            this.thresholdField.Controls.Add(this.thresholdBox);
            this.thresholdBox.Controls.Add(this.thresholdValue);
            this.rightColumn.Controls.Add(this.afterCreation);
            this.afterCreation.Controls.Add(this.afterTitle);
            this.afterCreation.Controls.Add(this.afterText);
            this.afterCreation.Controls.Add(this.viewStock);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(247, 245, 240);
            this.Name = "InventoryProductEditor";
            this.Size = new System.Drawing.Size(1214, 960);
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(755, 765);
            this.afterCreation.ResumeLayout(false);
            this.thresholdBox.ResumeLayout(false);
            this.thresholdField.ResumeLayout(false);
            this.settings.ResumeLayout(false);
            this.costPriceBox.ResumeLayout(false);
            this.unitPriceBox.ResumeLayout(false);
            this.costField.ResumeLayout(false);
            this.unitField.ResumeLayout(false);
            this.prices.ResumeLayout(false);
            this.pricing.ResumeLayout(false);
            this.imageCard.ResumeLayout(false);
            this.descriptionBox.ResumeLayout(false);
            this.descriptionField.ResumeLayout(false);
            this.barcodeBox.ResumeLayout(false);
            this.categoryBox.ResumeLayout(false);
            this.barcodeField.ResumeLayout(false);
            this.categoryField.ResumeLayout(false);
            this.sources.ResumeLayout(false);
            this.productNameBox.ResumeLayout(false);
            this.codeBox.ResumeLayout(false);
            this.productNameField.ResumeLayout(false);
            this.codeField.ResumeLayout(false);
            this.identifiers.ResumeLayout(false);
            this.info.ResumeLayout(false);
            this.rightColumn.ResumeLayout(false);
            this.leftColumn.ResumeLayout(false);
            this.editorColumns.ResumeLayout(false);
            this.header.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label breadcrumb;
        private System.Windows.Forms.Label heading;
        private System.Windows.Forms.Label subtitle;
        private System.Windows.Forms.Button cancel;
        private System.Windows.Forms.Button save;
        private System.Windows.Forms.TableLayoutPanel editorColumns;
        private System.Windows.Forms.Panel leftColumn;
        private System.Windows.Forms.Panel rightColumn;
        private System.Windows.Forms.Panel info;
        private System.Windows.Forms.Label infoTitle;
        private System.Windows.Forms.TableLayoutPanel identifiers;
        private System.Windows.Forms.Panel codeField;
        private System.Windows.Forms.Panel productNameField;
        private System.Windows.Forms.Label codeLabel;
        private System.Windows.Forms.Panel codeBox;
        private System.Windows.Forms.TextBox code;
        private System.Windows.Forms.Label productNameLabel;
        private System.Windows.Forms.Panel productNameBox;
        private System.Windows.Forms.TextBox productName;
        private System.Windows.Forms.TableLayoutPanel sources;
        private System.Windows.Forms.Panel categoryField;
        private System.Windows.Forms.Panel barcodeField;
        private System.Windows.Forms.Label categoryLabel;
        private System.Windows.Forms.Button addCategory;
        private System.Windows.Forms.Panel categoryBox;
        private System.Windows.Forms.ComboBox category;
        private System.Windows.Forms.Label barcodeLabel;
        private System.Windows.Forms.Panel barcodeBox;
        private System.Windows.Forms.TextBox barcode;
        private System.Windows.Forms.Panel descriptionField;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Panel descriptionBox;
        private System.Windows.Forms.TextBox description;
        private System.Windows.Forms.Panel imageCard;
        private System.Windows.Forms.Label imageTitle;
        private System.Windows.Forms.Label imageNote;
        private System.Windows.Forms.Button upload;
        private System.Windows.Forms.Panel pricing;
        private System.Windows.Forms.Label pricingTitle;
        private System.Windows.Forms.Label managerBadge;
        private System.Windows.Forms.TableLayoutPanel prices;
        private System.Windows.Forms.Panel unitField;
        private System.Windows.Forms.Panel costField;
        private System.Windows.Forms.Label unitPriceLabel;
        private System.Windows.Forms.Panel unitPriceBox;
        private System.Windows.Forms.TextBox unitPrice;
        private System.Windows.Forms.Label costPriceLabel;
        private System.Windows.Forms.Panel costPriceBox;
        private System.Windows.Forms.TextBox costPrice;
        private System.Windows.Forms.Panel settings;
        private System.Windows.Forms.Label settingsTitle;
        private System.Windows.Forms.Label stockLabel;
        private System.Windows.Forms.Panel openingStockBox;
        private System.Windows.Forms.TextBox openingStock;
        private System.Windows.Forms.Panel thresholdField;
        private System.Windows.Forms.Label thresholdLabel;
        private System.Windows.Forms.Panel thresholdBox;
        private System.Windows.Forms.Label thresholdValue;
        private System.Windows.Forms.Panel afterCreation;
        private System.Windows.Forms.Label afterTitle;
        private System.Windows.Forms.Label afterText;
        private System.Windows.Forms.Button viewStock;
    }
}
