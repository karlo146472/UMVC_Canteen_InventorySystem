namespace UMVC_Canteen_InventorySystem.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel pnlBranding;
        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBrandName;
        private System.Windows.Forms.Label lblUniversityName;
        private System.Windows.Forms.Panel pnlBrandMessage;
        private System.Windows.Forms.Panel pnlAccentLine;
        private System.Windows.Forms.Label lblSystemName;
        private System.Windows.Forms.Label lblBrandHeadline;
        private System.Windows.Forms.Label lblBrandDescription;
        private System.Windows.Forms.Panel pnlLoginForm;
        private System.Windows.Forms.Label lblSignInTitle;
        private System.Windows.Forms.Label lblSignInDescription;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Panel pnlEmailInput;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Panel pnlPasswordInput;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnTogglePassword;
        private System.Windows.Forms.Button btnSignIn;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblPasswordPlaceholder;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBranding = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.lblUniversityName = new System.Windows.Forms.Label();
            this.pnlBrandMessage = new System.Windows.Forms.Panel();
            this.pnlAccentLine = new System.Windows.Forms.Panel();
            this.lblSystemName = new System.Windows.Forms.Label();
            this.lblBrandHeadline = new System.Windows.Forms.Label();
            this.lblBrandDescription = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.pnlLoginForm = new System.Windows.Forms.Panel();
            this.lblSignInTitle = new System.Windows.Forms.Label();
            this.lblSignInDescription = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.pnlEmailInput = new System.Windows.Forms.Panel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.pnlPasswordInput = new System.Windows.Forms.Panel();
            this.lblPasswordPlaceholder = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnTogglePassword = new System.Windows.Forms.Button();
            this.btnSignIn = new System.Windows.Forms.Button();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.tlpMain.SuspendLayout();
            this.pnlBranding.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlBrandMessage.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.pnlLoginForm.SuspendLayout();
            this.pnlEmailInput.SuspendLayout();
            this.pnlPasswordInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 2;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 39F));
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61F));
            this.tlpMain.Controls.Add(this.pnlBranding, 0, 0);
            this.tlpMain.Controls.Add(this.pnlLogin, 1, 0);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 0);
            this.tlpMain.Margin = new System.Windows.Forms.Padding(0);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 1;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(1280, 850);
            this.tlpMain.TabIndex = 0;
            // 
            // pnlBranding
            // 
            this.pnlBranding.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.pnlBranding.Controls.Add(this.picLogo);
            this.pnlBranding.Controls.Add(this.lblBrandName);
            this.pnlBranding.Controls.Add(this.lblUniversityName);
            this.pnlBranding.Controls.Add(this.pnlBrandMessage);
            this.pnlBranding.Controls.Add(this.lblVersion);
            this.pnlBranding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBranding.Location = new System.Drawing.Point(0, 0);
            this.pnlBranding.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBranding.Name = "pnlBranding";
            this.pnlBranding.Size = new System.Drawing.Size(499, 850);
            this.pnlBranding.TabIndex = 0;
            // 
            // picLogo
            // 
            this.picLogo.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.UMV_CanteenLogo;
            this.picLogo.Location = new System.Drawing.Point(54, 54);
            this.picLogo.Margin = new System.Windows.Forms.Padding(4);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(46, 46);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBrandName.ForeColor = System.Drawing.Color.White;
            this.lblBrandName.Location = new System.Drawing.Point(105, 55);
            this.lblBrandName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(58, 21);
            this.lblBrandName.TabIndex = 1;
            this.lblBrandName.Text = "UMVC";
            // 
            // lblUniversityName
            // 
            this.lblUniversityName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUniversityName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUniversityName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(205)))), ((int)(((byte)(198)))));
            this.lblUniversityName.Location = new System.Drawing.Point(106, 80);
            this.lblUniversityName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUniversityName.Name = "lblUniversityName";
            this.lblUniversityName.Size = new System.Drawing.Size(354, 31);
            this.lblUniversityName.TabIndex = 2;
            this.lblUniversityName.Text = "University of Mindanao Tagum College";
            // 
            // pnlBrandMessage
            // 
            this.pnlBrandMessage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBrandMessage.Controls.Add(this.pnlAccentLine);
            this.pnlBrandMessage.Controls.Add(this.lblSystemName);
            this.pnlBrandMessage.Controls.Add(this.lblBrandHeadline);
            this.pnlBrandMessage.Controls.Add(this.lblBrandDescription);
            this.pnlBrandMessage.Location = new System.Drawing.Point(54, 326);
            this.pnlBrandMessage.Margin = new System.Windows.Forms.Padding(4);
            this.pnlBrandMessage.Name = "pnlBrandMessage";
            this.pnlBrandMessage.Size = new System.Drawing.Size(415, 235);
            this.pnlBrandMessage.TabIndex = 3;
            // 
            // pnlAccentLine
            // 
            this.pnlAccentLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.pnlAccentLine.Location = new System.Drawing.Point(0, 0);
            this.pnlAccentLine.Margin = new System.Windows.Forms.Padding(4);
            this.pnlAccentLine.Name = "pnlAccentLine";
            this.pnlAccentLine.Size = new System.Drawing.Size(46, 4);
            this.pnlAccentLine.TabIndex = 0;
            // 
            // lblSystemName
            // 
            this.lblSystemName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSystemName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSystemName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.lblSystemName.Location = new System.Drawing.Point(0, 20);
            this.lblSystemName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.Size = new System.Drawing.Size(415, 24);
            this.lblSystemName.TabIndex = 1;
            this.lblSystemName.Text = "UMVC Canteen Inventory Management";
            // 
            // lblBrandHeadline
            // 
            this.lblBrandHeadline.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBrandHeadline.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblBrandHeadline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.lblBrandHeadline.Location = new System.Drawing.Point(0, 58);
            this.lblBrandHeadline.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrandHeadline.Name = "lblBrandHeadline";
            this.lblBrandHeadline.Size = new System.Drawing.Size(415, 124);
            this.lblBrandHeadline.TabIndex = 2;
            this.lblBrandHeadline.Text = "Run the store\r\nfrom one place.";
            // 
            // lblBrandDescription
            // 
            this.lblBrandDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBrandDescription.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblBrandDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(205)))), ((int)(((byte)(198)))));
            this.lblBrandDescription.Location = new System.Drawing.Point(0, 188);
            this.lblBrandDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrandDescription.Name = "lblBrandDescription";
            this.lblBrandDescription.Size = new System.Drawing.Size(415, 47);
            this.lblBrandDescription.TabIndex = 3;
            this.lblBrandDescription.Text = "Ring up sales, track inventory, and manage your team in one workspace.";
            // 
            // lblVersion
            // 
            this.lblVersion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(205)))), ((int)(((byte)(198)))));
            this.lblVersion.Location = new System.Drawing.Point(54, 782);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(260, 24);
            this.lblVersion.TabIndex = 4;
            this.lblVersion.Text = "UMVC Version";
            // 
            // pnlLogin
            // 
            this.pnlLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.pnlLogin.Controls.Add(this.pnlLoginForm);
            this.pnlLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogin.Location = new System.Drawing.Point(499, 0);
            this.pnlLogin.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(781, 850);
            this.pnlLogin.TabIndex = 1;
            this.pnlLogin.Resize += new System.EventHandler(this.pnlLogin_Resize);
            // 
            // pnlLoginForm
            // 
            this.pnlLoginForm.Controls.Add(this.lblSignInTitle);
            this.pnlLoginForm.Controls.Add(this.lblSignInDescription);
            this.pnlLoginForm.Controls.Add(this.lblEmail);
            this.pnlLoginForm.Controls.Add(this.pnlEmailInput);
            this.pnlLoginForm.Controls.Add(this.lblPassword);
            this.pnlLoginForm.Controls.Add(this.pnlPasswordInput);
            this.pnlLoginForm.Controls.Add(this.btnSignIn);
            this.pnlLoginForm.Controls.Add(this.pnlDivider);
            this.pnlLoginForm.Location = new System.Drawing.Point(185, 266);
            this.pnlLoginForm.Margin = new System.Windows.Forms.Padding(4);
            this.pnlLoginForm.Name = "pnlLoginForm";
            this.pnlLoginForm.Size = new System.Drawing.Size(410, 376);
            this.pnlLoginForm.TabIndex = 0;
            this.pnlLoginForm.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLoginForm_Paint);
            // 
            // lblSignInTitle
            // 
            this.lblSignInTitle.AutoSize = true;
            this.lblSignInTitle.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblSignInTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblSignInTitle.Location = new System.Drawing.Point(0, 0);
            this.lblSignInTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSignInTitle.Name = "lblSignInTitle";
            this.lblSignInTitle.Size = new System.Drawing.Size(151, 54);
            this.lblSignInTitle.TabIndex = 0;
            this.lblSignInTitle.Text = "Sign in";
            // 
            // lblSignInDescription
            // 
            this.lblSignInDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSignInDescription.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSignInDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblSignInDescription.Location = new System.Drawing.Point(0, 61);
            this.lblSignInDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSignInDescription.Name = "lblSignInDescription";
            this.lblSignInDescription.Size = new System.Drawing.Size(410, 43);
            this.lblSignInDescription.TabIndex = 1;
            this.lblSignInDescription.Text = "Use your assigned staff account to open your workspace.";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblEmail.Location = new System.Drawing.Point(0, 100);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(87, 19);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Work email *";
            // 
            // pnlEmailInput
            // 
            this.pnlEmailInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlEmailInput.BackColor = System.Drawing.Color.White;
            this.pnlEmailInput.Controls.Add(this.txtEmail);
            this.pnlEmailInput.Location = new System.Drawing.Point(0, 125);
            this.pnlEmailInput.Margin = new System.Windows.Forms.Padding(4);
            this.pnlEmailInput.Name = "pnlEmailInput";
            this.pnlEmailInput.Size = new System.Drawing.Size(410, 44);
            this.pnlEmailInput.TabIndex = 1;
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.txtEmail.Location = new System.Drawing.Point(12, 11);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(386, 18);
            this.txtEmail.TabIndex = 0;
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblPassword.Location = new System.Drawing.Point(0, 188);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(73, 19);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Password *";
            // 
            // pnlPasswordInput
            // 
            this.pnlPasswordInput.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPasswordInput.BackColor = System.Drawing.Color.White;
            this.pnlPasswordInput.Controls.Add(this.lblPasswordPlaceholder);
            this.pnlPasswordInput.Controls.Add(this.txtPassword);
            this.pnlPasswordInput.Controls.Add(this.btnTogglePassword);
            this.pnlPasswordInput.Location = new System.Drawing.Point(0, 213);
            this.pnlPasswordInput.Margin = new System.Windows.Forms.Padding(4);
            this.pnlPasswordInput.Name = "pnlPasswordInput";
            this.pnlPasswordInput.Size = new System.Drawing.Size(410, 44);
            this.pnlPasswordInput.TabIndex = 2;
            // 
            // lblPasswordPlaceholder
            // 
            this.lblPasswordPlaceholder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPasswordPlaceholder.BackColor = System.Drawing.Color.White;
            this.lblPasswordPlaceholder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPasswordPlaceholder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblPasswordPlaceholder.Location = new System.Drawing.Point(12, 10);
            this.lblPasswordPlaceholder.Name = "lblPasswordPlaceholder";
            this.lblPasswordPlaceholder.Size = new System.Drawing.Size(318, 24);
            this.lblPasswordPlaceholder.TabIndex = 2;
            this.lblPasswordPlaceholder.Text = "Enter your password";
            this.lblPasswordPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPasswordPlaceholder.UseCompatibleTextRendering = true;
            this.lblPasswordPlaceholder.Click += new System.EventHandler(this.lblPasswordPlaceholder_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.txtPassword.Location = new System.Drawing.Point(12, 11);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(318, 18);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.TextChanged += new System.EventHandler(this.UpdatePasswordHint);
            // 
            // btnTogglePassword
            // 
            this.btnTogglePassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTogglePassword.BackColor = System.Drawing.Color.White;
            this.btnTogglePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTogglePassword.FlatAppearance.BorderSize = 0;
            this.btnTogglePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTogglePassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTogglePassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(69)))), ((int)(((byte)(28)))));
            this.btnTogglePassword.Location = new System.Drawing.Point(338, 3);
            this.btnTogglePassword.Margin = new System.Windows.Forms.Padding(4);
            this.btnTogglePassword.Name = "btnTogglePassword";
            this.btnTogglePassword.Size = new System.Drawing.Size(67, 38);
            this.btnTogglePassword.TabIndex = 3;
            this.btnTogglePassword.Text = "Show";
            this.btnTogglePassword.UseVisualStyleBackColor = false;
            this.btnTogglePassword.Click += new System.EventHandler(this.btnTogglePassword_Click);
            // 
            // btnSignIn
            // 
            this.btnSignIn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.btnSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignIn.FlatAppearance.BorderSize = 0;
            this.btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSignIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.btnSignIn.Location = new System.Drawing.Point(0, 274);
            this.btnSignIn.Margin = new System.Windows.Forms.Padding(4);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(410, 45);
            this.btnSignIn.TabIndex = 4;
            this.btnSignIn.Text = "Sign in  →";
            this.btnSignIn.UseVisualStyleBackColor = false;
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);
            this.btnSignIn.MouseEnter += new System.EventHandler(this.btnSignIn_MouseEnter);
            this.btnSignIn.MouseLeave += new System.EventHandler(this.btnSignIn_MouseLeave);
            // 
            // pnlDivider
            // 
            this.pnlDivider.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(218)))), ((int)(((byte)(212)))));
            this.pnlDivider.Location = new System.Drawing.Point(0, 337);
            this.pnlDivider.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(410, 1);
            this.pnlDivider.TabIndex = 6;
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnSignIn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1280, 850);
            this.Controls.Add(this.tlpMain);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1080, 600);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UMVC Canteen Inventory System";
            this.tlpMain.ResumeLayout(false);
            this.pnlBranding.ResumeLayout(false);
            this.pnlBranding.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlBrandMessage.ResumeLayout(false);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLoginForm.ResumeLayout(false);
            this.pnlLoginForm.PerformLayout();
            this.pnlEmailInput.ResumeLayout(false);
            this.pnlEmailInput.PerformLayout();
            this.pnlPasswordInput.ResumeLayout(false);
            this.pnlPasswordInput.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
