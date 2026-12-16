namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    partial class ClerkEditProductDialog
    {
        private System.ComponentModel.IContainer components = null;
        private UMVC_Canteen_InventorySystem.Utilities.RoundedCorners roundedCorners;
        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlInformation;
        private System.Windows.Forms.Panel pnlInformationSurface;
        private System.Windows.Forms.Label lblInformation;
        private System.Windows.Forms.Label lblProductCode;
        private System.Windows.Forms.TextBox txtProductCode;
        private System.Windows.Forms.Label lblCodeCategoryNote;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblUnit;
        private global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox cmbCategory;
        private System.Windows.Forms.TextBox txtSupplier;
        private global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox cmbUnit;
        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.TextBox txtBarcode;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Panel pnlImage;
        private System.Windows.Forms.Panel pnlImageSurface;
        private System.Windows.Forms.Label lblImage;
        private System.Windows.Forms.Label lblImageName;
        private System.Windows.Forms.Button btnChooseImage;
        private System.Windows.Forms.Panel pnlPricing;
        private System.Windows.Forms.Panel pnlPricingSurface;
        private System.Windows.Forms.Label lblPricing;
        private System.Windows.Forms.Label lblSellingPrice;
        private System.Windows.Forms.TextBox txtSellingPrice;
        private System.Windows.Forms.Label lblCostPrice;
        private System.Windows.Forms.TextBox txtCostPrice;
        private System.Windows.Forms.Panel pnlStock;
        private System.Windows.Forms.Panel pnlStockSurface;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblOnHand;
        private System.Windows.Forms.Label lblOnHandValue;
        private System.Windows.Forms.Label lblCriticalStock;
        private System.Windows.Forms.TextBox txtCriticalStockValue;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;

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
            this.roundedCorners = new UMVC_Canteen_InventorySystem.Utilities.RoundedCorners(this.components);
            this.lblHeading = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.pnlInformation = new System.Windows.Forms.Panel();
            this.pnlInformationSurface = new System.Windows.Forms.Panel();
            this.lblInformation = new System.Windows.Forms.Label();
            this.lblProductCode = new System.Windows.Forms.Label();
            this.txtProductCode = new System.Windows.Forms.TextBox();
            this.lblCodeCategoryNote = new System.Windows.Forms.Label();
            this.lblProductName = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.lblUnit = new System.Windows.Forms.Label();
            this.cmbCategory = new global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox();
            this.txtSupplier = new System.Windows.Forms.TextBox();
            this.cmbUnit = new global::UMVC_Canteen_InventorySystem.Utilities.SearchableComboBox();
            this.lblBarcode = new System.Windows.Forms.Label();
            this.txtBarcode = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.pnlImage = new System.Windows.Forms.Panel();
            this.pnlImageSurface = new System.Windows.Forms.Panel();
            this.lblImage = new System.Windows.Forms.Label();
            this.lblImageName = new System.Windows.Forms.Label();
            this.btnChooseImage = new System.Windows.Forms.Button();
            this.pnlPricing = new System.Windows.Forms.Panel();
            this.pnlPricingSurface = new System.Windows.Forms.Panel();
            this.lblPricing = new System.Windows.Forms.Label();
            this.lblSellingPrice = new System.Windows.Forms.Label();
            this.txtSellingPrice = new System.Windows.Forms.TextBox();
            this.lblCostPrice = new System.Windows.Forms.Label();
            this.txtCostPrice = new System.Windows.Forms.TextBox();
            this.pnlStock = new System.Windows.Forms.Panel();
            this.pnlStockSurface = new System.Windows.Forms.Panel();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblOnHand = new System.Windows.Forms.Label();
            this.lblOnHandValue = new System.Windows.Forms.Label();
            this.lblCriticalStock = new System.Windows.Forms.Label();
            this.txtCriticalStockValue = new System.Windows.Forms.TextBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlInformation.SuspendLayout();
            this.pnlInformationSurface.SuspendLayout();
            this.pnlImage.SuspendLayout();
            this.pnlImageSurface.SuspendLayout();
            this.pnlPricing.SuspendLayout();
            this.pnlPricingSurface.SuspendLayout();
            this.pnlStock.SuspendLayout();
            this.pnlStockSurface.SuspendLayout();
            this.SuspendLayout();
            // lblHeading
            this.Controls.Add(this.lblHeading);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Location = new System.Drawing.Point(24, 15);
            this.lblHeading.Size = new System.Drawing.Size(400, 38);
            this.lblHeading.Text = "Edit product";
            this.lblHeading.UseCompatibleTextRendering = true;
            this.lblHeading.Font = new System.Drawing.Font("Poppins", 21F, System.Drawing.FontStyle.Bold);
            // lblSubtitle
            this.Controls.Add(this.lblSubtitle);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Location = new System.Drawing.Point(24, 54);
            this.lblSubtitle.Size = new System.Drawing.Size(779, 27);
            this.lblSubtitle.Text = "Manage catalog information and reorder settings.";
            this.lblSubtitle.UseCompatibleTextRendering = true;
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            // pnlInformation
            this.Controls.Add(this.pnlInformation);
            this.pnlInformation.Name = "pnlInformation";
            this.pnlInformation.Location = new System.Drawing.Point(24, 89);
            this.pnlInformation.Size = new System.Drawing.Size(502, 300);
            this.pnlInformation.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            // pnlInformationSurface
            this.pnlInformation.Controls.Add(this.pnlInformationSurface);
            this.pnlInformationSurface.Name = "pnlInformationSurface";
            this.pnlInformationSurface.Location = new System.Drawing.Point(1, 1);
            this.pnlInformationSurface.Size = new System.Drawing.Size(500, 298);
            this.pnlInformationSurface.BackColor = System.Drawing.Color.White;
            this.pnlInformationSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            // lblInformation
            this.pnlInformationSurface.Controls.Add(this.lblInformation);
            this.lblInformation.Name = "lblInformation";
            this.lblInformation.Location = new System.Drawing.Point(16, 15);
            this.lblInformation.Size = new System.Drawing.Size(470, 31);
            this.lblInformation.Text = "Product information";
            this.lblInformation.UseCompatibleTextRendering = true;
            this.lblInformation.Font = new System.Drawing.Font("Poppins", 14F, System.Drawing.FontStyle.Bold);
            // lblProductCode
            this.pnlInformationSurface.Controls.Add(this.lblProductCode);
            this.lblProductCode.Name = "lblProductCode";
            this.lblProductCode.Location = new System.Drawing.Point(16, 56);
            this.lblProductCode.Size = new System.Drawing.Size(225, 21);
            this.lblProductCode.Text = "Product code (SKU)";
            this.lblProductCode.UseCompatibleTextRendering = true;
            this.lblProductCode.TabIndex = 0;
            // txtProductCode
            this.pnlInformationSurface.Controls.Add(this.txtProductCode);
            this.txtProductCode.Name = "txtProductCode";
            this.txtProductCode.Location = new System.Drawing.Point(16, 79);
            this.txtProductCode.Size = new System.Drawing.Size(225, 29);
            this.txtProductCode.AccessibleName = "Product code";
            this.txtProductCode.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtProductCode.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtProductCode.TabIndex = 1;
            this.txtProductCode.MaxLength = 50;
            this.txtProductCode.ReadOnly = true;
            this.lblCodeCategoryNote.Name = "lblCodeCategoryNote";
            this.lblCodeCategoryNote.Text = "Updates automatically when the category changes.";
            this.lblCodeCategoryNote.Location = new System.Drawing.Point(16, 111);
            this.lblCodeCategoryNote.Size = new System.Drawing.Size(225, 32);
            this.lblCodeCategoryNote.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblCodeCategoryNote.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.pnlInformationSurface.Controls.Add(this.lblCodeCategoryNote);
            // lblProductName
            this.pnlInformationSurface.Controls.Add(this.lblProductName);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Location = new System.Drawing.Point(255, 56);
            this.lblProductName.Size = new System.Drawing.Size(227, 21);
            this.lblProductName.Text = "Product name *";
            this.lblProductName.UseCompatibleTextRendering = true;
            this.lblProductName.TabIndex = 2;
            // txtProductName
            this.pnlInformationSurface.Controls.Add(this.txtProductName);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Location = new System.Drawing.Point(255, 79);
            this.txtProductName.Size = new System.Drawing.Size(227, 29);
            this.txtProductName.AccessibleName = "Product name";
            this.txtProductName.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtProductName.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtProductName.TabIndex = 3;
            this.txtProductName.MaxLength = 150;
            // lblCategory
            this.pnlInformationSurface.Controls.Add(this.lblCategory);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Location = new System.Drawing.Point(16, 149);
            this.lblCategory.Size = new System.Drawing.Size(225, 21);
            this.lblCategory.Text = "Category *";
            this.lblCategory.UseCompatibleTextRendering = true;
            this.lblCategory.TabIndex = 4;
            // cmbCategory
            this.pnlInformationSurface.Controls.Add(this.cmbCategory);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Location = new System.Drawing.Point(16, 172);
            this.cmbCategory.Size = new System.Drawing.Size(225, 29);
            this.cmbCategory.AccessibleName = "Category";
            this.cmbCategory.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.cmbCategory.TabIndex = 5;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Location = new System.Drawing.Point(16, 150);
            this.lblUnit.Size = new System.Drawing.Size(225, 21);
            this.lblUnit.Text = "Unit of Measurement *";
            this.lblUnit.UseCompatibleTextRendering = true;
            this.lblUnit.TabIndex = 6;
            // cmbUnit
            this.pnlInformationSurface.Controls.Add(this.cmbUnit);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.Location = new System.Drawing.Point(16, 173);
            this.cmbUnit.Size = new System.Drawing.Size(225, 29);
            this.cmbUnit.AccessibleName = "Unit of Measurement";
            this.cmbUnit.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.cmbUnit.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.cmbUnit.TabIndex = 7;
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pnlStockSurface.Controls.Add(this.lblUnit);
            this.pnlStockSurface.Controls.Add(this.cmbUnit);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Location = new System.Drawing.Point(16, 216);
            this.lblSupplier.Size = new System.Drawing.Size(296, 21);
            this.lblSupplier.Text = "Supplier name";
            this.lblSupplier.UseCompatibleTextRendering = true;
            this.lblSupplier.TabIndex = 8;
            // txtSupplier
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.Location = new System.Drawing.Point(16, 239);
            this.txtSupplier.Size = new System.Drawing.Size(296, 29);
            this.txtSupplier.AccessibleName = "Supplier name";
            this.txtSupplier.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtSupplier.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtSupplier.TabIndex = 9;
            this.txtSupplier.ReadOnly = true;
            this.txtSupplier.TabStop = false;
            this.txtSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStockSurface.Controls.Add(this.lblSupplier);
            this.pnlStockSurface.Controls.Add(this.txtSupplier);
            // lblBarcode
            this.pnlInformationSurface.Controls.Add(this.lblBarcode);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Location = new System.Drawing.Point(255, 149);
            this.lblBarcode.Size = new System.Drawing.Size(227, 21);
            this.lblBarcode.Text = "Barcode";
            this.lblBarcode.UseCompatibleTextRendering = true;
            this.lblBarcode.TabIndex = 6;
            // txtBarcode
            this.pnlInformationSurface.Controls.Add(this.txtBarcode);
            this.txtBarcode.Name = "txtBarcode";
            this.txtBarcode.Location = new System.Drawing.Point(255, 172);
            this.txtBarcode.Size = new System.Drawing.Size(227, 29);
            this.txtBarcode.AccessibleName = "Barcode";
            this.txtBarcode.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtBarcode.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtBarcode.TabIndex = 7;
            this.txtBarcode.MaxLength = 150;
            // lblDescription
            this.pnlInformationSurface.Controls.Add(this.lblDescription);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Location = new System.Drawing.Point(16, 213);
            this.lblDescription.Size = new System.Drawing.Size(466, 21);
            this.lblDescription.Text = "Description";
            this.lblDescription.UseCompatibleTextRendering = true;
            this.lblDescription.TabIndex = 8;
            // txtDescription
            this.pnlInformationSurface.Controls.Add(this.txtDescription);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Location = new System.Drawing.Point(16, 236);
            this.txtDescription.Size = new System.Drawing.Size(466, 45);
            this.txtDescription.AccessibleName = "Description";
            this.txtDescription.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtDescription.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtDescription.TabIndex = 9;
            this.txtDescription.MaxLength = 1000;
            this.txtDescription.Multiline = true;
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // pnlImage
            this.Controls.Add(this.pnlImage);
            this.pnlImage.Name = "pnlImage";
            this.pnlImage.Location = new System.Drawing.Point(24, 401);
            this.pnlImage.Size = new System.Drawing.Size(502, 101);
            this.pnlImage.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            // pnlImageSurface
            this.pnlImage.Controls.Add(this.pnlImageSurface);
            this.pnlImageSurface.Name = "pnlImageSurface";
            this.pnlImageSurface.Location = new System.Drawing.Point(1, 1);
            this.pnlImageSurface.Size = new System.Drawing.Size(500, 99);
            this.pnlImageSurface.BackColor = System.Drawing.Color.White;
            this.pnlImageSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            // lblImage
            this.pnlImageSurface.Controls.Add(this.lblImage);
            this.lblImage.Name = "lblImage";
            this.lblImage.Location = new System.Drawing.Point(16, 13);
            this.lblImage.Size = new System.Drawing.Size(470, 27);
            this.lblImage.Text = "Product image";
            this.lblImage.UseCompatibleTextRendering = true;
            this.lblImage.Font = new System.Drawing.Font("Poppins", 14F, System.Drawing.FontStyle.Bold);
            // lblImageName
            this.pnlImageSurface.Controls.Add(this.lblImageName);
            this.lblImageName.Name = "lblImageName";
            this.lblImageName.Location = new System.Drawing.Point(16, 51);
            this.lblImageName.Size = new System.Drawing.Size(320, 32);
            this.lblImageName.Text = "No image added";
            this.lblImageName.UseCompatibleTextRendering = true;
            this.lblImageName.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblImageName.AutoEllipsis = true;
            this.lblImageName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // btnChooseImage
            this.pnlImageSurface.Controls.Add(this.btnChooseImage);
            this.btnChooseImage.Name = "btnChooseImage";
            this.btnChooseImage.Location = new System.Drawing.Point(344, 46);
            this.btnChooseImage.Size = new System.Drawing.Size(138, 38);
            this.btnChooseImage.Text = "Upload image";
            this.btnChooseImage.BackColor = System.Drawing.Color.White;
            this.btnChooseImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChooseImage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.btnChooseImage.FlatAppearance.BorderSize = 1;
            this.btnChooseImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnChooseImage.UseVisualStyleBackColor = false;
            this.btnChooseImage.UseCompatibleTextRendering = true;
            this.btnChooseImage.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            // pnlPricing
            this.Controls.Add(this.pnlPricing);
            this.pnlPricing.Name = "pnlPricing";
            this.pnlPricing.Location = new System.Drawing.Point(542, 89);
            this.pnlPricing.Size = new System.Drawing.Size(334, 134);
            this.pnlPricing.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            // pnlPricingSurface
            this.pnlPricing.Controls.Add(this.pnlPricingSurface);
            this.pnlPricingSurface.Name = "pnlPricingSurface";
            this.pnlPricingSurface.Location = new System.Drawing.Point(1, 1);
            this.pnlPricingSurface.Size = new System.Drawing.Size(332, 132);
            this.pnlPricingSurface.BackColor = System.Drawing.Color.White;
            this.pnlPricingSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            // lblPricing
            this.pnlPricingSurface.Controls.Add(this.lblPricing);
            this.lblPricing.Name = "lblPricing";
            this.lblPricing.Location = new System.Drawing.Point(16, 15);
            this.lblPricing.Size = new System.Drawing.Size(300, 30);
            this.lblPricing.Text = "Pricing";
            this.lblPricing.UseCompatibleTextRendering = true;
            this.lblPricing.Font = new System.Drawing.Font("Poppins", 14F, System.Drawing.FontStyle.Bold);
            // lblSellingPrice
            this.pnlPricingSurface.Controls.Add(this.lblSellingPrice);
            this.lblSellingPrice.Name = "lblSellingPrice";
            this.lblSellingPrice.Location = new System.Drawing.Point(16, 56);
            this.lblSellingPrice.Size = new System.Drawing.Size(144, 21);
            this.lblSellingPrice.Text = "Unit price (₱) *";
            this.lblSellingPrice.UseCompatibleTextRendering = true;
            this.lblSellingPrice.TabIndex = 0;
            // txtSellingPrice
            this.pnlPricingSurface.Controls.Add(this.txtSellingPrice);
            this.txtSellingPrice.Name = "txtSellingPrice";
            this.txtSellingPrice.Location = new System.Drawing.Point(16, 79);
            this.txtSellingPrice.Size = new System.Drawing.Size(144, 29);
            this.txtSellingPrice.AccessibleName = "Unit price (₱)";
            this.txtSellingPrice.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtSellingPrice.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtSellingPrice.TabIndex = 1;
            // lblCostPrice
            this.pnlPricingSurface.Controls.Add(this.lblCostPrice);
            this.lblCostPrice.Name = "lblCostPrice";
            this.lblCostPrice.Location = new System.Drawing.Point(173, 56);
            this.lblCostPrice.Size = new System.Drawing.Size(144, 21);
            this.lblCostPrice.Text = "Cost price (₱) *";
            this.lblCostPrice.UseCompatibleTextRendering = true;
            this.lblCostPrice.TabIndex = 2;
            // txtCostPrice
            this.pnlPricingSurface.Controls.Add(this.txtCostPrice);
            this.txtCostPrice.Name = "txtCostPrice";
            this.txtCostPrice.Location = new System.Drawing.Point(173, 79);
            this.txtCostPrice.Size = new System.Drawing.Size(144, 29);
            this.txtCostPrice.AccessibleName = "Cost price (₱)";
            this.txtCostPrice.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtCostPrice.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtCostPrice.TabIndex = 3;
            this.txtCostPrice.MaxLength = 24;
            // pnlStock
            this.Controls.Add(this.pnlStock);
            this.pnlStock.Name = "pnlStock";
            this.pnlStock.Location = new System.Drawing.Point(542, 235);
            this.pnlStock.Size = new System.Drawing.Size(334, 281);
            this.pnlStock.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            // pnlStockSurface
            this.pnlStock.Controls.Add(this.pnlStockSurface);
            this.pnlStockSurface.Name = "pnlStockSurface";
            this.pnlStockSurface.Location = new System.Drawing.Point(1, 1);
            this.pnlStockSurface.Size = new System.Drawing.Size(332, 279);
            this.pnlStockSurface.BackColor = System.Drawing.Color.White;
            this.pnlStockSurface.Dock = System.Windows.Forms.DockStyle.Fill;
            // lblStock
            this.pnlStockSurface.Controls.Add(this.lblStock);
            this.lblStock.Name = "lblStock";
            this.lblStock.Location = new System.Drawing.Point(16, 15);
            this.lblStock.Size = new System.Drawing.Size(300, 30);
            this.lblStock.Text = "Stock settings";
            this.lblStock.UseCompatibleTextRendering = true;
            this.lblStock.Font = new System.Drawing.Font("Poppins", 14F, System.Drawing.FontStyle.Bold);
            // lblOnHand
            this.pnlStockSurface.Controls.Add(this.lblOnHand);
            this.lblOnHand.Name = "lblOnHand";
            this.lblOnHand.Location = new System.Drawing.Point(16, 50);
            this.lblOnHand.Size = new System.Drawing.Size(170, 27);
            this.lblOnHand.Text = "Stock on hand";
            this.lblOnHand.UseCompatibleTextRendering = true;
            this.lblOnHand.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            // lblOnHandValue
            this.pnlStockSurface.Controls.Add(this.lblOnHandValue);
            this.lblOnHandValue.Name = "lblOnHandValue";
            this.lblOnHandValue.Location = new System.Drawing.Point(187, 50);
            this.lblOnHandValue.Size = new System.Drawing.Size(130, 27);
            this.lblOnHandValue.Text = "0 units";
            this.lblOnHandValue.UseCompatibleTextRendering = true;
            this.lblOnHandValue.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.lblOnHandValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // lblCriticalStock
            this.pnlStockSurface.Controls.Add(this.lblCriticalStock);
            this.lblCriticalStock.Name = "lblCriticalStock";
            this.lblCriticalStock.Location = new System.Drawing.Point(16, 86);
            this.lblCriticalStock.Size = new System.Drawing.Size(301, 21);
            this.lblCriticalStock.Text = "Critical stock level *";
            this.lblCriticalStock.UseCompatibleTextRendering = true;
            this.lblCriticalStock.TabIndex = 0;
            // txtCriticalStockValue
            this.pnlStockSurface.Controls.Add(this.txtCriticalStockValue);
            this.txtCriticalStockValue.Name = "txtCriticalStockValue";
            this.txtCriticalStockValue.Location = new System.Drawing.Point(16, 109);
            this.txtCriticalStockValue.Size = new System.Drawing.Size(301, 29);
            this.txtCriticalStockValue.AccessibleName = "Critical stock level";
            this.txtCriticalStockValue.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtCriticalStockValue.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtCriticalStockValue.TabIndex = 1;
            this.txtCriticalStockValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblError
            this.Controls.Add(this.lblError);
            this.lblError.Name = "lblError";
            this.lblError.Location = new System.Drawing.Point(24, 546);
            this.lblError.Size = new System.Drawing.Size(581, 40);
            this.lblError.Text = "";
            this.lblError.UseCompatibleTextRendering = true;
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            this.lblError.AccessibleName = "Validation message";
            // btnCancel
            this.Controls.Add(this.btnCancel);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Location = new System.Drawing.Point(618, 546);
            this.btnCancel.Size = new System.Drawing.Size(90, 42);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.btnCancel.FlatAppearance.BorderSize = 1;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.UseCompatibleTextRendering = true;
            this.btnCancel.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.CausesValidation = false;
            this.btnCancel.TabIndex = 5;
            // btnSave
            this.Controls.Add(this.btnSave);
            this.btnSave.Name = "btnSave";
            this.btnSave.Location = new System.Drawing.Point(719, 546);
            this.btnSave.Size = new System.Drawing.Size(157, 42);
            this.btnSave.Text = "Save changes";
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(255, 216, 95);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.UseCompatibleTextRendering = true;
            this.btnSave.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.TabIndex = 6;
            this.pnlInformation.TabIndex = 0;
            this.pnlInformation.Padding = new System.Windows.Forms.Padding(1);
            this.pnlPricing.TabIndex = 1;
            this.pnlPricing.Padding = new System.Windows.Forms.Padding(1);
            this.pnlStock.TabIndex = 2;
            this.pnlStock.Padding = new System.Windows.Forms.Padding(1);
            this.pnlImage.TabIndex = 3;
            this.pnlImage.Padding = new System.Windows.Forms.Padding(1);
            this.roundedCorners.SetCornerRadius(this.pnlInformation, 10);
            this.roundedCorners.SetCornerRadius(this.pnlInformationSurface, 9);
            this.roundedCorners.SetCornerRadius(this.pnlImage, 10);
            this.roundedCorners.SetCornerRadius(this.pnlImageSurface, 9);
            this.roundedCorners.SetCornerRadius(this.pnlPricing, 10);
            this.roundedCorners.SetCornerRadius(this.pnlPricingSurface, 9);
            this.roundedCorners.SetCornerRadius(this.pnlStock, 10);
            this.roundedCorners.SetCornerRadius(this.pnlStockSurface, 9);
            this.roundedCorners.SetCornerRadius(this.btnChooseImage, 8);
            this.roundedCorners.SetCornerRadius(this.btnCancel, 8);
            this.roundedCorners.SetCornerRadius(this.btnSave, 8);
            this.btnChooseImage.Click += new System.EventHandler(this.btnChooseImage_Click);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(900, 612);
            this.Font = new System.Drawing.Font("Poppins", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ClerkEditProductDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit product";
            this.pnlStockSurface.ResumeLayout(false);
            this.pnlStock.ResumeLayout(false);
            this.pnlPricingSurface.ResumeLayout(false);
            this.pnlPricing.ResumeLayout(false);
            this.pnlImageSurface.ResumeLayout(false);
            this.pnlImage.ResumeLayout(false);
            this.pnlInformationSurface.ResumeLayout(false);
            this.pnlInformation.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
