namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    partial class PosPaymentPanel
    {
        private System.ComponentModel.IContainer components = null;
        private UMVC_Canteen_InventorySystem.Utilities.RoundedCorners roundedCorners;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Button card;
        private System.Windows.Forms.Button closePayment;
        private System.Windows.Forms.Panel paymentFooter;
        private System.Windows.Forms.Panel paymentFooterRule;
        private System.Windows.Forms.Panel paymentHeaderRule;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.roundedCorners = new UMVC_Canteen_InventorySystem.Utilities.RoundedCorners(this.components);
            this.entry = new System.Windows.Forms.Panel();
            this.methodLabel = new System.Windows.Forms.Label();
            this.cash = new System.Windows.Forms.Button();
            this.amount = new System.Windows.Forms.Panel();
            this.amountLabel = new System.Windows.Forms.Label();
            this.amountInput = new System.Windows.Forms.TextBox();
            this.preset = new System.Windows.Forms.TableLayoutPanel();
            this.presetKey0 = new System.Windows.Forms.Button();
            this.presetKey1 = new System.Windows.Forms.Button();
            this.presetKey2 = new System.Windows.Forms.Button();
            this.presetKey3 = new System.Windows.Forms.Button();
            this.first = new System.Windows.Forms.TableLayoutPanel();
            this.firstKey0 = new System.Windows.Forms.Button();
            this.firstKey1 = new System.Windows.Forms.Button();
            this.firstKey2 = new System.Windows.Forms.Button();
            this.second = new System.Windows.Forms.TableLayoutPanel();
            this.secondKey0 = new System.Windows.Forms.Button();
            this.secondKey1 = new System.Windows.Forms.Button();
            this.secondKey2 = new System.Windows.Forms.Button();
            this.third = new System.Windows.Forms.TableLayoutPanel();
            this.thirdKey0 = new System.Windows.Forms.Button();
            this.thirdKey1 = new System.Windows.Forms.Button();
            this.thirdKey2 = new System.Windows.Forms.Button();
            this.fourth = new System.Windows.Forms.TableLayoutPanel();
            this.fourthKey0 = new System.Windows.Forms.Button();
            this.fourthKey1 = new System.Windows.Forms.Button();
            this.fourthKey2 = new System.Windows.Forms.Button();
            this.back = new System.Windows.Forms.Button();
            this.summary = new System.Windows.Forms.Panel();
            this.summaryTitle = new System.Windows.Forms.Label();
            this.summaryMeta = new System.Windows.Forms.Label();
            this.summaryRule = new System.Windows.Forms.Panel();
            this.subtotal = new System.Windows.Forms.Label();
            this.subtotalValue = new System.Windows.Forms.Label();
            this.tax = new System.Windows.Forms.Label();
            this.taxValue = new System.Windows.Forms.Label();
            this.totalRule = new System.Windows.Forms.Panel();
            this.due = new System.Windows.Forms.Label();
            this.dueValue = new System.Windows.Forms.Label();
            this.change = new System.Windows.Forms.Panel();
            this.received = new System.Windows.Forms.Label();
            this.receivedValue = new System.Windows.Forms.Label();
            this.owed = new System.Windows.Forms.Label();
            this.owedValue = new System.Windows.Forms.Label();
            this.changeRule = new System.Windows.Forms.Panel();
            this.changeDue = new System.Windows.Forms.Label();
            this.changeValue = new System.Windows.Forms.Label();
            this.complete = new System.Windows.Forms.Button();
            this.header = new System.Windows.Forms.Panel();
            this.breadcrumb = new System.Windows.Forms.Label();
            this.columns = new System.Windows.Forms.TableLayoutPanel();
            this.primary = new System.Windows.Forms.Panel();
            this.title = new System.Windows.Forms.Label();
            this.subtitle = new System.Windows.Forms.Label();
            this.secondary = new System.Windows.Forms.Panel();
            this.entry.SuspendLayout();
            this.amount.SuspendLayout();
            this.preset.SuspendLayout();
            this.first.SuspendLayout();
            this.second.SuspendLayout();
            this.third.SuspendLayout();
            this.fourth.SuspendLayout();
            this.summary.SuspendLayout();
            this.change.SuspendLayout();
            this.header.SuspendLayout();
            this.columns.SuspendLayout();
            this.primary.SuspendLayout();
            this.secondary.SuspendLayout();
            this.SuspendLayout();
            // 
            // entry
            // 
            this.entry.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.entry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.entry.Controls.Add(this.methodLabel);
            this.entry.Controls.Add(this.cash);
            this.entry.Controls.Add(this.amount);
            this.entry.Controls.Add(this.preset);
            this.entry.Controls.Add(this.first);
            this.entry.Controls.Add(this.second);
            this.entry.Controls.Add(this.third);
            this.entry.Controls.Add(this.fourth);
            this.entry.Location = new System.Drawing.Point(0, 90);
            this.entry.Name = "entry";
            this.entry.Size = new System.Drawing.Size(701, 490);
            this.entry.TabIndex = 2;
            // 
            // methodLabel
            // 
            this.methodLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.methodLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.methodLabel.Location = new System.Drawing.Point(25, 23);
            this.methodLabel.Name = "methodLabel";
            this.methodLabel.Size = new System.Drawing.Size(200, 26);
            this.methodLabel.TabIndex = 0;
            this.methodLabel.Text = "Payment method";
            this.methodLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cash
            // 
            this.cash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.cash.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.cash.FlatAppearance.BorderSize = 0;
            this.cash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cash.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cash.Location = new System.Drawing.Point(25, 63);
            this.cash.Name = "cash";
            this.cash.Size = new System.Drawing.Size(110, 42);
            this.cash.TabIndex = 1;
            this.cash.Text = "Cash";
            this.cash.UseVisualStyleBackColor = false;
            this.cash.Click += new System.EventHandler(this.SelectCash);
            // 
            // amount
            // 
            this.amount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.amount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.amount.Controls.Add(this.amountLabel);
            this.amount.Controls.Add(this.amountInput);
            this.amount.Location = new System.Drawing.Point(25, 121);
            this.amount.Name = "amount";
            this.amount.Size = new System.Drawing.Size(651, 86);
            this.amount.TabIndex = 3;
            // 
            // amountLabel
            // 
            this.amountLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.amountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.amountLabel.Location = new System.Drawing.Point(14, 12);
            this.amountLabel.Name = "amountLabel";
            this.amountLabel.Size = new System.Drawing.Size(230, 22);
            this.amountLabel.TabIndex = 0;
            this.amountLabel.Text = "Cash received";
            this.amountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // amountInput
            // 
            this.amountInput.AccessibleName = "Cash received";
            this.amountInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.amountInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.amountInput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.amountInput.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.amountInput.Location = new System.Drawing.Point(14, 37);
            this.amountInput.Name = "amountInput";
            this.amountInput.Size = new System.Drawing.Size(604, 36);
            this.amountInput.TabIndex = 1;
            // 
            // preset
            // 
            this.preset.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.preset.ColumnCount = 4;
            this.preset.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.preset.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.preset.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.preset.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.preset.Controls.Add(this.presetKey0, 0, 0);
            this.preset.Controls.Add(this.presetKey1, 1, 0);
            this.preset.Controls.Add(this.presetKey2, 2, 0);
            this.preset.Controls.Add(this.presetKey3, 3, 0);
            this.preset.Location = new System.Drawing.Point(25, 223);
            this.preset.Margin = new System.Windows.Forms.Padding(0);
            this.preset.Name = "preset";
            this.preset.RowCount = 1;
            this.preset.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.preset.Size = new System.Drawing.Size(651, 42);
            this.preset.TabIndex = 4;
            // 
            // presetKey0
            // 
            this.presetKey0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.presetKey0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.presetKey0.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.presetKey0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.presetKey0.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.presetKey0.Location = new System.Drawing.Point(0, 0);
            this.presetKey0.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.presetKey0.Name = "presetKey0";
            this.presetKey0.Size = new System.Drawing.Size(158, 42);
            this.presetKey0.TabIndex = 0;
            this.presetKey0.Text = "Exact";
            this.presetKey0.UseVisualStyleBackColor = false;
            // 
            // presetKey1
            // 
            this.presetKey1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.presetKey1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.presetKey1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.presetKey1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.presetKey1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.presetKey1.Location = new System.Drawing.Point(166, 0);
            this.presetKey1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.presetKey1.Name = "presetKey1";
            this.presetKey1.Size = new System.Drawing.Size(154, 42);
            this.presetKey1.TabIndex = 1;
            this.presetKey1.Text = "₱25.00";
            this.presetKey1.UseVisualStyleBackColor = false;
            // 
            // presetKey2
            // 
            this.presetKey2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.presetKey2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.presetKey2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.presetKey2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.presetKey2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.presetKey2.Location = new System.Drawing.Point(328, 0);
            this.presetKey2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.presetKey2.Name = "presetKey2";
            this.presetKey2.Size = new System.Drawing.Size(154, 42);
            this.presetKey2.TabIndex = 2;
            this.presetKey2.Text = "₱30.00";
            this.presetKey2.UseVisualStyleBackColor = false;
            // 
            // presetKey3
            // 
            this.presetKey3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.presetKey3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.presetKey3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.presetKey3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.presetKey3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.presetKey3.Location = new System.Drawing.Point(490, 0);
            this.presetKey3.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.presetKey3.Name = "presetKey3";
            this.presetKey3.Size = new System.Drawing.Size(161, 42);
            this.presetKey3.TabIndex = 3;
            this.presetKey3.Text = "₱50.00";
            this.presetKey3.UseVisualStyleBackColor = false;
            // 
            // first
            // 
            this.first.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.first.ColumnCount = 3;
            this.first.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.first.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.first.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.first.Controls.Add(this.firstKey0, 0, 0);
            this.first.Controls.Add(this.firstKey1, 1, 0);
            this.first.Controls.Add(this.firstKey2, 2, 0);
            this.first.Location = new System.Drawing.Point(25, 280);
            this.first.Margin = new System.Windows.Forms.Padding(0);
            this.first.Name = "first";
            this.first.RowCount = 1;
            this.first.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.first.Size = new System.Drawing.Size(651, 42);
            this.first.TabIndex = 5;
            // 
            // firstKey0
            // 
            this.firstKey0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.firstKey0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.firstKey0.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.firstKey0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.firstKey0.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.firstKey0.Location = new System.Drawing.Point(0, 0);
            this.firstKey0.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.firstKey0.Name = "firstKey0";
            this.firstKey0.Size = new System.Drawing.Size(213, 42);
            this.firstKey0.TabIndex = 0;
            this.firstKey0.Text = "1";
            this.firstKey0.UseVisualStyleBackColor = false;
            // 
            // firstKey1
            // 
            this.firstKey1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.firstKey1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.firstKey1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.firstKey1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.firstKey1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.firstKey1.Location = new System.Drawing.Point(221, 0);
            this.firstKey1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.firstKey1.Name = "firstKey1";
            this.firstKey1.Size = new System.Drawing.Size(209, 42);
            this.firstKey1.TabIndex = 1;
            this.firstKey1.Text = "2";
            this.firstKey1.UseVisualStyleBackColor = false;
            // 
            // firstKey2
            // 
            this.firstKey2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.firstKey2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.firstKey2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.firstKey2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.firstKey2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.firstKey2.Location = new System.Drawing.Point(438, 0);
            this.firstKey2.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.firstKey2.Name = "firstKey2";
            this.firstKey2.Size = new System.Drawing.Size(213, 42);
            this.firstKey2.TabIndex = 2;
            this.firstKey2.Text = "3";
            this.firstKey2.UseVisualStyleBackColor = false;
            // 
            // second
            // 
            this.second.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.second.ColumnCount = 3;
            this.second.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.second.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.second.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.second.Controls.Add(this.secondKey0, 0, 0);
            this.second.Controls.Add(this.secondKey1, 1, 0);
            this.second.Controls.Add(this.secondKey2, 2, 0);
            this.second.Location = new System.Drawing.Point(25, 328);
            this.second.Margin = new System.Windows.Forms.Padding(0);
            this.second.Name = "second";
            this.second.RowCount = 1;
            this.second.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.second.Size = new System.Drawing.Size(651, 42);
            this.second.TabIndex = 6;
            // 
            // secondKey0
            // 
            this.secondKey0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.secondKey0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.secondKey0.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.secondKey0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.secondKey0.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.secondKey0.Location = new System.Drawing.Point(0, 0);
            this.secondKey0.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.secondKey0.Name = "secondKey0";
            this.secondKey0.Size = new System.Drawing.Size(213, 42);
            this.secondKey0.TabIndex = 0;
            this.secondKey0.Text = "4";
            this.secondKey0.UseVisualStyleBackColor = false;
            // 
            // secondKey1
            // 
            this.secondKey1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.secondKey1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.secondKey1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.secondKey1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.secondKey1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.secondKey1.Location = new System.Drawing.Point(221, 0);
            this.secondKey1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.secondKey1.Name = "secondKey1";
            this.secondKey1.Size = new System.Drawing.Size(209, 42);
            this.secondKey1.TabIndex = 1;
            this.secondKey1.Text = "5";
            this.secondKey1.UseVisualStyleBackColor = false;
            // 
            // secondKey2
            // 
            this.secondKey2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.secondKey2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.secondKey2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.secondKey2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.secondKey2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.secondKey2.Location = new System.Drawing.Point(438, 0);
            this.secondKey2.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.secondKey2.Name = "secondKey2";
            this.secondKey2.Size = new System.Drawing.Size(213, 42);
            this.secondKey2.TabIndex = 2;
            this.secondKey2.Text = "6";
            this.secondKey2.UseVisualStyleBackColor = false;
            // 
            // third
            // 
            this.third.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.third.ColumnCount = 3;
            this.third.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.third.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.third.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.third.Controls.Add(this.thirdKey0, 0, 0);
            this.third.Controls.Add(this.thirdKey1, 1, 0);
            this.third.Controls.Add(this.thirdKey2, 2, 0);
            this.third.Location = new System.Drawing.Point(25, 376);
            this.third.Margin = new System.Windows.Forms.Padding(0);
            this.third.Name = "third";
            this.third.RowCount = 1;
            this.third.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.third.Size = new System.Drawing.Size(651, 42);
            this.third.TabIndex = 7;
            // 
            // thirdKey0
            // 
            this.thirdKey0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.thirdKey0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.thirdKey0.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.thirdKey0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.thirdKey0.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.thirdKey0.Location = new System.Drawing.Point(0, 0);
            this.thirdKey0.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.thirdKey0.Name = "thirdKey0";
            this.thirdKey0.Size = new System.Drawing.Size(213, 42);
            this.thirdKey0.TabIndex = 0;
            this.thirdKey0.Text = "7";
            this.thirdKey0.UseVisualStyleBackColor = false;
            // 
            // thirdKey1
            // 
            this.thirdKey1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.thirdKey1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.thirdKey1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.thirdKey1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.thirdKey1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.thirdKey1.Location = new System.Drawing.Point(221, 0);
            this.thirdKey1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.thirdKey1.Name = "thirdKey1";
            this.thirdKey1.Size = new System.Drawing.Size(209, 42);
            this.thirdKey1.TabIndex = 1;
            this.thirdKey1.Text = "8";
            this.thirdKey1.UseVisualStyleBackColor = false;
            // 
            // thirdKey2
            // 
            this.thirdKey2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.thirdKey2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.thirdKey2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.thirdKey2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.thirdKey2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.thirdKey2.Location = new System.Drawing.Point(438, 0);
            this.thirdKey2.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.thirdKey2.Name = "thirdKey2";
            this.thirdKey2.Size = new System.Drawing.Size(213, 42);
            this.thirdKey2.TabIndex = 2;
            this.thirdKey2.Text = "9";
            this.thirdKey2.UseVisualStyleBackColor = false;
            // 
            // fourth
            // 
            this.fourth.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.fourth.ColumnCount = 3;
            this.fourth.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.fourth.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.fourth.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.fourth.Controls.Add(this.fourthKey0, 0, 0);
            this.fourth.Controls.Add(this.fourthKey1, 1, 0);
            this.fourth.Controls.Add(this.fourthKey2, 2, 0);
            this.fourth.Location = new System.Drawing.Point(25, 424);
            this.fourth.Margin = new System.Windows.Forms.Padding(0);
            this.fourth.Name = "fourth";
            this.fourth.RowCount = 1;
            this.fourth.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fourth.Size = new System.Drawing.Size(651, 42);
            this.fourth.TabIndex = 8;
            // 
            // fourthKey0
            // 
            this.fourthKey0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.fourthKey0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fourthKey0.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.fourthKey0.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fourthKey0.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fourthKey0.Location = new System.Drawing.Point(0, 0);
            this.fourthKey0.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.fourthKey0.Name = "fourthKey0";
            this.fourthKey0.Size = new System.Drawing.Size(213, 42);
            this.fourthKey0.TabIndex = 0;
            this.fourthKey0.Text = ".";
            this.fourthKey0.UseVisualStyleBackColor = false;
            // 
            // fourthKey1
            // 
            this.fourthKey1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.fourthKey1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fourthKey1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.fourthKey1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fourthKey1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fourthKey1.Location = new System.Drawing.Point(221, 0);
            this.fourthKey1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.fourthKey1.Name = "fourthKey1";
            this.fourthKey1.Size = new System.Drawing.Size(209, 42);
            this.fourthKey1.TabIndex = 1;
            this.fourthKey1.Text = "0";
            this.fourthKey1.UseVisualStyleBackColor = false;
            // 
            // fourthKey2
            // 
            this.fourthKey2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.fourthKey2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fourthKey2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.fourthKey2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fourthKey2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fourthKey2.Location = new System.Drawing.Point(438, 0);
            this.fourthKey2.Margin = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.fourthKey2.Name = "fourthKey2";
            this.fourthKey2.Size = new System.Drawing.Size(213, 42);
            this.fourthKey2.TabIndex = 2;
            this.fourthKey2.Text = "⌫";
            this.fourthKey2.UseVisualStyleBackColor = false;
            // 
            // back
            // 
            this.back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.back.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.back.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.back.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.back.Location = new System.Drawing.Point(0, 598);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(132, 49);
            this.back.TabIndex = 3;
            this.back.Text = "←  Back to sale";
            this.back.UseVisualStyleBackColor = false;
            this.back.Click += new System.EventHandler(this.BackClick);
            // 
            // summary
            // 
            this.summary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.summary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.summary.Controls.Add(this.summaryTitle);
            this.summary.Controls.Add(this.summaryMeta);
            this.summary.Controls.Add(this.summaryRule);
            this.summary.Controls.Add(this.subtotal);
            this.summary.Controls.Add(this.subtotalValue);
            this.summary.Controls.Add(this.tax);
            this.summary.Controls.Add(this.taxValue);
            this.summary.Controls.Add(this.totalRule);
            this.summary.Controls.Add(this.due);
            this.summary.Controls.Add(this.dueValue);
            this.summary.Location = new System.Drawing.Point(0, 89);
            this.summary.Name = "summary";
            this.summary.Size = new System.Drawing.Size(433, 284);
            this.summary.TabIndex = 0;
            // 
            // summaryTitle
            // 
            this.summaryTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.summaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.summaryTitle.Location = new System.Drawing.Point(23, 24);
            this.summaryTitle.Name = "summaryTitle";
            this.summaryTitle.Size = new System.Drawing.Size(245, 38);
            this.summaryTitle.TabIndex = 0;
            this.summaryTitle.Text = "Sale summary";
            this.summaryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // summaryMeta
            // 
            this.summaryMeta.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.summaryMeta.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.summaryMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.summaryMeta.Location = new System.Drawing.Point(25, 66);
            this.summaryMeta.Name = "summaryMeta";
            this.summaryMeta.Size = new System.Drawing.Size(383, 28);
            this.summaryMeta.TabIndex = 1;
            this.summaryMeta.Text = "Sale #0148 · 4 items";
            this.summaryMeta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // summaryRule
            // 
            this.summaryRule.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.summaryRule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.summaryRule.Location = new System.Drawing.Point(25, 109);
            this.summaryRule.Name = "summaryRule";
            this.summaryRule.Size = new System.Drawing.Size(383, 1);
            this.summaryRule.TabIndex = 2;
            // 
            // subtotal
            // 
            this.subtotal.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.subtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.subtotal.Location = new System.Drawing.Point(25, 124);
            this.subtotal.Name = "subtotal";
            this.subtotal.Size = new System.Drawing.Size(195, 30);
            this.subtotal.TabIndex = 3;
            this.subtotal.Text = "Subtotal";
            this.subtotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // subtotalValue
            // 
            this.subtotalValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.subtotalValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.subtotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.subtotalValue.Location = new System.Drawing.Point(236, 124);
            this.subtotalValue.Name = "subtotalValue";
            this.subtotalValue.Size = new System.Drawing.Size(172, 30);
            this.subtotalValue.TabIndex = 4;
            this.subtotalValue.Text = "₱19.00";
            this.subtotalValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tax
            // 
            this.tax.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.tax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.tax.Location = new System.Drawing.Point(25, 161);
            this.tax.Name = "tax";
            this.tax.Size = new System.Drawing.Size(195, 30);
            this.tax.TabIndex = 5;
            this.tax.Text = "Sales tax (8%)";
            this.tax.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // taxValue
            // 
            this.taxValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.taxValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.taxValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.taxValue.Location = new System.Drawing.Point(236, 161);
            this.taxValue.Name = "taxValue";
            this.taxValue.Size = new System.Drawing.Size(172, 30);
            this.taxValue.TabIndex = 6;
            this.taxValue.Text = "₱1.52";
            this.taxValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // totalRule
            // 
            this.totalRule.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.totalRule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.totalRule.Location = new System.Drawing.Point(25, 201);
            this.totalRule.Name = "totalRule";
            this.totalRule.Size = new System.Drawing.Size(383, 1);
            this.totalRule.TabIndex = 7;
            // 
            // due
            // 
            this.due.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.due.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.due.Location = new System.Drawing.Point(25, 213);
            this.due.Name = "due";
            this.due.Size = new System.Drawing.Size(160, 47);
            this.due.TabIndex = 8;
            this.due.Text = "Total due";
            this.due.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dueValue
            // 
            this.dueValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dueValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.dueValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.dueValue.Location = new System.Drawing.Point(206, 213);
            this.dueValue.Name = "dueValue";
            this.dueValue.Size = new System.Drawing.Size(202, 47);
            this.dueValue.TabIndex = 9;
            this.dueValue.Text = "₱20.52";
            this.dueValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // change
            // 
            this.change.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.change.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(242)))), ((int)(((byte)(233)))));
            this.change.Controls.Add(this.received);
            this.change.Controls.Add(this.receivedValue);
            this.change.Controls.Add(this.owed);
            this.change.Controls.Add(this.owedValue);
            this.change.Controls.Add(this.changeRule);
            this.change.Controls.Add(this.changeDue);
            this.change.Controls.Add(this.changeValue);
            this.change.Location = new System.Drawing.Point(0, 391);
            this.change.Name = "change";
            this.change.Size = new System.Drawing.Size(433, 163);
            this.change.TabIndex = 1;
            // 
            // received
            // 
            this.received.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.received.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.received.Location = new System.Drawing.Point(22, 17);
            this.received.Name = "received";
            this.received.Size = new System.Drawing.Size(190, 30);
            this.received.TabIndex = 0;
            this.received.Text = "Cash received";
            this.received.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // receivedValue
            // 
            this.receivedValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.receivedValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.receivedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.receivedValue.Location = new System.Drawing.Point(223, 17);
            this.receivedValue.Name = "receivedValue";
            this.receivedValue.Size = new System.Drawing.Size(188, 30);
            this.receivedValue.TabIndex = 1;
            this.receivedValue.Text = "₱25.00";
            this.receivedValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // owed
            // 
            this.owed.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.owed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.owed.Location = new System.Drawing.Point(22, 48);
            this.owed.Name = "owed";
            this.owed.Size = new System.Drawing.Size(190, 30);
            this.owed.TabIndex = 2;
            this.owed.Text = "Total due";
            this.owed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // owedValue
            // 
            this.owedValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.owedValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.owedValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.owedValue.Location = new System.Drawing.Point(223, 48);
            this.owedValue.Name = "owedValue";
            this.owedValue.Size = new System.Drawing.Size(188, 30);
            this.owedValue.TabIndex = 3;
            this.owedValue.Text = "₱20.52";
            this.owedValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // changeRule
            // 
            this.changeRule.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.changeRule.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.changeRule.Location = new System.Drawing.Point(22, 85);
            this.changeRule.Name = "changeRule";
            this.changeRule.Size = new System.Drawing.Size(389, 1);
            this.changeRule.TabIndex = 4;
            // 
            // changeDue
            // 
            this.changeDue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.changeDue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(101)))), ((int)(((byte)(72)))));
            this.changeDue.Location = new System.Drawing.Point(22, 100);
            this.changeDue.Name = "changeDue";
            this.changeDue.Size = new System.Drawing.Size(150, 40);
            this.changeDue.TabIndex = 5;
            this.changeDue.Text = "Change due";
            this.changeDue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // changeValue
            // 
            this.changeValue.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.changeValue.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.changeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(101)))), ((int)(((byte)(72)))));
            this.changeValue.Location = new System.Drawing.Point(203, 96);
            this.changeValue.Name = "changeValue";
            this.changeValue.Size = new System.Drawing.Size(208, 48);
            this.changeValue.TabIndex = 6;
            this.changeValue.Text = "₱4.48";
            this.changeValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // complete
            // 
            this.complete.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.complete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.complete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(224)))), ((int)(((byte)(214)))));
            this.complete.FlatAppearance.BorderSize = 0;
            this.complete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.complete.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.complete.Location = new System.Drawing.Point(0, 572);
            this.complete.Name = "complete";
            this.complete.Size = new System.Drawing.Size(433, 51);
            this.complete.TabIndex = 2;
            this.complete.Text = "Complete sale";
            this.complete.UseVisualStyleBackColor = false;
            this.complete.Click += new System.EventHandler(this.CompleteClick);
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
            this.columns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61.658F));
            this.columns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.342F));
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
            this.primary.Controls.Add(this.subtitle);
            this.primary.Controls.Add(this.entry);
            this.primary.Controls.Add(this.back);
            this.primary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.primary.Location = new System.Drawing.Point(0, 0);
            this.primary.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.primary.Name = "primary";
            this.primary.Size = new System.Drawing.Size(701, 695);
            this.primary.TabIndex = 0;
            // 
            // title
            // 
            this.title.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.title.Location = new System.Drawing.Point(0, 0);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(400, 49);
            this.title.TabIndex = 0;
            this.title.Text = "Take payment";
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // subtitle
            // 
            this.subtitle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.subtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.subtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.subtitle.Location = new System.Drawing.Point(0, 48);
            this.subtitle.Name = "subtitle";
            this.subtitle.Size = new System.Drawing.Size(701, 36);
            this.subtitle.TabIndex = 1;
            this.subtitle.Text = "Choose a payment method and enter the amount received.";
            this.subtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // secondary
            // 
            this.secondary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.secondary.Controls.Add(this.summary);
            this.secondary.Controls.Add(this.change);
            this.secondary.Controls.Add(this.complete);
            this.secondary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.secondary.Location = new System.Drawing.Point(725, 0);
            this.secondary.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.secondary.Name = "secondary";
            this.secondary.Size = new System.Drawing.Size(433, 695);
            this.secondary.TabIndex = 1;
            // 
            // PosPaymentPanel
            // 
            this.card = new System.Windows.Forms.Button();
            this.card.Name = "card";
            this.card.Text = "Card";
            this.card.Location = new System.Drawing.Point(143, 63);
            this.card.Size = new System.Drawing.Size(110, 42);
            this.card.Font = new System.Drawing.Font("Poppins", 10F, System.Drawing.FontStyle.Bold);
            this.card.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.card.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.card.BackColor = System.Drawing.Color.White;
            this.card.UseVisualStyleBackColor = false;
            this.card.Visible = false;
            this.card.Click += new System.EventHandler(this.SelectCard);
            this.entry.Controls.Add(this.card);
            this.closePayment = new System.Windows.Forms.Button();
            this.closePayment.Name = "closePayment";
            this.closePayment.AccessibleName = "Close payment";
            this.closePayment.Text = "×";
            this.closePayment.Location = new System.Drawing.Point(1142, 24);
            this.closePayment.Size = new System.Drawing.Size(44, 44);
            this.closePayment.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.closePayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closePayment.FlatAppearance.BorderSize = 0;
            this.closePayment.Font = new System.Drawing.Font("Poppins", 16F);
            this.closePayment.Visible = false;
            this.closePayment.Click += new System.EventHandler(this.BackClick);
            this.header.Controls.Add(this.closePayment);
            this.paymentHeaderRule = new System.Windows.Forms.Panel();
            this.paymentHeaderRule.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.paymentHeaderRule.Height = 1;
            this.paymentHeaderRule.BackColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.paymentHeaderRule.Visible = false;
            this.header.Controls.Add(this.paymentHeaderRule);
            this.paymentFooter = new System.Windows.Forms.Panel();
            this.paymentFooter.Name = "paymentFooter";
            this.paymentFooter.Location = new System.Drawing.Point(0, 636);
            this.paymentFooter.Size = new System.Drawing.Size(1214, 80);
            this.paymentFooter.BackColor = System.Drawing.Color.White;
            this.paymentFooter.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.paymentFooter.Visible = false;
            this.paymentFooterRule = new System.Windows.Forms.Panel();
            this.paymentFooterRule.Dock = System.Windows.Forms.DockStyle.Top;
            this.paymentFooterRule.Height = 1;
            this.paymentFooterRule.BackColor = System.Drawing.Color.FromArgb(230, 224, 214);
            this.paymentFooter.Controls.Add(this.paymentFooterRule);
            this.Controls.Add(this.paymentFooter);
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(790, 812);
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.header);
            this.Controls.Add(this.columns);
            this.Name = "PosPaymentPanel";
            this.Size = new System.Drawing.Size(1214, 960);
            this.entry.ResumeLayout(false);
            this.amount.ResumeLayout(false);
            this.amount.PerformLayout();
            this.preset.ResumeLayout(false);
            this.first.ResumeLayout(false);
            this.second.ResumeLayout(false);
            this.third.ResumeLayout(false);
            this.fourth.ResumeLayout(false);
            this.summary.ResumeLayout(false);
            this.change.ResumeLayout(false);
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
        private System.Windows.Forms.Label subtitle;
        private System.Windows.Forms.Panel entry;
        private System.Windows.Forms.Label methodLabel;
        private System.Windows.Forms.Button cash;
        private System.Windows.Forms.Panel amount;
        private System.Windows.Forms.Label amountLabel;
        private System.Windows.Forms.TextBox amountInput;
        private System.Windows.Forms.TableLayoutPanel preset;
        private System.Windows.Forms.Button presetKey0;
        private System.Windows.Forms.Button presetKey1;
        private System.Windows.Forms.Button presetKey2;
        private System.Windows.Forms.Button presetKey3;
        private System.Windows.Forms.TableLayoutPanel first;
        private System.Windows.Forms.Button firstKey0;
        private System.Windows.Forms.Button firstKey1;
        private System.Windows.Forms.Button firstKey2;
        private System.Windows.Forms.TableLayoutPanel second;
        private System.Windows.Forms.Button secondKey0;
        private System.Windows.Forms.Button secondKey1;
        private System.Windows.Forms.Button secondKey2;
        private System.Windows.Forms.TableLayoutPanel third;
        private System.Windows.Forms.Button thirdKey0;
        private System.Windows.Forms.Button thirdKey1;
        private System.Windows.Forms.Button thirdKey2;
        private System.Windows.Forms.TableLayoutPanel fourth;
        private System.Windows.Forms.Button fourthKey0;
        private System.Windows.Forms.Button fourthKey1;
        private System.Windows.Forms.Button fourthKey2;
        private System.Windows.Forms.Button back;
        private System.Windows.Forms.Panel summary;
        private System.Windows.Forms.Label summaryTitle;
        private System.Windows.Forms.Label summaryMeta;
        private System.Windows.Forms.Panel summaryRule;
        private System.Windows.Forms.Label subtotal;
        private System.Windows.Forms.Label subtotalValue;
        private System.Windows.Forms.Label tax;
        private System.Windows.Forms.Label taxValue;
        private System.Windows.Forms.Panel totalRule;
        private System.Windows.Forms.Label due;
        private System.Windows.Forms.Label dueValue;
        private System.Windows.Forms.Panel change;
        private System.Windows.Forms.Label received;
        private System.Windows.Forms.Label receivedValue;
        private System.Windows.Forms.Label owed;
        private System.Windows.Forms.Label owedValue;
        private System.Windows.Forms.Panel changeRule;
        private System.Windows.Forms.Label changeDue;
        private System.Windows.Forms.Label changeValue;
        private System.Windows.Forms.Button complete;
    }

}
