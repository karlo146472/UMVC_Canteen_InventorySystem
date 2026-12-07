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
            this.roundedCorners.SetCornerRadius(this.confirmation, 16);
            this.confirmation.Location = new System.Drawing.Point(0, 112);
            this.confirmation.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.confirmation.Name = "confirmation";
            this.confirmation.Size = new System.Drawing.Size(780, 306);
            this.confirmation.TabIndex = 2;
            // 
            // successTile
            // 
            this.successTile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(233)))));
            this.successTile.Controls.Add(this.successIcon);
            this.roundedCorners.SetCornerRadius(this.successTile, 10);
            this.successTile.Location = new System.Drawing.Point(31, 31);
            this.successTile.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.successTile.Name = "successTile";
            this.successTile.Size = new System.Drawing.Size(62, 62);
            this.successTile.TabIndex = 0;
            // 
            // successIcon
            // 
            this.successIcon.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.ReceiptCheck;
            this.successIcon.Location = new System.Drawing.Point(14, 14);
            this.successIcon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.successIcon.Name = "successIcon";
            this.successIcon.Size = new System.Drawing.Size(35, 35);
            this.successIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.successIcon.TabIndex = 0;
            this.successIcon.TabStop = false;
            // 
            // success
            // 
            this.success.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.success.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.success.Location = new System.Drawing.Point(109, 25);
            this.success.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.success.Name = "success";
            this.success.Size = new System.Drawing.Size(350, 50);
            this.success.TabIndex = 1;
            this.success.Text = "Payment successful";
            this.success.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // confirmRule
            // 
            this.confirmRule.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.confirmRule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.confirmRule.Location = new System.Drawing.Point(31, 115);
            this.confirmRule.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.confirmRule.Name = "confirmRule";
            this.confirmRule.Size = new System.Drawing.Size(718, 1);
            this.confirmRule.TabIndex = 2;
            // 
            // paid
            // 
            this.paid.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.paid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.paid.Location = new System.Drawing.Point(31, 130);
            this.paid.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.paid.Name = "paid";
            this.paid.Size = new System.Drawing.Size(275, 40);
            this.paid.TabIndex = 3;
            this.paid.Text = "Total paid";
            this.paid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // received
            // 
            this.received.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.received.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.received.Location = new System.Drawing.Point(31, 174);
            this.received.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.received.Name = "received";
            this.received.Size = new System.Drawing.Size(275, 40);
            this.received.TabIndex = 4;
            this.received.Text = "Cash received";
            this.received.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // change
            // 
            this.change.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.change.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(101)))), ((int)(((byte)(72)))));
            this.change.Location = new System.Drawing.Point(31, 226);
            this.change.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.change.Name = "change";
            this.change.Size = new System.Drawing.Size(275, 40);
            this.change.TabIndex = 5;
            this.change.Text = "Change to give";
            this.change.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // print
            // 
            this.print.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.roundedCorners.SetCornerRadius(this.print, 9);
            this.print.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.print.FlatAppearance.BorderSize = 0;
            this.print.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.print.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.print.Location = new System.Drawing.Point(0, 442);
            this.print.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.print.Name = "print";
            this.print.Size = new System.Drawing.Size(140, 59);
            this.print.TabIndex = 3;
            this.print.Text = "Print receipt";
            this.print.UseVisualStyleBackColor = false;
            // 
            // next
            // 
            this.next.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.roundedCorners.SetCornerRadius(this.next, 9);
            this.next.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.next.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.next.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.next.Location = new System.Drawing.Point(155, 441);
            this.next.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.next.Name = "next";
            this.next.Size = new System.Drawing.Size(161, 61);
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
            this.roundedCorners.SetCornerRadius(this.paper, 16);
            this.paper.Location = new System.Drawing.Point(0, 55);
            this.paper.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.paper.Name = "paper";
            this.paper.Size = new System.Drawing.Size(638, 799);
            this.paper.TabIndex = 1;
            // 
            // logo
            // 
            this.logo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.logo.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.ReceiptBrand;
            this.logo.Location = new System.Drawing.Point(266, 34);
            this.logo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(105, 65);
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
            this.store.Location = new System.Drawing.Point(15, 99);
            this.store.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.store.Name = "store";
            this.store.Size = new System.Drawing.Size(608, 45);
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
            this.receiptTitle.Location = new System.Drawing.Point(15, 141);
            this.receiptTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.receiptTitle.Name = "receiptTitle";
            this.receiptTitle.Size = new System.Drawing.Size(608, 29);
            this.receiptTitle.TabIndex = 2;
            this.receiptTitle.Text = "SALES RECEIPT";
            this.receiptTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // paperRule0
            // 
            this.paperRule0.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.paperRule0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.paperRule0.Location = new System.Drawing.Point(34, 210);
            this.paperRule0.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.paperRule0.Name = "paperRule0";
            this.paperRule0.Size = new System.Drawing.Size(570, 1);
            this.paperRule0.TabIndex = 3;
            // 
            // paperRule1
            // 
            this.paperRule1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.paperRule1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.paperRule1.Location = new System.Drawing.Point(34, 354);
            this.paperRule1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.paperRule1.Name = "paperRule1";
            this.paperRule1.Size = new System.Drawing.Size(570, 1);
            this.paperRule1.TabIndex = 4;
            // 
            // paperRule2
            // 
            this.paperRule2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.paperRule2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.paperRule2.Location = new System.Drawing.Point(34, 498);
            this.paperRule2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.paperRule2.Name = "paperRule2";
            this.paperRule2.Size = new System.Drawing.Size(570, 1);
            this.paperRule2.TabIndex = 5;
            // 
            // paperRule3
            // 
            this.paperRule3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.paperRule3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.paperRule3.Location = new System.Drawing.Point(34, 724);
            this.paperRule3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.paperRule3.Name = "paperRule3";
            this.paperRule3.Size = new System.Drawing.Size(570, 1);
            this.paperRule3.TabIndex = 6;
            // 
            // receiptId
            // 
            this.receiptId.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.receiptId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.receiptId.Location = new System.Drawing.Point(34, 224);
            this.receiptId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.receiptId.Name = "receiptId";
            this.receiptId.Size = new System.Drawing.Size(300, 35);
            this.receiptId.TabIndex = 7;
            this.receiptId.Text = "Receipt";
            this.receiptId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // registerId
            // 
            this.registerId.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.registerId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.registerId.Location = new System.Drawing.Point(34, 265);
            this.registerId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.registerId.Name = "registerId";
            this.registerId.Size = new System.Drawing.Size(300, 35);
            this.registerId.TabIndex = 8;
            this.registerId.Text = "Register";
            this.registerId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cashier
            // 
            this.cashier.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.cashier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.cashier.Location = new System.Drawing.Point(34, 306);
            this.cashier.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cashier.Name = "cashier";
            this.cashier.Size = new System.Drawing.Size(300, 35);
            this.cashier.TabIndex = 9;
            this.cashier.Text = "Cashier";
            this.cashier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // sub
            // 
            this.sub.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.sub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.sub.Location = new System.Drawing.Point(34, 511);
            this.sub.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.sub.Name = "sub";
            this.sub.Size = new System.Drawing.Size(300, 35);
            this.sub.TabIndex = 10;
            this.sub.Text = "Subtotal";
            this.sub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tax
            // 
            this.tax.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.tax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.tax.Location = new System.Drawing.Point(34, 552);
            this.tax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.tax.Name = "tax";
            this.tax.Size = new System.Drawing.Size(300, 35);
            this.tax.TabIndex = 11;
            this.tax.Text = "Sales tax (8%)";
            this.tax.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // total
            // 
            this.total.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Bold);
            this.total.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.total.Location = new System.Drawing.Point(34, 594);
            this.total.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.total.Name = "total";
            this.total.Size = new System.Drawing.Size(300, 35);
            this.total.TabIndex = 12;
            this.total.Text = "TOTAL";
            this.total.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cash
            // 
            this.cash.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.cash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.cash.Location = new System.Drawing.Point(34, 635);
            this.cash.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.cash.Name = "cash";
            this.cash.Size = new System.Drawing.Size(300, 35);
            this.cash.TabIndex = 13;
            this.cash.Text = "Cash received";
            this.cash.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // changeLine
            // 
            this.changeLine.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.changeLine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.changeLine.Location = new System.Drawing.Point(34, 676);
            this.changeLine.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.changeLine.Name = "changeLine";
            this.changeLine.Size = new System.Drawing.Size(300, 35);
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
            this.thanks.Location = new System.Drawing.Point(15, 734);
            this.thanks.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.thanks.Name = "thanks";
            this.thanks.Size = new System.Drawing.Size(608, 42);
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
            this.header.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(1518, 90);
            this.header.TabIndex = 0;
            // 
            // breadcrumb
            // 
            this.breadcrumb.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.breadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.breadcrumb.Location = new System.Drawing.Point(35, 0);
            this.breadcrumb.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.breadcrumb.Name = "breadcrumb";
            this.breadcrumb.Size = new System.Drawing.Size(438, 90);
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
            this.columns.Location = new System.Drawing.Point(35, 125);
            this.columns.Margin = new System.Windows.Forms.Padding(0);
            this.columns.Name = "columns";
            this.columns.RowCount = 1;
            this.columns.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.columns.Size = new System.Drawing.Size(1448, 869);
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
            this.primary.Margin = new System.Windows.Forms.Padding(0, 0, 15, 0);
            this.primary.Name = "primary";
            this.primary.Size = new System.Drawing.Size(780, 869);
            this.primary.TabIndex = 0;
            // 
            // title
            // 
            this.title.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.title.Location = new System.Drawing.Point(0, 0);
            this.title.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(512, 62);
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
            this.intro.Location = new System.Drawing.Point(0, 59);
            this.intro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.intro.Name = "intro";
            this.intro.Size = new System.Drawing.Size(780, 48);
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
            this.secondary.Location = new System.Drawing.Point(810, 0);
            this.secondary.Margin = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.secondary.Name = "secondary";
            this.secondary.Size = new System.Drawing.Size(638, 869);
            this.secondary.TabIndex = 1;
            // 
            // previewTitle
            // 
            this.previewTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.previewTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.previewTitle.Location = new System.Drawing.Point(0, 0);
            this.previewTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.previewTitle.Name = "previewTitle";
            this.previewTitle.Size = new System.Drawing.Size(362, 38);
            this.previewTitle.TabIndex = 0;
            this.previewTitle.Text = "Receipt preview";
            this.previewTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PosReceiptPanel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(790, 812);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.header);
            this.Controls.Add(this.columns);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "PosReceiptPanel";
            this.Size = new System.Drawing.Size(1518, 1200);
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
