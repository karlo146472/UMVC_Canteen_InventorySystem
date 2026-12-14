namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    partial class frmClerkStockIn
    {
        private System.ComponentModel.IContainer components;
        private UMVC_Canteen_InventorySystem.Utilities.RoundedCorners roundedCorners;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblModalTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TableLayoutPanel tlpModalContent;
        private System.Windows.Forms.Panel pnlStockInFields;
        private System.Windows.Forms.Panel pnlStockImpact;
        private System.Windows.Forms.TableLayoutPanel tlpStockInFields;
        private System.Windows.Forms.Panel pnlProductField;
        private System.Windows.Forms.Panel pnlProductBorder;
        private System.Windows.Forms.Panel pnlProductInput;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.TextBox txtPreviewProduct;
        private System.Windows.Forms.Panel pnlQuantityReceivedField;
        private System.Windows.Forms.Panel pnlQuantityReceivedBorder;
        private System.Windows.Forms.Panel pnlQuantityReceivedInput;
        private System.Windows.Forms.Label lblQuantityReceived;
        private System.Windows.Forms.NumericUpDown nudQuantityReceived;
        private System.Windows.Forms.Label lblQuantityUnit;
        private System.Windows.Forms.Panel pnlSupplierField;
        private System.Windows.Forms.Panel pnlSupplierBorder;
        private System.Windows.Forms.Panel pnlSupplierInput;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Panel pnlSupplierReferenceField;
        private System.Windows.Forms.Panel pnlSupplierReferenceBorder;
        private System.Windows.Forms.Panel pnlSupplierReferenceInput;
        private System.Windows.Forms.Label lblSupplierReference;
        private System.Windows.Forms.TextBox txtSupplierReference;
        private System.Windows.Forms.Panel pnlNotesField;
        private System.Windows.Forms.Panel pnlNotesBorder;
        private System.Windows.Forms.Panel pnlNotesInput;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRecordStockIn;
        private System.Windows.Forms.TableLayoutPanel tlpStockImpactDetails;
        private System.Windows.Forms.Label lblStockImpact;
        private System.Windows.Forms.Label lblCurrentQuantity;
        private System.Windows.Forms.Label lblCurrentQuantityValue;
        private System.Windows.Forms.Label lblIncomingQuantity;
        private System.Windows.Forms.Label lblIncomingQuantityValue;
        private System.Windows.Forms.Panel pnlStockImpactDivider;
        private System.Windows.Forms.Label lblNewQuantity;
        private System.Windows.Forms.Label lblNewQuantityValue;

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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblModalTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.tlpModalContent = new System.Windows.Forms.TableLayoutPanel();
            this.pnlStockInFields = new System.Windows.Forms.Panel();
            this.pnlStockImpact = new System.Windows.Forms.Panel();
            this.tlpStockInFields = new System.Windows.Forms.TableLayoutPanel();
            this.pnlProductField = new System.Windows.Forms.Panel();
            this.pnlProductBorder = new System.Windows.Forms.Panel();
            this.pnlProductInput = new System.Windows.Forms.Panel();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.txtPreviewProduct = new System.Windows.Forms.TextBox();
            this.pnlQuantityReceivedField = new System.Windows.Forms.Panel();
            this.pnlQuantityReceivedBorder = new System.Windows.Forms.Panel();
            this.pnlQuantityReceivedInput = new System.Windows.Forms.Panel();
            this.lblQuantityReceived = new System.Windows.Forms.Label();
            this.nudQuantityReceived = new System.Windows.Forms.NumericUpDown();
            this.lblQuantityUnit = new System.Windows.Forms.Label();
            this.pnlSupplierField = new System.Windows.Forms.Panel();
            this.pnlSupplierBorder = new System.Windows.Forms.Panel();
            this.pnlSupplierInput = new System.Windows.Forms.Panel();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.pnlSupplierReferenceField = new System.Windows.Forms.Panel();
            this.pnlSupplierReferenceBorder = new System.Windows.Forms.Panel();
            this.pnlSupplierReferenceInput = new System.Windows.Forms.Panel();
            this.lblSupplierReference = new System.Windows.Forms.Label();
            this.txtSupplierReference = new System.Windows.Forms.TextBox();
            this.pnlNotesField = new System.Windows.Forms.Panel();
            this.pnlNotesBorder = new System.Windows.Forms.Panel();
            this.pnlNotesInput = new System.Windows.Forms.Panel();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnRecordStockIn = new System.Windows.Forms.Button();
            this.tlpStockImpactDetails = new System.Windows.Forms.TableLayoutPanel();
            this.lblStockImpact = new System.Windows.Forms.Label();
            this.lblCurrentQuantity = new System.Windows.Forms.Label();
            this.lblCurrentQuantityValue = new System.Windows.Forms.Label();
            this.lblIncomingQuantity = new System.Windows.Forms.Label();
            this.lblIncomingQuantityValue = new System.Windows.Forms.Label();
            this.pnlStockImpactDivider = new System.Windows.Forms.Panel();
            this.lblNewQuantity = new System.Windows.Forms.Label();
            this.lblNewQuantityValue = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.tlpModalContent.SuspendLayout();
            this.pnlStockInFields.SuspendLayout();
            this.pnlStockImpact.SuspendLayout();
            this.tlpStockInFields.SuspendLayout();
            this.pnlProductField.SuspendLayout();
            this.pnlProductBorder.SuspendLayout();
            this.pnlProductInput.SuspendLayout();
            this.pnlQuantityReceivedField.SuspendLayout();
            this.pnlQuantityReceivedBorder.SuspendLayout();
            this.pnlQuantityReceivedInput.SuspendLayout();
            this.pnlSupplierField.SuspendLayout();
            this.pnlSupplierBorder.SuspendLayout();
            this.pnlSupplierInput.SuspendLayout();
            this.pnlSupplierReferenceField.SuspendLayout();
            this.pnlSupplierReferenceBorder.SuspendLayout();
            this.pnlSupplierReferenceInput.SuspendLayout();
            this.pnlNotesField.SuspendLayout();
            this.pnlNotesBorder.SuspendLayout();
            this.pnlNotesInput.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.tlpStockImpactDetails.SuspendLayout();
            this.pnlStockImpactDivider.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantityReceived)).BeginInit();
            this.SuspendLayout();
            // pnlHeader
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1022, 56);
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            // lblModalTitle
            this.lblModalTitle.Name = "lblModalTitle";
            this.lblModalTitle.Text = "Record stock in";
            this.lblModalTitle.UseCompatibleTextRendering = true;
            this.lblModalTitle.AutoSize = true;
            this.lblModalTitle.Location = new System.Drawing.Point(0, 2);
            this.lblModalTitle.Font = new System.Drawing.Font("Poppins", 16F, System.Drawing.FontStyle.Bold);
            this.pnlHeader.Controls.Add(this.lblModalTitle);
            // btnClose
            this.btnClose.Name = "btnClose";
            this.btnClose.Text = "×";
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.btnClose.Size = new System.Drawing.Size(30, 30);
            this.btnClose.Location = new System.Drawing.Point(992, 0);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.UseCompatibleTextRendering = true;
            this.btnClose.Font = new System.Drawing.Font("Poppins", 16F, System.Drawing.FontStyle.Bold);
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.AccessibleName = "Close";
            this.btnClose.TabStop = false;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.CausesValidation = false;
            this.pnlHeader.Controls.Add(this.btnClose);
            // tlpModalContent
            this.tlpModalContent.Name = "tlpModalContent";
            this.tlpModalContent.ColumnCount = 2;
            this.tlpModalContent.RowCount = 1;
            this.tlpModalContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpModalContent.Margin = new System.Windows.Forms.Padding(0);
            this.tlpModalContent.Size = new System.Drawing.Size(1022, 336);
            this.tlpModalContent.BackColor = System.Drawing.Color.White;
            this.tlpModalContent.TabIndex = 1;
            this.tlpModalContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 69F));
            this.tlpModalContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31F));
            this.tlpModalContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // pnlStockInFields
            this.pnlStockInFields.Name = "pnlStockInFields";
            this.pnlStockInFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStockInFields.Size = new System.Drawing.Size(677, 336);
            this.pnlStockInFields.Margin = new System.Windows.Forms.Padding(0, 0, 28, 0);
            this.pnlStockInFields.TabIndex = 0;
            // pnlStockImpact
            this.pnlStockImpact.Name = "pnlStockImpact";
            this.pnlStockImpact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStockImpact.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlStockImpact.Padding = new System.Windows.Forms.Padding(20);
            this.pnlStockImpact.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStockImpact.Size = new System.Drawing.Size(317, 336);
            this.pnlStockImpact.TabIndex = 1;
            this.tlpModalContent.Controls.Add(this.pnlStockInFields, 0, 0);
            this.tlpModalContent.Controls.Add(this.pnlStockImpact, 1, 0);
            // tlpStockInFields
            this.tlpStockInFields.Name = "tlpStockInFields";
            this.tlpStockInFields.ColumnCount = 2;
            this.tlpStockInFields.RowCount = 3;
            this.tlpStockInFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStockInFields.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStockInFields.Size = new System.Drawing.Size(677, 292);
            this.tlpStockInFields.TabIndex = 0;
            this.tlpStockInFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStockInFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStockInFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpStockInFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpStockInFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 34F));
            // pnlProductField
            this.pnlProductField.Name = "pnlProductField";
            this.pnlProductField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProductField.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlProductField.Size = new System.Drawing.Size(332, 90);
            this.pnlProductField.TabIndex = 0;
            // pnlProductBorder
            this.pnlProductBorder.Name = "pnlProductBorder";
            this.pnlProductBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlProductBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlProductBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlProductBorder.Size = new System.Drawing.Size(332, 44);
            this.pnlProductBorder.TabIndex = 1;
            // pnlProductInput
            this.pnlProductInput.Name = "pnlProductInput";
            this.pnlProductInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlProductInput.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlProductInput.Padding = new System.Windows.Forms.Padding(10, 9, 10, 7);
            this.pnlProductInput.Size = new System.Drawing.Size(330, 42);
            this.pnlProductBorder.Controls.Add(this.pnlProductInput);
            // lblProduct
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Text = "Product";
            this.lblProduct.UseCompatibleTextRendering = true;
            this.lblProduct.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblProduct.Size = new System.Drawing.Size(332, 23);
            this.lblProduct.Font = new System.Drawing.Font("Poppins Medium", 9F);
            this.lblProduct.TabIndex = 0;
            // cmbProduct
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbProduct.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.cmbProduct.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.cmbProduct.Font = new System.Drawing.Font("Poppins", 10F);
            this.cmbProduct.AccessibleName = "Product";
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pnlProductInput.Controls.Add(this.cmbProduct);
            this.txtPreviewProduct.Name = "txtPreviewProduct";
            this.txtPreviewProduct.AccessibleName = "Product";
            this.txtPreviewProduct.ReadOnly = true;
            this.txtPreviewProduct.TabStop = false;
            this.txtPreviewProduct.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtPreviewProduct.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtPreviewProduct.Font = new System.Drawing.Font("Poppins", 10F);
            this.txtPreviewProduct.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPreviewProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPreviewProduct.Visible = false;
            this.pnlProductInput.Controls.Add(this.txtPreviewProduct);
            this.pnlProductField.Controls.Add(this.pnlProductBorder);
            this.pnlProductField.Controls.Add(this.lblProduct);
            this.tlpStockInFields.Controls.Add(this.pnlProductField, 0, 0);
            // pnlQuantityReceivedField
            this.pnlQuantityReceivedField.Name = "pnlQuantityReceivedField";
            this.pnlQuantityReceivedField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuantityReceivedField.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlQuantityReceivedField.Size = new System.Drawing.Size(332, 90);
            this.pnlQuantityReceivedField.TabIndex = 1;
            // pnlQuantityReceivedBorder
            this.pnlQuantityReceivedBorder.Name = "pnlQuantityReceivedBorder";
            this.pnlQuantityReceivedBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlQuantityReceivedBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlQuantityReceivedBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlQuantityReceivedBorder.Size = new System.Drawing.Size(332, 44);
            this.pnlQuantityReceivedBorder.TabIndex = 1;
            // pnlQuantityReceivedInput
            this.pnlQuantityReceivedInput.Name = "pnlQuantityReceivedInput";
            this.pnlQuantityReceivedInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuantityReceivedInput.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlQuantityReceivedInput.Padding = new System.Windows.Forms.Padding(10, 9, 10, 7);
            this.pnlQuantityReceivedInput.Size = new System.Drawing.Size(330, 42);
            this.pnlQuantityReceivedBorder.Controls.Add(this.pnlQuantityReceivedInput);
            // lblQuantityReceived
            this.lblQuantityReceived.Name = "lblQuantityReceived";
            this.lblQuantityReceived.Text = "Quantity received";
            this.lblQuantityReceived.UseCompatibleTextRendering = true;
            this.lblQuantityReceived.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblQuantityReceived.Size = new System.Drawing.Size(332, 23);
            this.lblQuantityReceived.Font = new System.Drawing.Font("Poppins Medium", 9F);
            this.lblQuantityReceived.TabIndex = 0;
            // nudQuantityReceived
            this.nudQuantityReceived.Name = "nudQuantityReceived";
            this.nudQuantityReceived.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudQuantityReceived.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.nudQuantityReceived.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.nudQuantityReceived.Font = new System.Drawing.Font("Poppins", 10F);
            this.nudQuantityReceived.AccessibleName = "Quantity received";
            this.nudQuantityReceived.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.nudQuantityReceived.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudQuantityReceived.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQuantityReceived.Value = new decimal(new int[] { 24, 0, 0, 0 });
            this.pnlQuantityReceivedInput.Controls.Add(this.nudQuantityReceived);
            this.lblQuantityUnit.Name = "lblQuantityUnit";
            this.lblQuantityUnit.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblQuantityUnit.Size = new System.Drawing.Size(64, 22);
            this.lblQuantityUnit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblQuantityUnit.Font = new System.Drawing.Font("Poppins", 9F);
            this.lblQuantityUnit.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.pnlQuantityReceivedInput.Controls.Add(this.lblQuantityUnit);
            this.pnlQuantityReceivedField.Controls.Add(this.pnlQuantityReceivedBorder);
            this.pnlQuantityReceivedField.Controls.Add(this.lblQuantityReceived);
            this.tlpStockInFields.Controls.Add(this.pnlQuantityReceivedField, 1, 0);
            // pnlSupplierField
            this.pnlSupplierField.Name = "pnlSupplierField";
            this.pnlSupplierField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSupplierField.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlSupplierField.Size = new System.Drawing.Size(332, 90);
            this.pnlSupplierField.TabIndex = 2;
            // pnlSupplierBorder
            this.pnlSupplierBorder.Name = "pnlSupplierBorder";
            this.pnlSupplierBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSupplierBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlSupplierBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlSupplierBorder.Size = new System.Drawing.Size(332, 44);
            this.pnlSupplierBorder.TabIndex = 1;
            // pnlSupplierInput
            this.pnlSupplierInput.Name = "pnlSupplierInput";
            this.pnlSupplierInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSupplierInput.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlSupplierInput.Padding = new System.Windows.Forms.Padding(10, 9, 10, 7);
            this.pnlSupplierInput.Size = new System.Drawing.Size(330, 42);
            this.pnlSupplierBorder.Controls.Add(this.pnlSupplierInput);
            // lblSupplier
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Text = "Supplier";
            this.lblSupplier.UseCompatibleTextRendering = true;
            this.lblSupplier.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSupplier.Size = new System.Drawing.Size(332, 23);
            this.lblSupplier.Font = new System.Drawing.Font("Poppins Medium", 9F);
            this.lblSupplier.TabIndex = 0;
            // cmbSupplier
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbSupplier.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.cmbSupplier.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.cmbSupplier.Font = new System.Drawing.Font("Poppins", 10F);
            this.cmbSupplier.AccessibleName = "Supplier";
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pnlSupplierInput.Controls.Add(this.cmbSupplier);
            this.pnlSupplierField.Controls.Add(this.pnlSupplierBorder);
            this.pnlSupplierField.Controls.Add(this.lblSupplier);
            this.tlpStockInFields.Controls.Add(this.pnlSupplierField, 0, 1);
            // pnlSupplierReferenceField
            this.pnlSupplierReferenceField.Name = "pnlSupplierReferenceField";
            this.pnlSupplierReferenceField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSupplierReferenceField.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlSupplierReferenceField.Size = new System.Drawing.Size(332, 90);
            this.pnlSupplierReferenceField.TabIndex = 3;
            // pnlSupplierReferenceBorder
            this.pnlSupplierReferenceBorder.Name = "pnlSupplierReferenceBorder";
            this.pnlSupplierReferenceBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSupplierReferenceBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlSupplierReferenceBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlSupplierReferenceBorder.Size = new System.Drawing.Size(332, 44);
            this.pnlSupplierReferenceBorder.TabIndex = 1;
            // pnlSupplierReferenceInput
            this.pnlSupplierReferenceInput.Name = "pnlSupplierReferenceInput";
            this.pnlSupplierReferenceInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSupplierReferenceInput.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlSupplierReferenceInput.Padding = new System.Windows.Forms.Padding(10, 9, 10, 7);
            this.pnlSupplierReferenceInput.Size = new System.Drawing.Size(330, 42);
            this.pnlSupplierReferenceBorder.Controls.Add(this.pnlSupplierReferenceInput);
            // lblSupplierReference
            this.lblSupplierReference.Name = "lblSupplierReference";
            this.lblSupplierReference.Text = "Supplier reference";
            this.lblSupplierReference.UseCompatibleTextRendering = true;
            this.lblSupplierReference.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSupplierReference.Size = new System.Drawing.Size(332, 23);
            this.lblSupplierReference.Font = new System.Drawing.Font("Poppins Medium", 9F);
            this.lblSupplierReference.TabIndex = 0;
            // txtSupplierReference
            this.txtSupplierReference.Name = "txtSupplierReference";
            this.txtSupplierReference.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSupplierReference.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtSupplierReference.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtSupplierReference.Font = new System.Drawing.Font("Poppins", 10F);
            this.txtSupplierReference.AccessibleName = "Supplier reference";
            this.txtSupplierReference.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSupplierReference.Text = "DN-00831";
            this.txtSupplierReference.MaxLength = 100;
            this.pnlSupplierReferenceInput.Controls.Add(this.txtSupplierReference);
            this.pnlSupplierReferenceField.Controls.Add(this.pnlSupplierReferenceBorder);
            this.pnlSupplierReferenceField.Controls.Add(this.lblSupplierReference);
            this.tlpStockInFields.Controls.Add(this.pnlSupplierReferenceField, 1, 1);
            // pnlNotesField
            this.pnlNotesField.Name = "pnlNotesField";
            this.pnlNotesField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNotesField.Margin = new System.Windows.Forms.Padding(0);
            this.pnlNotesField.Size = new System.Drawing.Size(677, 90);
            this.pnlNotesField.TabIndex = 4;
            // pnlNotesBorder
            this.pnlNotesBorder.Name = "pnlNotesBorder";
            this.pnlNotesBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNotesBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlNotesBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlNotesBorder.Size = new System.Drawing.Size(677, 44);
            this.pnlNotesBorder.TabIndex = 1;
            // pnlNotesInput
            this.pnlNotesInput.Name = "pnlNotesInput";
            this.pnlNotesInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNotesInput.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlNotesInput.Padding = new System.Windows.Forms.Padding(10, 9, 10, 7);
            this.pnlNotesInput.Size = new System.Drawing.Size(675, 42);
            this.pnlNotesBorder.Controls.Add(this.pnlNotesInput);
            // lblNotes
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Text = "Notes";
            this.lblNotes.UseCompatibleTextRendering = true;
            this.lblNotes.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotes.Size = new System.Drawing.Size(677, 23);
            this.lblNotes.Font = new System.Drawing.Font("Poppins Medium", 9F);
            this.lblNotes.TabIndex = 0;
            // txtNotes
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNotes.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtNotes.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtNotes.Font = new System.Drawing.Font("Poppins", 10F);
            this.txtNotes.AccessibleName = "Notes";
            this.txtNotes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNotes.Text = "Delivery received in good condition.";
            this.txtNotes.Multiline = true;
            this.txtNotes.WordWrap = true;
            this.txtNotes.MaxLength = 500;
            this.pnlNotesInput.Controls.Add(this.txtNotes);
            this.pnlNotesField.Controls.Add(this.pnlNotesBorder);
            this.pnlNotesField.Controls.Add(this.lblNotes);
            this.tlpStockInFields.Controls.Add(this.pnlNotesField, 0, 2);
            this.tlpStockInFields.SetColumnSpan(this.pnlNotesField, 2);
            // pnlFooter
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Size = new System.Drawing.Size(677, 44);
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.TabIndex = 1;
            // btnCancel
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Text = "Cancel";
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.btnCancel.Size = new System.Drawing.Size(70, 42);
            this.btnCancel.Location = new System.Drawing.Point(0, 2);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 1;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.UseCompatibleTextRendering = true;
            this.btnCancel.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.CausesValidation = false;
            this.pnlFooter.Controls.Add(this.btnCancel);
            // btnRecordStockIn
            this.btnRecordStockIn.Name = "btnRecordStockIn";
            this.btnRecordStockIn.Text = "Record stock in";
            this.btnRecordStockIn.BackColor = System.Drawing.Color.FromArgb(255, 216, 95);
            this.btnRecordStockIn.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.btnRecordStockIn.Size = new System.Drawing.Size(124, 42);
            this.btnRecordStockIn.Location = new System.Drawing.Point(553, 2);
            this.btnRecordStockIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordStockIn.FlatAppearance.BorderSize = 0;
            this.btnRecordStockIn.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.btnRecordStockIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(242, 200, 75);
            this.btnRecordStockIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecordStockIn.UseVisualStyleBackColor = false;
            this.btnRecordStockIn.UseCompatibleTextRendering = true;
            this.btnRecordStockIn.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.btnRecordStockIn.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnRecordStockIn.TabIndex = 1;
            this.pnlFooter.Controls.Add(this.btnRecordStockIn);
            this.pnlStockInFields.Controls.Add(this.tlpStockInFields);
            this.pnlStockInFields.Controls.Add(this.pnlFooter);
            // tlpStockImpactDetails
            this.tlpStockImpactDetails.Name = "tlpStockImpactDetails";
            this.tlpStockImpactDetails.ColumnCount = 2;
            this.tlpStockImpactDetails.RowCount = 5;
            this.tlpStockImpactDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStockImpactDetails.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStockImpactDetails.Size = new System.Drawing.Size(277, 296);
            this.tlpStockImpactDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpStockImpactDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tlpStockImpactDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 23F));
            this.tlpStockImpactDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tlpStockImpactDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this.tlpStockImpactDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 3F));
            this.tlpStockImpactDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.pnlStockImpact.Controls.Add(this.tlpStockImpactDetails);
            // lblStockImpact
            this.lblStockImpact.Name = "lblStockImpact";
            this.lblStockImpact.Text = "Stock impact";
            this.lblStockImpact.UseCompatibleTextRendering = true;
            this.lblStockImpact.AutoSize = true;
            this.lblStockImpact.Font = new System.Drawing.Font("Poppins SemiBold", 16F);
            this.lblStockImpact.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStockImpactDetails.Controls.Add(this.lblStockImpact, 0, 0);
            this.tlpStockImpactDetails.SetColumnSpan(this.lblStockImpact, 2);
            // lblCurrentQuantity
            this.lblCurrentQuantity.Name = "lblCurrentQuantity";
            this.lblCurrentQuantity.Text = "Current quantity";
            this.lblCurrentQuantity.UseCompatibleTextRendering = true;
            this.lblCurrentQuantity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCurrentQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.lblCurrentQuantity.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblCurrentQuantity.Font = new System.Drawing.Font("Poppins", 10F);
            // lblCurrentQuantityValue
            this.lblCurrentQuantityValue.Name = "lblCurrentQuantityValue";
            this.lblCurrentQuantityValue.Text = "12 units";
            this.lblCurrentQuantityValue.UseCompatibleTextRendering = true;
            this.lblCurrentQuantityValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentQuantityValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCurrentQuantityValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblCurrentQuantityValue.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.tlpStockImpactDetails.Controls.Add(this.lblCurrentQuantity, 0, 1);
            this.tlpStockImpactDetails.Controls.Add(this.lblCurrentQuantityValue, 1, 1);
            // lblIncomingQuantity
            this.lblIncomingQuantity.Name = "lblIncomingQuantity";
            this.lblIncomingQuantity.Text = "Incoming quantity";
            this.lblIncomingQuantity.UseCompatibleTextRendering = true;
            this.lblIncomingQuantity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIncomingQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblIncomingQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.lblIncomingQuantity.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblIncomingQuantity.Font = new System.Drawing.Font("Poppins", 10F);
            // lblIncomingQuantityValue
            this.lblIncomingQuantityValue.Name = "lblIncomingQuantityValue";
            this.lblIncomingQuantityValue.Text = "+24 units";
            this.lblIncomingQuantityValue.UseCompatibleTextRendering = true;
            this.lblIncomingQuantityValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIncomingQuantityValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblIncomingQuantityValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblIncomingQuantityValue.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.tlpStockImpactDetails.Controls.Add(this.lblIncomingQuantity, 0, 2);
            this.tlpStockImpactDetails.Controls.Add(this.lblIncomingQuantityValue, 1, 2);
            // pnlStockImpactDivider
            this.pnlStockImpactDivider.Name = "pnlStockImpactDivider";
            this.pnlStockImpactDivider.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlStockImpactDivider.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStockImpactDivider.Height = 1;
            this.pnlStockImpactDivider.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStockImpactDetails.Controls.Add(this.pnlStockImpactDivider, 0, 3);
            this.tlpStockImpactDetails.SetColumnSpan(this.pnlStockImpactDivider, 2);
            // lblNewQuantity
            this.lblNewQuantity.Name = "lblNewQuantity";
            this.lblNewQuantity.Text = "New quantity after save";
            this.lblNewQuantity.UseCompatibleTextRendering = true;
            this.lblNewQuantity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNewQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNewQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.lblNewQuantity.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblNewQuantity.Font = new System.Drawing.Font("Poppins", 10F);
            // lblNewQuantityValue
            this.lblNewQuantityValue.Name = "lblNewQuantityValue";
            this.lblNewQuantityValue.Text = "36 units";
            this.lblNewQuantityValue.UseCompatibleTextRendering = true;
            this.lblNewQuantityValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNewQuantityValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblNewQuantityValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblNewQuantityValue.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.tlpStockImpactDetails.Controls.Add(this.lblNewQuantity, 0, 4);
            this.tlpStockImpactDetails.Controls.Add(this.lblNewQuantityValue, 1, 4);
            this.cmbProduct.SelectedIndexChanged += new System.EventHandler(this.cmbProduct_SelectedIndexChanged);
            this.nudQuantityReceived.ValueChanged += new System.EventHandler(this.nudQuantityReceived_ValueChanged);
            this.nudQuantityReceived.TextChanged += new System.EventHandler(this.nudQuantityReceived_ValueChanged);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(1070, 440);
            this.Font = new System.Drawing.Font("Poppins", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmClerkStockIn";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Record Stock In";
            this.Controls.Add(this.tlpModalContent);
            this.Controls.Add(this.pnlHeader);
            this.roundedCorners.SetCornerRadius(this.pnlStockImpact, 12);
            this.roundedCorners.SetCornerRadius(this.pnlProductBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlProductInput, 7);
            this.roundedCorners.SetCornerRadius(this.pnlQuantityReceivedBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlQuantityReceivedInput, 7);
            this.roundedCorners.SetCornerRadius(this.pnlSupplierBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlSupplierInput, 7);
            this.roundedCorners.SetCornerRadius(this.pnlSupplierReferenceBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlSupplierReferenceInput, 7);
            this.roundedCorners.SetCornerRadius(this.pnlNotesBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlNotesInput, 7);
            this.roundedCorners.SetCornerRadius(this.btnCancel, 8);
            this.roundedCorners.SetCornerRadius(this.btnRecordStockIn, 8);
            this.roundedCorners.SetCornerRadius(this, 14);
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantityReceived)).EndInit();
            this.pnlStockImpactDivider.ResumeLayout(false);
            this.tlpStockImpactDetails.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlNotesInput.ResumeLayout(false);
            this.pnlNotesBorder.ResumeLayout(false);
            this.pnlNotesField.ResumeLayout(false);
            this.pnlSupplierReferenceInput.ResumeLayout(false);
            this.pnlSupplierReferenceBorder.ResumeLayout(false);
            this.pnlSupplierReferenceField.ResumeLayout(false);
            this.pnlSupplierInput.ResumeLayout(false);
            this.pnlSupplierBorder.ResumeLayout(false);
            this.pnlSupplierField.ResumeLayout(false);
            this.pnlQuantityReceivedInput.ResumeLayout(false);
            this.pnlQuantityReceivedBorder.ResumeLayout(false);
            this.pnlQuantityReceivedField.ResumeLayout(false);
            this.pnlProductInput.ResumeLayout(false);
            this.pnlProductBorder.ResumeLayout(false);
            this.pnlProductField.ResumeLayout(false);
            this.tlpStockInFields.ResumeLayout(false);
            this.pnlStockImpact.ResumeLayout(false);
            this.pnlStockInFields.ResumeLayout(false);
            this.tlpModalContent.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
