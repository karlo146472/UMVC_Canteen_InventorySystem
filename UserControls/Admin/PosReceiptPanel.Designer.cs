namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    partial class PosReceiptPanel
    {
        private System.ComponentModel.IContainer components = null;
        private UMVC_Canteen_InventorySystem.Utilities.RoundedCorners roundedCorners;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.TextBox previewSaleMeta;
        private System.Windows.Forms.Label previewPaid;
        private System.Windows.Forms.Label previewReceived;
        private System.Windows.Forms.Label previewChange;
        private System.Windows.Forms.Label printerDot;
        private System.Windows.Forms.Label printerStatus;
        private System.Windows.Forms.Label previewReceiptDate;
        private System.Windows.Forms.TextBox previewReceiptId;
        private System.Windows.Forms.Label previewRegisterId;
        private System.Windows.Forms.TextBox previewCashier;
        private System.Windows.Forms.Label previewCoffeeTotal;
        private System.Windows.Forms.Label previewChipsTotal;
        private System.Windows.Forms.Label previewCroissantTotal;
        private System.Windows.Forms.Label previewSubtotal;
        private System.Windows.Forms.Label previewTax;
        private System.Windows.Forms.Label previewTotal;
        private System.Windows.Forms.Label previewCash;
        private System.Windows.Forms.Label previewChangeLine;
        private System.Windows.Forms.Label previewCoffee;
        private System.Windows.Forms.Label previewChips;
        private System.Windows.Forms.Label previewCroissant;
        private System.Windows.Forms.Button closeReceipt;
        private System.Windows.Forms.Panel previewHeaderRule;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.confirmation = new System.Windows.Forms.Panel();
            this.successTile = new System.Windows.Forms.Panel();
            this.successIcon = new System.Windows.Forms.PictureBox();
            this.success = new System.Windows.Forms.Label();
            this.confirmRule = new System.Windows.Forms.Panel();
            this.paid = new System.Windows.Forms.Label();
            this.received = new System.Windows.Forms.Label();
            this.change = new System.Windows.Forms.Label();
            this.print = new System.Windows.Forms.Button();
            this.next = new System.Windows.Forms.Button();
            this.paper = new System.Windows.Forms.Panel();
            this.logo = new System.Windows.Forms.PictureBox();
            this.store = new System.Windows.Forms.Label();
            this.receiptTitle = new System.Windows.Forms.Label();
            this.paperRule0 = new System.Windows.Forms.Panel();
            this.paperRule1 = new System.Windows.Forms.Panel();
            this.paperRule2 = new System.Windows.Forms.Panel();
            this.paperRule3 = new System.Windows.Forms.Panel();
            this.receiptId = new System.Windows.Forms.Label();
            this.registerId = new System.Windows.Forms.Label();
            this.cashier = new System.Windows.Forms.Label();
            this.sub = new System.Windows.Forms.Label();
            this.tax = new System.Windows.Forms.Label();
            this.total = new System.Windows.Forms.Label();
            this.cash = new System.Windows.Forms.Label();
            this.changeLine = new System.Windows.Forms.Label();
            this.thanks = new System.Windows.Forms.Label();
            this.header = new System.Windows.Forms.Panel();
            this.breadcrumb = new System.Windows.Forms.Label();
            this.columns = new System.Windows.Forms.TableLayoutPanel();
            this.primary = new System.Windows.Forms.Panel();
            this.title = new System.Windows.Forms.Label();
            this.intro = new System.Windows.Forms.Label();
            this.secondary = new System.Windows.Forms.Panel();
            this.previewTitle = new System.Windows.Forms.Label();
            this.roundedCorners = new UMVC_Canteen_InventorySystem.Utilities.RoundedCorners(this.components);
            this.confirmation.SuspendLayout();
            this.successTile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.successIcon)).BeginInit();
            this.paper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.header.SuspendLayout();
            this.columns.SuspendLayout();
            this.primary.SuspendLayout();
            this.secondary.SuspendLayout();
            this.SuspendLayout();
            // 
            // confirmation
            // 
            this.confirmation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.confirmation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.confirmation.Controls.Add(this.successTile);
            this.confirmation.Controls.Add(this.success);
            this.confirmation.Controls.Add(this.confirmRule);
            this.confirmation.Controls.Add(this.paid);
            this.confirmation.Controls.Add(this.received);
            this.confirmation.Controls.Add(this.change);
            this.confirmation.Location = new System.Drawing.Point(0, 90);
            this.confirmation.Name = "confirmation";
            this.confirmation.Size = new System.Drawing.Size(623, 245);
            this.confirmation.TabIndex = 2;
            // 
            // successTile
            // 
            this.successTile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(233)))));
            this.successTile.Controls.Add(this.successIcon);
            this.successTile.Location = new System.Drawing.Point(25, 25);
            this.successTile.Name = "successTile";
            this.successTile.Size = new System.Drawing.Size(50, 50);
            this.successTile.TabIndex = 0;
            // 
            // successIcon
            // 
            this.successIcon.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.ReceiptCheck;
            this.successIcon.Location = new System.Drawing.Point(11, 11);
            this.successIcon.Name = "successIcon";
            this.successIcon.Size = new System.Drawing.Size(28, 28);
            this.successIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.successIcon.TabIndex = 0;
            this.successIcon.TabStop = false;
            // 
            // success
            // 
            this.success.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.success.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.success.Location = new System.Drawing.Point(87, 20);
            this.success.Name = "success";
            this.success.Size = new System.Drawing.Size(280, 40);
            this.success.TabIndex = 1;
            this.success.Text = "Payment successful";
            this.success.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // confirmRule
            // 
            this.confirmRule.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.confirmRule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.confirmRule.Location = new System.Drawing.Point(25, 92);
            this.confirmRule.Name = "confirmRule";
            this.confirmRule.Size = new System.Drawing.Size(573, 1);
            this.confirmRule.TabIndex = 2;
            // 
            // paid
            // 
            this.paid.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.paid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.paid.Location = new System.Drawing.Point(25, 104);
            this.paid.Name = "paid";
            this.paid.Size = new System.Drawing.Size(220, 32);
            this.paid.TabIndex = 3;
            this.paid.Text = "Total paid";
            this.paid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // received
            // 
            this.received.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.received.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.received.Location = new System.Drawing.Point(25, 139);
            this.received.Name = "received";
            this.received.Size = new System.Drawing.Size(220, 32);
            this.received.TabIndex = 4;
            this.received.Text = "Cash received";
            this.received.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // change
            // 
            this.change.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.change.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(101)))), ((int)(((byte)(72)))));
            this.change.Location = new System.Drawing.Point(25, 181);
            this.change.Name = "change";
            this.change.Size = new System.Drawing.Size(220, 32);
            this.change.TabIndex = 5;
            this.change.Text = "Change to give";
            this.change.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // print
            // 
            this.print.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.print.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.print.FlatAppearance.BorderSize = 0;
            this.print.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.print.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.print.Location = new System.Drawing.Point(0, 354);
            this.print.Name = "print";
            this.print.Size = new System.Drawing.Size(112, 47);
            this.print.TabIndex = 3;
            this.print.Text = "Print receipt";
            this.print.UseVisualStyleBackColor = false;
            // 
            // next
            // 
            this.next.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.next.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.next.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.next.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.next.Location = new System.Drawing.Point(124, 353);
            this.next.Name = "next";
            this.next.Size = new System.Drawing.Size(129, 49);
            this.next.TabIndex = 4;
            this.next.Text = "Start next sale";
            this.next.UseVisualStyleBackColor = false;
            this.next.Click += new System.EventHandler(this.NextClick);
            // 
            // paper
            // 
            this.paper.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.paper.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.paper.Controls.Add(this.logo);
            this.paper.Controls.Add(this.store);
            this.paper.Controls.Add(this.receiptTitle);
            this.paper.Controls.Add(this.paperRule0);
            this.paper.Controls.Add(this.paperRule1);
            this.paper.Controls.Add(this.paperRule2);
            this.paper.Controls.Add(this.paperRule3);
            this.paper.Controls.Add(this.receiptId);
            this.paper.Controls.Add(this.registerId);
            this.paper.Controls.Add(this.cashier);
            this.paper.Controls.Add(this.sub);
            this.paper.Controls.Add(this.tax);
            this.paper.Controls.Add(this.total);
            this.paper.Controls.Add(this.cash);
            this.paper.Controls.Add(this.changeLine);
            this.paper.Controls.Add(this.thanks);
            this.paper.Location = new System.Drawing.Point(0, 44);
            this.paper.Name = "paper";
            this.paper.Size = new System.Drawing.Size(511, 639);
            this.paper.TabIndex = 1;
            // 
            // logo
            // 
            this.logo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.logo.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.ReceiptBrand;
            this.logo.Location = new System.Drawing.Point(213, 27);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(84, 52);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 0;
            this.logo.TabStop = false;
            // 
            // store
            // 
            this.store.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.store.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.store.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.store.Location = new System.Drawing.Point(12, 79);
            this.store.Name = "store";
            this.store.Size = new System.Drawing.Size(487, 36);
            this.store.TabIndex = 1;
            this.store.Text = "UMVC Canteen";
            this.store.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // receiptTitle
            // 
            this.receiptTitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.receiptTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.receiptTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(69)))), ((int)(((byte)(28)))));
            this.receiptTitle.Location = new System.Drawing.Point(12, 113);
            this.receiptTitle.Name = "receiptTitle";
            this.receiptTitle.Size = new System.Drawing.Size(487, 23);
            this.receiptTitle.TabIndex = 2;
            this.receiptTitle.Text = "SALES RECEIPT";
            this.receiptTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // paperRule0
            // 
            this.paperRule0.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.paperRule0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.paperRule0.Location = new System.Drawing.Point(27, 168);
            this.paperRule0.Name = "paperRule0";
            this.paperRule0.Size = new System.Drawing.Size(457, 1);
            this.paperRule0.TabIndex = 3;
            // 
            // paperRule1
            // 
            this.paperRule1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.paperRule1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.paperRule1.Location = new System.Drawing.Point(27, 283);
            this.paperRule1.Name = "paperRule1";
            this.paperRule1.Size = new System.Drawing.Size(457, 1);
            this.paperRule1.TabIndex = 4;
            // 
            // paperRule2
            // 
            this.paperRule2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.paperRule2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.paperRule2.Location = new System.Drawing.Point(27, 398);
            this.paperRule2.Name = "paperRule2";
            this.paperRule2.Size = new System.Drawing.Size(457, 1);
            this.paperRule2.TabIndex = 5;
            // 
            // paperRule3
            // 
            this.paperRule3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.paperRule3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.paperRule3.Location = new System.Drawing.Point(27, 579);
            this.paperRule3.Name = "paperRule3";
            this.paperRule3.Size = new System.Drawing.Size(457, 1);
            this.paperRule3.TabIndex = 6;
            // 
            // receiptId
            // 
            this.receiptId.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.receiptId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.receiptId.Location = new System.Drawing.Point(27, 179);
            this.receiptId.Name = "receiptId";
            this.receiptId.Size = new System.Drawing.Size(104, 28);
            this.receiptId.TabIndex = 7;
            this.receiptId.Text = "Receipt";
            this.receiptId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // registerId
            // 
            this.registerId.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.registerId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.registerId.Location = new System.Drawing.Point(27, 212);
            this.registerId.Name = "registerId";
            this.registerId.Size = new System.Drawing.Size(240, 28);
            this.registerId.TabIndex = 8;
            this.registerId.Text = "Register";
            this.registerId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cashier
            // 
            this.cashier.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.cashier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.cashier.Location = new System.Drawing.Point(27, 245);
            this.cashier.Name = "cashier";
            this.cashier.Size = new System.Drawing.Size(104, 28);
            this.cashier.TabIndex = 9;
            this.cashier.Text = "Cashier";
            this.cashier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sub
            // 
            this.sub.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.sub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.sub.Location = new System.Drawing.Point(27, 409);
            this.sub.Name = "sub";
            this.sub.Size = new System.Drawing.Size(240, 28);
            this.sub.TabIndex = 10;
            this.sub.Text = "Subtotal";
            this.sub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tax
            // 
            this.tax.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.tax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.tax.Location = new System.Drawing.Point(27, 442);
            this.tax.Name = "tax";
            this.tax.Size = new System.Drawing.Size(240, 28);
            this.tax.TabIndex = 11;
            this.tax.Text = "Sales tax (8%)";
            this.tax.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // total
            // 
            this.total.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Bold);
            this.total.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.total.Location = new System.Drawing.Point(27, 475);
            this.total.Name = "total";
            this.total.Size = new System.Drawing.Size(240, 28);
            this.total.TabIndex = 12;
            this.total.Text = "TOTAL";
            this.total.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cash
            // 
            this.cash.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.cash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.cash.Location = new System.Drawing.Point(27, 508);
            this.cash.Name = "cash";
            this.cash.Size = new System.Drawing.Size(240, 28);
            this.cash.TabIndex = 13;
            this.cash.Text = "Cash received";
            this.cash.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // changeLine
            // 
            this.changeLine.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.changeLine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.changeLine.Location = new System.Drawing.Point(27, 541);
            this.changeLine.Name = "changeLine";
            this.changeLine.Size = new System.Drawing.Size(240, 28);
            this.changeLine.TabIndex = 14;
            this.changeLine.Text = "Change";
            this.changeLine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // thanks
            // 
            this.thanks.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.thanks.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.thanks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.thanks.Location = new System.Drawing.Point(12, 587);
            this.thanks.Name = "thanks";
            this.thanks.Size = new System.Drawing.Size(487, 34);
            this.thanks.TabIndex = 15;
            this.thanks.Text = "Thank you for your purchase!";
            this.thanks.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // header
            // 
            this.header.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.header.Controls.Add(this.breadcrumb);
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(1214, 72);
            this.header.TabIndex = 0;
            // 
            // breadcrumb
            // 
            this.breadcrumb.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.breadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.breadcrumb.Location = new System.Drawing.Point(28, 0);
            this.breadcrumb.Name = "breadcrumb";
            this.breadcrumb.Size = new System.Drawing.Size(350, 72);
            this.breadcrumb.TabIndex = 0;
            this.breadcrumb.Text = "UMVC Canteen   /   Point of Sale";
            this.breadcrumb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // columns
            // 
            this.columns.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.columns.ColumnCount = 2;
            this.columns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54.922F));
            this.columns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.078F));
            this.columns.Controls.Add(this.primary, 0, 0);
            this.columns.Controls.Add(this.secondary, 1, 0);
            this.columns.Location = new System.Drawing.Point(28, 100);
            this.columns.Margin = new System.Windows.Forms.Padding(0);
            this.columns.Name = "columns";
            this.columns.RowCount = 1;
            this.columns.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.columns.Size = new System.Drawing.Size(1158, 695);
            this.columns.TabIndex = 1;
            // 
            // primary
            // 
            this.primary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.primary.Controls.Add(this.title);
            this.primary.Controls.Add(this.intro);
            this.primary.Controls.Add(this.confirmation);
            this.primary.Controls.Add(this.print);
            this.primary.Controls.Add(this.next);
            this.primary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.primary.Location = new System.Drawing.Point(0, 0);
            this.primary.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.primary.Name = "primary";
            this.primary.Size = new System.Drawing.Size(623, 695);
            this.primary.TabIndex = 0;
            // 
            // title
            // 
            this.title.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.title.Location = new System.Drawing.Point(0, 0);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(410, 50);
            this.title.TabIndex = 0;
            this.title.Text = "Sale complete";
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // intro
            // 
            this.intro.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.intro.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.intro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.intro.Location = new System.Drawing.Point(0, 47);
            this.intro.Name = "intro";
            this.intro.Size = new System.Drawing.Size(623, 38);
            this.intro.TabIndex = 1;
            this.intro.Text = "Payment accepted. Give the customer their change and receipt.";
            this.intro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // secondary
            // 
            this.secondary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.secondary.Controls.Add(this.previewTitle);
            this.secondary.Controls.Add(this.paper);
            this.secondary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.secondary.Location = new System.Drawing.Point(647, 0);
            this.secondary.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.secondary.Name = "secondary";
            this.secondary.Size = new System.Drawing.Size(511, 695);
            this.secondary.TabIndex = 1;
            // 
            // previewTitle
            // 
            this.previewTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.previewTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.previewTitle.Location = new System.Drawing.Point(0, 0);
            this.previewTitle.Name = "previewTitle";
            this.previewTitle.Size = new System.Drawing.Size(290, 30);
            this.previewTitle.TabIndex = 0;
            this.previewTitle.Text = "Receipt preview";
            this.previewTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PosReceiptPanel
            // 
            this.previewSaleMeta = new System.Windows.Forms.TextBox();
            this.previewSaleMeta.Name = "previewSaleMeta";
            this.previewSaleMeta.ReadOnly = true; this.previewSaleMeta.BorderStyle = System.Windows.Forms.BorderStyle.None; this.previewSaleMeta.BackColor = System.Drawing.Color.White; this.previewSaleMeta.AccessibleName = "Receipt number and payment method";
            this.previewSaleMeta.Text = "Sale #0148 · Cash · 2:42 PM";
            this.previewSaleMeta.Location = new System.Drawing.Point(87, 58);
            this.previewSaleMeta.Size = new System.Drawing.Size(512, 26);
            this.previewSaleMeta.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Regular);
            this.previewSaleMeta.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.previewSaleMeta.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.previewSaleMeta.Visible = false;
            this.confirmation.Controls.Add(this.previewSaleMeta);
            this.previewPaid = new System.Windows.Forms.Label();
            this.previewPaid.Name = "previewPaid";
            this.previewPaid.Text = "₱20.52";
            this.previewPaid.Location = new System.Drawing.Point(440, 104);
            this.previewPaid.Size = new System.Drawing.Size(158, 32);
            this.previewPaid.Font = new System.Drawing.Font("Poppins", 11F, System.Drawing.FontStyle.Bold);
            this.previewPaid.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewPaid.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewPaid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewPaid.Visible = false;
            this.confirmation.Controls.Add(this.previewPaid);
            this.previewReceived = new System.Windows.Forms.Label();
            this.previewReceived.Name = "previewReceived";
            this.previewReceived.Text = "₱25.00";
            this.previewReceived.Location = new System.Drawing.Point(440, 139);
            this.previewReceived.Size = new System.Drawing.Size(158, 32);
            this.previewReceived.Font = new System.Drawing.Font("Poppins", 11F, System.Drawing.FontStyle.Bold);
            this.previewReceived.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewReceived.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewReceived.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewReceived.Visible = false;
            this.confirmation.Controls.Add(this.previewReceived);
            this.previewChange = new System.Windows.Forms.Label();
            this.previewChange.Name = "previewChange";
            this.previewChange.Text = "₱4.48";
            this.previewChange.Location = new System.Drawing.Point(420, 175);
            this.previewChange.Size = new System.Drawing.Size(178, 46);
            this.previewChange.Font = new System.Drawing.Font("Poppins", 24F, System.Drawing.FontStyle.Bold);
            this.previewChange.ForeColor = System.Drawing.Color.FromArgb(36, 101, 72);
            this.previewChange.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewChange.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewChange.Visible = false;
            this.confirmation.Controls.Add(this.previewChange);
            this.printerDot = new System.Windows.Forms.Label();
            this.printerDot.Name = "printerDot";
            this.printerDot.Text = "●";
            this.printerDot.Location = new System.Drawing.Point(0, 420);
            this.printerDot.Size = new System.Drawing.Size(17, 26);
            this.printerDot.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.printerDot.ForeColor = System.Drawing.Color.FromArgb(36, 101, 72);
            this.printerDot.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.printerDot.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.printerDot.Visible = false;
            this.primary.Controls.Add(this.printerDot);
            this.printerStatus = new System.Windows.Forms.Label();
            this.printerStatus.Name = "printerStatus";
            this.printerStatus.Text = "Receipt printer ready";
            this.printerStatus.Location = new System.Drawing.Point(18, 420);
            this.printerStatus.Size = new System.Drawing.Size(255, 26);
            this.printerStatus.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Regular);
            this.printerStatus.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.printerStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.printerStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.printerStatus.Visible = false;
            this.primary.Controls.Add(this.printerStatus);
            this.previewReceiptDate = new System.Windows.Forms.Label();
            this.previewReceiptDate.Name = "previewReceiptDate";
            this.previewReceiptDate.Text = "05 Dec 2026 · 2:42 PM";
            this.previewReceiptDate.Location = new System.Drawing.Point(12, 139);
            this.previewReceiptDate.Size = new System.Drawing.Size(487, 24);
            this.previewReceiptDate.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewReceiptDate.ForeColor = System.Drawing.Color.FromArgb(109, 100, 91);
            this.previewReceiptDate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.previewReceiptDate.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.previewReceiptDate.Visible = false;
            this.paper.Controls.Add(this.previewReceiptDate);
            this.previewReceiptId = new System.Windows.Forms.TextBox();
            this.previewReceiptId.Name = "previewReceiptId";
            this.previewReceiptId.ReadOnly = true; this.previewReceiptId.BorderStyle = System.Windows.Forms.BorderStyle.None; this.previewReceiptId.BackColor = System.Drawing.Color.White; this.previewReceiptId.AccessibleName = "Receipt number";
            this.previewReceiptId.Text = "0148";
            this.previewReceiptId.Location = new System.Drawing.Point(145, 184);
            this.previewReceiptId.Size = new System.Drawing.Size(339, 24);
            this.previewReceiptId.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewReceiptId.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewReceiptId.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.previewReceiptId.Visible = false;
            this.paper.Controls.Add(this.previewReceiptId);
            this.previewRegisterId = new System.Windows.Forms.Label();
            this.previewRegisterId.Name = "previewRegisterId";
            this.previewRegisterId.Text = "01";
            this.previewRegisterId.Location = new System.Drawing.Point(315, 212);
            this.previewRegisterId.Size = new System.Drawing.Size(169, 28);
            this.previewRegisterId.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewRegisterId.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewRegisterId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewRegisterId.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewRegisterId.Visible = false;
            this.paper.Controls.Add(this.previewRegisterId);
            this.previewCashier = new System.Windows.Forms.TextBox();
            this.previewCashier.Name = "previewCashier";
            this.previewCashier.ReadOnly = true; this.previewCashier.BorderStyle = System.Windows.Forms.BorderStyle.None; this.previewCashier.BackColor = System.Drawing.Color.White; this.previewCashier.AccessibleName = "Cashier name";
            this.previewCashier.Text = "Alex Reyes";
            this.previewCashier.Location = new System.Drawing.Point(145, 250);
            this.previewCashier.Size = new System.Drawing.Size(339, 24);
            this.previewCashier.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewCashier.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewCashier.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.previewCashier.Visible = false;
            this.paper.Controls.Add(this.previewCashier);
            this.previewCoffeeTotal = new System.Windows.Forms.Label();
            this.previewCoffeeTotal.Name = "previewCoffeeTotal";
            this.previewCoffeeTotal.Text = "₱9.00";
            this.previewCoffeeTotal.Location = new System.Drawing.Point(315, 293);
            this.previewCoffeeTotal.Size = new System.Drawing.Size(169, 28);
            this.previewCoffeeTotal.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewCoffeeTotal.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewCoffeeTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewCoffeeTotal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewCoffeeTotal.Visible = false;
            this.paper.Controls.Add(this.previewCoffeeTotal);
            this.previewChipsTotal = new System.Windows.Forms.Label();
            this.previewChipsTotal.Name = "previewChipsTotal";
            this.previewChipsTotal.Text = "₱6.75";
            this.previewChipsTotal.Location = new System.Drawing.Point(315, 326);
            this.previewChipsTotal.Size = new System.Drawing.Size(169, 28);
            this.previewChipsTotal.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewChipsTotal.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewChipsTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewChipsTotal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewChipsTotal.Visible = false;
            this.paper.Controls.Add(this.previewChipsTotal);
            this.previewCroissantTotal = new System.Windows.Forms.Label();
            this.previewCroissantTotal.Name = "previewCroissantTotal";
            this.previewCroissantTotal.Text = "₱3.25";
            this.previewCroissantTotal.Location = new System.Drawing.Point(315, 359);
            this.previewCroissantTotal.Size = new System.Drawing.Size(169, 28);
            this.previewCroissantTotal.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewCroissantTotal.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewCroissantTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewCroissantTotal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewCroissantTotal.Visible = false;
            this.paper.Controls.Add(this.previewCroissantTotal);
            this.previewSubtotal = new System.Windows.Forms.Label();
            this.previewSubtotal.Name = "previewSubtotal";
            this.previewSubtotal.Text = "₱19.00";
            this.previewSubtotal.Location = new System.Drawing.Point(315, 409);
            this.previewSubtotal.Size = new System.Drawing.Size(169, 28);
            this.previewSubtotal.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewSubtotal.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewSubtotal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewSubtotal.Visible = false;
            this.paper.Controls.Add(this.previewSubtotal);
            this.previewTax = new System.Windows.Forms.Label();
            this.previewTax.Name = "previewTax";
            this.previewTax.Text = "₱1.52";
            this.previewTax.Location = new System.Drawing.Point(315, 442);
            this.previewTax.Size = new System.Drawing.Size(169, 28);
            this.previewTax.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewTax.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewTax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewTax.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewTax.Visible = false;
            this.paper.Controls.Add(this.previewTax);
            this.previewTotal = new System.Windows.Forms.Label();
            this.previewTotal.Name = "previewTotal";
            this.previewTotal.Text = "₱20.52";
            this.previewTotal.Location = new System.Drawing.Point(315, 475);
            this.previewTotal.Size = new System.Drawing.Size(169, 28);
            this.previewTotal.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewTotal.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewTotal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewTotal.Visible = false;
            this.paper.Controls.Add(this.previewTotal);
            this.previewCash = new System.Windows.Forms.Label();
            this.previewCash.Name = "previewCash";
            this.previewCash.Text = "₱25.00";
            this.previewCash.Location = new System.Drawing.Point(315, 508);
            this.previewCash.Size = new System.Drawing.Size(169, 28);
            this.previewCash.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewCash.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewCash.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewCash.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewCash.Visible = false;
            this.paper.Controls.Add(this.previewCash);
            this.previewChangeLine = new System.Windows.Forms.Label();
            this.previewChangeLine.Name = "previewChangeLine";
            this.previewChangeLine.Text = "₱4.48";
            this.previewChangeLine.Location = new System.Drawing.Point(315, 541);
            this.previewChangeLine.Size = new System.Drawing.Size(169, 28);
            this.previewChangeLine.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewChangeLine.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewChangeLine.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.previewChangeLine.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.previewChangeLine.Visible = false;
            this.paper.Controls.Add(this.previewChangeLine);
            this.previewCoffee = new System.Windows.Forms.Label();
            this.previewCoffee.Name = "previewCoffee";
            this.previewCoffee.Text = "2 × Iced Coffee";
            this.previewCoffee.Location = new System.Drawing.Point(27, 293);
            this.previewCoffee.Size = new System.Drawing.Size(290, 28);
            this.previewCoffee.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewCoffee.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewCoffee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.previewCoffee.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.previewCoffee.Visible = false;
            this.paper.Controls.Add(this.previewCoffee);
            this.previewChips = new System.Windows.Forms.Label();
            this.previewChips.Name = "previewChips";
            this.previewChips.Text = "1 × Sea Salt Chips";
            this.previewChips.Location = new System.Drawing.Point(27, 326);
            this.previewChips.Size = new System.Drawing.Size(290, 28);
            this.previewChips.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewChips.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewChips.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.previewChips.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.previewChips.Visible = false;
            this.paper.Controls.Add(this.previewChips);
            this.previewCroissant = new System.Windows.Forms.Label();
            this.previewCroissant.Name = "previewCroissant";
            this.previewCroissant.Text = "1 × Butter Croissant";
            this.previewCroissant.Location = new System.Drawing.Point(27, 359);
            this.previewCroissant.Size = new System.Drawing.Size(290, 28);
            this.previewCroissant.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular);
            this.previewCroissant.ForeColor = System.Drawing.Color.FromArgb(41, 37, 34);
            this.previewCroissant.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.previewCroissant.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left;
            this.previewCroissant.Visible = false;
            this.paper.Controls.Add(this.previewCroissant);
            this.closeReceipt = new System.Windows.Forms.Button();
            this.closeReceipt.Name = "closeReceipt";
            this.closeReceipt.AccessibleName = "Close sale confirmation";
            this.closeReceipt.Text = "×";
            this.closeReceipt.Location = new System.Drawing.Point(1142, 22);
            this.closeReceipt.Size = new System.Drawing.Size(44, 42);
            this.closeReceipt.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.closeReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeReceipt.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.closeReceipt.BackColor = System.Drawing.Color.FromArgb(244, 242, 237);
            this.closeReceipt.UseVisualStyleBackColor = false;
            this.closeReceipt.Font = new System.Drawing.Font("Poppins", 16F);
            this.closeReceipt.Visible = false;
            this.closeReceipt.Click += new System.EventHandler(this.ClosePreviewClick);
            this.header.Controls.Add(this.closeReceipt);
            this.previewHeaderRule = new System.Windows.Forms.Panel();
            this.previewHeaderRule.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.previewHeaderRule.Height = 1;
            this.previewHeaderRule.BackColor = System.Drawing.Color.FromArgb(224, 221, 214);
            this.previewHeaderRule.Visible = false;
            this.header.Controls.Add(this.previewHeaderRule);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(790, 812);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.header);
            this.Controls.Add(this.columns);
            this.Name = "PosReceiptPanel";
            this.Size = new System.Drawing.Size(1214, 960);
            this.confirmation.ResumeLayout(false);
            this.successTile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.successIcon)).EndInit();
            this.paper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.header.ResumeLayout(false);
            this.columns.ResumeLayout(false);
            this.primary.ResumeLayout(false);
            this.secondary.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label breadcrumb;
        private System.Windows.Forms.TableLayoutPanel columns;
        private System.Windows.Forms.Panel primary;
        private System.Windows.Forms.Panel secondary;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label intro;
        private System.Windows.Forms.Panel confirmation;
        private System.Windows.Forms.Panel successTile;
        private System.Windows.Forms.PictureBox successIcon;
        private System.Windows.Forms.Label success;
        private System.Windows.Forms.Panel confirmRule;
        private System.Windows.Forms.Label paid;
        private System.Windows.Forms.Label received;
        private System.Windows.Forms.Label change;
        private System.Windows.Forms.Button print;
        private System.Windows.Forms.Button next;
        private System.Windows.Forms.Label previewTitle;
        private System.Windows.Forms.Panel paper;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.Label store;
        private System.Windows.Forms.Label receiptTitle;
        private System.Windows.Forms.Panel paperRule0;
        private System.Windows.Forms.Panel paperRule1;
        private System.Windows.Forms.Panel paperRule2;
        private System.Windows.Forms.Panel paperRule3;
        private System.Windows.Forms.Label receiptId;
        private System.Windows.Forms.Label registerId;
        private System.Windows.Forms.Label cashier;
        private System.Windows.Forms.Label sub;
        private System.Windows.Forms.Label tax;
        private System.Windows.Forms.Label total;
        private System.Windows.Forms.Label cash;
        private System.Windows.Forms.Label changeLine;
        private System.Windows.Forms.Label thanks;
    }

}
