namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    partial class frmClerkStockOut
    {
        private System.ComponentModel.IContainer components;
        private UMVC_Canteen_InventorySystem.Utilities.RoundedCorners roundedCorners;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblModalTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TableLayoutPanel tlpModalContent;
        private System.Windows.Forms.Panel pnlStockOutFields;
        private System.Windows.Forms.Panel pnlStockImpact;
        private System.Windows.Forms.TableLayoutPanel tlpStockOutFields;
        private System.Windows.Forms.Panel pnlProductField;
        private System.Windows.Forms.Panel pnlProductBorder;
        private System.Windows.Forms.Panel pnlProductInput;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.TextBox txtPreviewProduct;
        private System.Windows.Forms.Panel pnlQuantityRemovedField;
        private System.Windows.Forms.Panel pnlQuantityRemovedBorder;
        private System.Windows.Forms.Panel pnlQuantityRemovedInput;
        private System.Windows.Forms.Label lblQuantityRemoved;
        private System.Windows.Forms.NumericUpDown nudQuantityRemoved;
        private System.Windows.Forms.TextBox txtPreviewQuantityRemoved;
        private System.Windows.Forms.Panel pnlReasonField;
        private System.Windows.Forms.Panel pnlReasonBorder;
        private System.Windows.Forms.Panel pnlReasonInput;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.ComboBox cmbReason;
        private System.Windows.Forms.Panel pnlBatchReferenceField;
        private System.Windows.Forms.Panel pnlBatchReferenceBorder;
        private System.Windows.Forms.Panel pnlBatchReferenceInput;
        private System.Windows.Forms.Label lblBatchReference;
        private System.Windows.Forms.TextBox txtBatchReference;
        private System.Windows.Forms.Panel pnlNotesField;
        private System.Windows.Forms.Panel pnlNotesBorder;
        private System.Windows.Forms.Panel pnlNotesInput;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblValidation;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnRecordStockOut;
        private System.Windows.Forms.TableLayoutPanel tlpStockImpactDetails;
        private System.Windows.Forms.Label lblStockImpact;
        private System.Windows.Forms.Label lblCurrentQuantity;
        private System.Windows.Forms.Label lblCurrentQuantityValue;
        private System.Windows.Forms.Label lblRemovedQuantity;
        private System.Windows.Forms.Label lblRemovedQuantityValue;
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
            this.pnlStockOutFields = new System.Windows.Forms.Panel();
            this.pnlStockImpact = new System.Windows.Forms.Panel();
            this.tlpStockOutFields = new System.Windows.Forms.TableLayoutPanel();
            this.pnlProductField = new System.Windows.Forms.Panel();
            this.pnlProductBorder = new System.Windows.Forms.Panel();
            this.pnlProductInput = new System.Windows.Forms.Panel();
            this.lblProduct = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.txtPreviewProduct = new System.Windows.Forms.TextBox();
            this.pnlQuantityRemovedField = new System.Windows.Forms.Panel();
            this.pnlQuantityRemovedBorder = new System.Windows.Forms.Panel();
            this.pnlQuantityRemovedInput = new System.Windows.Forms.Panel();
            this.lblQuantityRemoved = new System.Windows.Forms.Label();
            this.nudQuantityRemoved = new System.Windows.Forms.NumericUpDown();
            this.txtPreviewQuantityRemoved = new System.Windows.Forms.TextBox();
            this.pnlReasonField = new System.Windows.Forms.Panel();
            this.pnlReasonBorder = new System.Windows.Forms.Panel();
            this.pnlReasonInput = new System.Windows.Forms.Panel();
            this.lblReason = new System.Windows.Forms.Label();
            this.cmbReason = new System.Windows.Forms.ComboBox();
            this.pnlBatchReferenceField = new System.Windows.Forms.Panel();
            this.pnlBatchReferenceBorder = new System.Windows.Forms.Panel();
            this.pnlBatchReferenceInput = new System.Windows.Forms.Panel();
            this.lblBatchReference = new System.Windows.Forms.Label();
            this.txtBatchReference = new System.Windows.Forms.TextBox();
            this.pnlNotesField = new System.Windows.Forms.Panel();
            this.pnlNotesBorder = new System.Windows.Forms.Panel();
            this.pnlNotesInput = new System.Windows.Forms.Panel();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblValidation = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnRecordStockOut = new System.Windows.Forms.Button();
            this.tlpStockImpactDetails = new System.Windows.Forms.TableLayoutPanel();
            this.lblStockImpact = new System.Windows.Forms.Label();
            this.lblCurrentQuantity = new System.Windows.Forms.Label();
            this.lblCurrentQuantityValue = new System.Windows.Forms.Label();
            this.lblRemovedQuantity = new System.Windows.Forms.Label();
            this.lblRemovedQuantityValue = new System.Windows.Forms.Label();
            this.pnlStockImpactDivider = new System.Windows.Forms.Panel();
            this.lblNewQuantity = new System.Windows.Forms.Label();
            this.lblNewQuantityValue = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.tlpModalContent.SuspendLayout();
            this.pnlStockOutFields.SuspendLayout();
            this.pnlStockImpact.SuspendLayout();
            this.tlpStockOutFields.SuspendLayout();
            this.pnlProductField.SuspendLayout();
            this.pnlProductBorder.SuspendLayout();
            this.pnlProductInput.SuspendLayout();
            this.pnlQuantityRemovedField.SuspendLayout();
            this.pnlQuantityRemovedBorder.SuspendLayout();
            this.pnlQuantityRemovedInput.SuspendLayout();
            this.pnlReasonField.SuspendLayout();
            this.pnlReasonBorder.SuspendLayout();
            this.pnlReasonInput.SuspendLayout();
            this.pnlBatchReferenceField.SuspendLayout();
            this.pnlBatchReferenceBorder.SuspendLayout();
            this.pnlBatchReferenceInput.SuspendLayout();
            this.pnlNotesField.SuspendLayout();
            this.pnlNotesBorder.SuspendLayout();
            this.pnlNotesInput.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.tlpStockImpactDetails.SuspendLayout();
            this.pnlStockImpactDivider.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantityRemoved)).BeginInit();
            this.SuspendLayout();
            // pnlHeader
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1022, 56);
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            // lblModalTitle
            this.lblModalTitle.Name = "lblModalTitle";
            this.lblModalTitle.Text = "Record stock out";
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
            // pnlStockOutFields
            this.pnlStockOutFields.Name = "pnlStockOutFields";
            this.pnlStockOutFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStockOutFields.Size = new System.Drawing.Size(685, 336);
            this.pnlStockOutFields.Margin = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.pnlStockOutFields.TabIndex = 0;
            // pnlStockImpact
            this.pnlStockImpact.Name = "pnlStockImpact";
            this.pnlStockImpact.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStockImpact.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlStockImpact.Padding = new System.Windows.Forms.Padding(20);
            this.pnlStockImpact.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStockImpact.Size = new System.Drawing.Size(317, 336);
            this.pnlStockImpact.TabIndex = 1;
            this.tlpModalContent.Controls.Add(this.pnlStockOutFields, 0, 0);
            this.tlpModalContent.Controls.Add(this.pnlStockImpact, 1, 0);
            // tlpStockOutFields
            this.tlpStockOutFields.Name = "tlpStockOutFields";
            this.tlpStockOutFields.ColumnCount = 2;
            this.tlpStockOutFields.RowCount = 3;
            this.tlpStockOutFields.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpStockOutFields.Margin = new System.Windows.Forms.Padding(0);
            this.tlpStockOutFields.Size = new System.Drawing.Size(685, 292);
            this.tlpStockOutFields.TabIndex = 0;
            this.tlpStockOutFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStockOutFields.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpStockOutFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpStockOutFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33F));
            this.tlpStockOutFields.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 34F));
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
            this.tlpStockOutFields.Controls.Add(this.pnlProductField, 0, 0);
            // pnlQuantityRemovedField
            this.pnlQuantityRemovedField.Name = "pnlQuantityRemovedField";
            this.pnlQuantityRemovedField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuantityRemovedField.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlQuantityRemovedField.Size = new System.Drawing.Size(332, 90);
            this.pnlQuantityRemovedField.TabIndex = 1;
            // pnlQuantityRemovedBorder
            this.pnlQuantityRemovedBorder.Name = "pnlQuantityRemovedBorder";
            this.pnlQuantityRemovedBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlQuantityRemovedBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlQuantityRemovedBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlQuantityRemovedBorder.Size = new System.Drawing.Size(332, 44);
            this.pnlQuantityRemovedBorder.TabIndex = 1;
            // pnlQuantityRemovedInput
            this.pnlQuantityRemovedInput.Name = "pnlQuantityRemovedInput";
            this.pnlQuantityRemovedInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlQuantityRemovedInput.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlQuantityRemovedInput.Padding = new System.Windows.Forms.Padding(10, 9, 10, 7);
            this.pnlQuantityRemovedInput.Size = new System.Drawing.Size(330, 42);
            this.pnlQuantityRemovedBorder.Controls.Add(this.pnlQuantityRemovedInput);
            // lblQuantityRemoved
            this.lblQuantityRemoved.Name = "lblQuantityRemoved";
            this.lblQuantityRemoved.Text = "Quantity removed";
            this.lblQuantityRemoved.UseCompatibleTextRendering = true;
            this.lblQuantityRemoved.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblQuantityRemoved.Size = new System.Drawing.Size(332, 23);
            this.lblQuantityRemoved.Font = new System.Drawing.Font("Poppins Medium", 9F);
            this.lblQuantityRemoved.TabIndex = 0;
            // nudQuantityRemoved
            this.nudQuantityRemoved.Name = "nudQuantityRemoved";
            this.nudQuantityRemoved.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nudQuantityRemoved.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.nudQuantityRemoved.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.nudQuantityRemoved.Font = new System.Drawing.Font("Poppins", 10F);
            this.nudQuantityRemoved.AccessibleName = "Quantity removed";
            this.nudQuantityRemoved.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.nudQuantityRemoved.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudQuantityRemoved.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQuantityRemoved.Value = new decimal(new int[] { 3, 0, 0, 0 });
            this.pnlQuantityRemovedInput.Controls.Add(this.nudQuantityRemoved);
            this.txtPreviewQuantityRemoved.Name = "txtPreviewQuantityRemoved";
            this.txtPreviewQuantityRemoved.AccessibleName = "Quantity removed";
            this.txtPreviewQuantityRemoved.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtPreviewQuantityRemoved.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtPreviewQuantityRemoved.Font = new System.Drawing.Font("Poppins", 10F);
            this.txtPreviewQuantityRemoved.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPreviewQuantityRemoved.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPreviewQuantityRemoved.Visible = false;
            this.pnlQuantityRemovedInput.Controls.Add(this.txtPreviewQuantityRemoved);
            this.pnlQuantityRemovedField.Controls.Add(this.pnlQuantityRemovedBorder);
            this.pnlQuantityRemovedField.Controls.Add(this.lblQuantityRemoved);
            this.tlpStockOutFields.Controls.Add(this.pnlQuantityRemovedField, 1, 0);
            // pnlReasonField
            this.pnlReasonField.Name = "pnlReasonField";
            this.pnlReasonField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReasonField.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.pnlReasonField.Size = new System.Drawing.Size(332, 90);
            this.pnlReasonField.TabIndex = 2;
            // pnlReasonBorder
            this.pnlReasonBorder.Name = "pnlReasonBorder";
            this.pnlReasonBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlReasonBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlReasonBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlReasonBorder.Size = new System.Drawing.Size(332, 44);
            this.pnlReasonBorder.TabIndex = 1;
            // pnlReasonInput
            this.pnlReasonInput.Name = "pnlReasonInput";
            this.pnlReasonInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReasonInput.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlReasonInput.Padding = new System.Windows.Forms.Padding(10, 9, 10, 7);
            this.pnlReasonInput.Size = new System.Drawing.Size(330, 42);
            this.pnlReasonBorder.Controls.Add(this.pnlReasonInput);
            // lblReason
            this.lblReason.Name = "lblReason";
            this.lblReason.Text = "Reason";
            this.lblReason.UseCompatibleTextRendering = true;
            this.lblReason.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblReason.Size = new System.Drawing.Size(332, 23);
            this.lblReason.Font = new System.Drawing.Font("Poppins Medium", 9F);
            this.lblReason.TabIndex = 0;
            // cmbReason
            this.cmbReason.Name = "cmbReason";
            this.cmbReason.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbReason.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.cmbReason.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.cmbReason.Font = new System.Drawing.Font("Poppins", 10F);
            this.cmbReason.AccessibleName = "Reason";
            this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReason.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.pnlReasonInput.Controls.Add(this.cmbReason);
            this.pnlReasonField.Controls.Add(this.pnlReasonBorder);
            this.pnlReasonField.Controls.Add(this.lblReason);
            this.tlpStockOutFields.Controls.Add(this.pnlReasonField, 0, 1);
            // pnlBatchReferenceField
            this.pnlBatchReferenceField.Name = "pnlBatchReferenceField";
            this.pnlBatchReferenceField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBatchReferenceField.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.pnlBatchReferenceField.Size = new System.Drawing.Size(332, 90);
            this.pnlBatchReferenceField.TabIndex = 3;
            // pnlBatchReferenceBorder
            this.pnlBatchReferenceBorder.Name = "pnlBatchReferenceBorder";
            this.pnlBatchReferenceBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBatchReferenceBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlBatchReferenceBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlBatchReferenceBorder.Size = new System.Drawing.Size(332, 44);
            this.pnlBatchReferenceBorder.TabIndex = 1;
            // pnlBatchReferenceInput
            this.pnlBatchReferenceInput.Name = "pnlBatchReferenceInput";
            this.pnlBatchReferenceInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBatchReferenceInput.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.pnlBatchReferenceInput.Padding = new System.Windows.Forms.Padding(10, 9, 10, 7);
            this.pnlBatchReferenceInput.Size = new System.Drawing.Size(330, 42);
            this.pnlBatchReferenceBorder.Controls.Add(this.pnlBatchReferenceInput);
            // lblBatchReference
            this.lblBatchReference.Name = "lblBatchReference";
            this.lblBatchReference.Text = "Batch reference (optional)";
            this.lblBatchReference.UseCompatibleTextRendering = true;
            this.lblBatchReference.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBatchReference.Size = new System.Drawing.Size(332, 23);
            this.lblBatchReference.Font = new System.Drawing.Font("Poppins Medium", 9F);
            this.lblBatchReference.TabIndex = 0;
            // txtBatchReference
            this.txtBatchReference.Name = "txtBatchReference";
            this.txtBatchReference.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBatchReference.BackColor = System.Drawing.Color.FromArgb(246, 244, 238);
            this.txtBatchReference.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.txtBatchReference.Font = new System.Drawing.Font("Poppins", 10F);
            this.txtBatchReference.AccessibleName = "Batch reference (optional)";
            this.txtBatchReference.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBatchReference.Text = "MILK-1205";
            this.txtBatchReference.MaxLength = 100;
            this.pnlBatchReferenceInput.Controls.Add(this.txtBatchReference);
            this.pnlBatchReferenceField.Controls.Add(this.pnlBatchReferenceBorder);
            this.pnlBatchReferenceField.Controls.Add(this.lblBatchReference);
            this.tlpStockOutFields.Controls.Add(this.pnlBatchReferenceField, 1, 1);
            // pnlNotesField
            this.pnlNotesField.Name = "pnlNotesField";
            this.pnlNotesField.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNotesField.Margin = new System.Windows.Forms.Padding(0);
            this.pnlNotesField.Size = new System.Drawing.Size(685, 90);
            this.pnlNotesField.TabIndex = 4;
            // pnlNotesBorder
            this.pnlNotesBorder.Name = "pnlNotesBorder";
            this.pnlNotesBorder.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNotesBorder.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.pnlNotesBorder.Padding = new System.Windows.Forms.Padding(1);
            this.pnlNotesBorder.Size = new System.Drawing.Size(685, 44);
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
            this.lblNotes.Size = new System.Drawing.Size(685, 23);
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
            this.txtNotes.Text = "Removed three expired cartons from available stock.";
            this.txtNotes.Multiline = true;
            this.txtNotes.WordWrap = true;
            this.txtNotes.MaxLength = 500;
            this.pnlNotesInput.Controls.Add(this.txtNotes);
            this.pnlNotesField.Controls.Add(this.pnlNotesBorder);
            this.pnlNotesField.Controls.Add(this.lblNotes);
            this.tlpStockOutFields.Controls.Add(this.pnlNotesField, 0, 2);
            this.tlpStockOutFields.SetColumnSpan(this.pnlNotesField, 2);
            // pnlFooter
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Size = new System.Drawing.Size(685, 44);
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
            // btnRecordStockOut
            this.btnRecordStockOut.Name = "btnRecordStockOut";
            this.btnRecordStockOut.Text = "Record stock out";
            this.btnRecordStockOut.BackColor = System.Drawing.Color.FromArgb(255, 216, 95);
            this.btnRecordStockOut.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.btnRecordStockOut.Size = new System.Drawing.Size(132, 42);
            this.btnRecordStockOut.Location = new System.Drawing.Point(553, 2);
            this.btnRecordStockOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecordStockOut.FlatAppearance.BorderSize = 0;
            this.btnRecordStockOut.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.btnRecordStockOut.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(242, 200, 75);
            this.btnRecordStockOut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecordStockOut.UseVisualStyleBackColor = false;
            this.btnRecordStockOut.UseCompatibleTextRendering = true;
            this.btnRecordStockOut.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.btnRecordStockOut.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnRecordStockOut.TabIndex = 1;
            this.pnlFooter.Controls.Add(this.btnRecordStockOut);
            this.pnlStockOutFields.Controls.Add(this.tlpStockOutFields);
            // lblValidation
            this.lblValidation.Name = "lblValidation";
            this.lblValidation.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblValidation.Location = new System.Drawing.Point(82, 2);
            this.lblValidation.Size = new System.Drawing.Size(459, 42);
            this.lblValidation.ForeColor = System.Drawing.Color.FromArgb(180, 35, 24);
            this.lblValidation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblValidation.UseCompatibleTextRendering = true;
            this.pnlFooter.Controls.Add(this.lblValidation);
            this.pnlStockOutFields.Controls.Add(this.pnlFooter);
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
            this.lblCurrentQuantityValue.Text = "18 units";
            this.lblCurrentQuantityValue.UseCompatibleTextRendering = true;
            this.lblCurrentQuantityValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCurrentQuantityValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblCurrentQuantityValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblCurrentQuantityValue.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.tlpStockImpactDetails.Controls.Add(this.lblCurrentQuantity, 0, 1);
            this.tlpStockImpactDetails.Controls.Add(this.lblCurrentQuantityValue, 1, 1);
            // lblRemovedQuantity
            this.lblRemovedQuantity.Name = "lblRemovedQuantity";
            this.lblRemovedQuantity.Text = "Removed quantity";
            this.lblRemovedQuantity.UseCompatibleTextRendering = true;
            this.lblRemovedQuantity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemovedQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRemovedQuantity.Margin = new System.Windows.Forms.Padding(0);
            this.lblRemovedQuantity.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.lblRemovedQuantity.Font = new System.Drawing.Font("Poppins", 10F);
            // lblRemovedQuantityValue
            this.lblRemovedQuantityValue.Name = "lblRemovedQuantityValue";
            this.lblRemovedQuantityValue.Text = "−3 units";
            this.lblRemovedQuantityValue.UseCompatibleTextRendering = true;
            this.lblRemovedQuantityValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRemovedQuantityValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblRemovedQuantityValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblRemovedQuantityValue.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.tlpStockImpactDetails.Controls.Add(this.lblRemovedQuantity, 0, 2);
            this.tlpStockImpactDetails.Controls.Add(this.lblRemovedQuantityValue, 1, 2);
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
            this.lblNewQuantityValue.Text = "15 units";
            this.lblNewQuantityValue.UseCompatibleTextRendering = true;
            this.lblNewQuantityValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNewQuantityValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblNewQuantityValue.Margin = new System.Windows.Forms.Padding(0);
            this.lblNewQuantityValue.Font = new System.Drawing.Font("Poppins SemiBold", 10F);
            this.tlpStockImpactDetails.Controls.Add(this.lblNewQuantity, 0, 4);
            this.tlpStockImpactDetails.Controls.Add(this.lblNewQuantityValue, 1, 4);
            this.cmbReason.Items.AddRange(new object[] { "Select reason", "Expired items", "Damaged items", "Spoiled items", "Lost or missing items", "Returned to supplier", "Other" });
            this.cmbReason.SelectedIndexChanged += new System.EventHandler(this.cmbProduct_SelectedIndexChanged);
            this.cmbProduct.SelectedIndexChanged += new System.EventHandler(this.cmbProduct_SelectedIndexChanged);
            this.nudQuantityRemoved.ValueChanged += new System.EventHandler(this.nudQuantityRemoved_ValueChanged);
            this.nudQuantityRemoved.TextChanged += new System.EventHandler(this.nudQuantityRemoved_ValueChanged);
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
            this.Name = "frmClerkStockOut";
            this.Padding = new System.Windows.Forms.Padding(24);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Record Stock Out";
            this.Controls.Add(this.tlpModalContent);
            this.Controls.Add(this.pnlHeader);
            this.roundedCorners.SetCornerRadius(this.pnlStockImpact, 12);
            this.roundedCorners.SetCornerRadius(this.pnlProductBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlProductInput, 7);
            this.roundedCorners.SetCornerRadius(this.pnlQuantityRemovedBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlQuantityRemovedInput, 7);
            this.roundedCorners.SetCornerRadius(this.pnlReasonBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlReasonInput, 7);
            this.roundedCorners.SetCornerRadius(this.pnlBatchReferenceBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlBatchReferenceInput, 7);
            this.roundedCorners.SetCornerRadius(this.pnlNotesBorder, 8);
            this.roundedCorners.SetCornerRadius(this.pnlNotesInput, 7);
            this.roundedCorners.SetCornerRadius(this.btnCancel, 8);
            this.roundedCorners.SetCornerRadius(this.btnRecordStockOut, 8);
            this.roundedCorners.SetCornerRadius(this, 14);
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantityRemoved)).EndInit();
            this.pnlStockImpactDivider.ResumeLayout(false);
            this.tlpStockImpactDetails.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            this.pnlNotesInput.ResumeLayout(false);
            this.pnlNotesBorder.ResumeLayout(false);
            this.pnlNotesField.ResumeLayout(false);
            this.pnlBatchReferenceInput.ResumeLayout(false);
            this.pnlBatchReferenceBorder.ResumeLayout(false);
            this.pnlBatchReferenceField.ResumeLayout(false);
            this.pnlReasonInput.ResumeLayout(false);
            this.pnlReasonBorder.ResumeLayout(false);
            this.pnlReasonField.ResumeLayout(false);
            this.pnlQuantityRemovedInput.ResumeLayout(false);
            this.pnlQuantityRemovedBorder.ResumeLayout(false);
            this.pnlQuantityRemovedField.ResumeLayout(false);
            this.pnlProductInput.ResumeLayout(false);
            this.pnlProductBorder.ResumeLayout(false);
            this.pnlProductField.ResumeLayout(false);
            this.tlpStockOutFields.ResumeLayout(false);
            this.pnlStockImpact.ResumeLayout(false);
            this.pnlStockOutFields.ResumeLayout(false);
            this.tlpModalContent.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
