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
        private System.Windows.Forms.CheckBox chkKeepSignedIn;
        private System.Windows.Forms.LinkLabel lnkForgotPassword;
        private System.Windows.Forms.Button btnSignIn;
        private System.Windows.Forms.Panel pnlDivider;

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
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.pnlLoginForm = new System.Windows.Forms.Panel();
            this.lblSignInTitle = new System.Windows.Forms.Label();
            this.lblSignInDescription = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.pnlEmailInput = new System.Windows.Forms.Panel();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.pnlPasswordInput = new System.Windows.Forms.Panel();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnTogglePassword = new System.Windows.Forms.Button();
            this.chkKeepSignedIn = new System.Windows.Forms.CheckBox();
            this.lnkForgotPassword = new System.Windows.Forms.LinkLabel();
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
            this.tlpMain.Size = new System.Drawing.Size(1800, 1055);
            this.tlpMain.TabIndex = 0;
            // 
            // pnlBranding
            // 
            this.pnlBranding.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.pnlBranding.Controls.Add(this.picLogo);
            this.pnlBranding.Controls.Add(this.lblBrandName);
            this.pnlBranding.Controls.Add(this.lblUniversityName);
            this.pnlBranding.Controls.Add(this.pnlBrandMessage);
            this.pnlBranding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBranding.Location = new System.Drawing.Point(0, 0);
            this.pnlBranding.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBranding.Name = "pnlBranding";
            this.pnlBranding.Size = new System.Drawing.Size(702, 1055);
            this.pnlBranding.TabIndex = 0;
            // 
            // picLogo
            // 
            this.picLogo.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.UMV_CanteenLogo;
            this.picLogo.Location = new System.Drawing.Point(80, 80);
            this.picLogo.Margin = new System.Windows.Forms.Padding(4);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(125, 125);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBrandName.ForeColor = System.Drawing.Color.White;
            this.lblBrandName.Location = new System.Drawing.Point(212, 102);
            this.lblBrandName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(107, 41);
            this.lblBrandName.TabIndex = 1;
            this.lblBrandName.Text = "UMVC";
            // 
            // lblUniversityName
            // 
            this.lblUniversityName.AutoSize = true;
            this.lblUniversityName.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblUniversityName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(205)))), ((int)(((byte)(198)))));
            this.lblUniversityName.Location = new System.Drawing.Point(214, 142);
            this.lblUniversityName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUniversityName.Name = "lblUniversityName";
            this.lblUniversityName.Size = new System.Drawing.Size(429, 32);
            this.lblUniversityName.TabIndex = 2;
            this.lblUniversityName.Text = "University of Mindanao Tagum College";
            // 
            // pnlBrandMessage
            // 
            this.pnlBrandMessage.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.pnlBrandMessage.Controls.Add(this.pnlAccentLine);
            this.pnlBrandMessage.Controls.Add(this.lblSystemName);
            this.pnlBrandMessage.Controls.Add(this.lblBrandHeadline);
            this.pnlBrandMessage.Controls.Add(this.lblBrandDescription);
            this.pnlBrandMessage.Location = new System.Drawing.Point(80, 343);
            this.pnlBrandMessage.Margin = new System.Windows.Forms.Padding(4);
            this.pnlBrandMessage.Name = "pnlBrandMessage";
            this.pnlBrandMessage.Size = new System.Drawing.Size(538, 375);
            this.pnlBrandMessage.TabIndex = 3;
            // 
            // pnlAccentLine
            // 
            this.pnlAccentLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.pnlAccentLine.Location = new System.Drawing.Point(0, 0);
            this.pnlAccentLine.Margin = new System.Windows.Forms.Padding(4);
            this.pnlAccentLine.Name = "pnlAccentLine";
            this.pnlAccentLine.Size = new System.Drawing.Size(65, 5);
            this.pnlAccentLine.TabIndex = 0;
            // 
            // lblSystemName
            // 
            this.lblSystemName.AutoSize = true;
            this.lblSystemName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSystemName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.lblSystemName.Location = new System.Drawing.Point(14, 44);
            this.lblSystemName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.Size = new System.Drawing.Size(382, 28);
            this.lblSystemName.TabIndex = 1;
            this.lblSystemName.Text = "UMVC Canteen Inventory Management";
            // 
            // lblBrandHeadline
            // 
            this.lblBrandHeadline.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblBrandHeadline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.lblBrandHeadline.Location = new System.Drawing.Point(5, 68);
            this.lblBrandHeadline.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrandHeadline.Name = "lblBrandHeadline";
            this.lblBrandHeadline.Size = new System.Drawing.Size(504, 164);
            this.lblBrandHeadline.TabIndex = 2;
            this.lblBrandHeadline.Text = "Run the store\r\nfrom one place.";
            // 
            // lblBrandDescription
            // 
            this.lblBrandDescription.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblBrandDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(205)))), ((int)(((byte)(198)))));
            this.lblBrandDescription.Location = new System.Drawing.Point(4, 255);
            this.lblBrandDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBrandDescription.Name = "lblBrandDescription";
            this.lblBrandDescription.Size = new System.Drawing.Size(494, 69);
            this.lblBrandDescription.TabIndex = 3;
            this.lblBrandDescription.Text = "Ring up sales, track inventory, and manage your team in one workspace.";
            // 
            // pnlLogin
            // 
            this.pnlLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.pnlLogin.Controls.Add(this.pnlLoginForm);
            this.pnlLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogin.Location = new System.Drawing.Point(702, 0);
            this.pnlLogin.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(1098, 1055);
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
            this.pnlLoginForm.Controls.Add(this.chkKeepSignedIn);
            this.pnlLoginForm.Controls.Add(this.lnkForgotPassword);
            this.pnlLoginForm.Controls.Add(this.btnSignIn);
            this.pnlLoginForm.Controls.Add(this.pnlDivider);
            this.pnlLoginForm.Location = new System.Drawing.Point(195, 370);
            this.pnlLoginForm.Margin = new System.Windows.Forms.Padding(4);
            this.pnlLoginForm.Name = "pnlLoginForm";
            this.pnlLoginForm.Padding = new System.Windows.Forms.Padding(6);
            this.pnlLoginForm.Size = new System.Drawing.Size(658, 474);
            this.pnlLoginForm.TabIndex = 0;
            // 
            // lblSignInTitle
            // 
            this.lblSignInTitle.AutoSize = true;
            this.lblSignInTitle.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblSignInTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblSignInTitle.Location = new System.Drawing.Point(38, 8);
            this.lblSignInTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSignInTitle.Name = "lblSignInTitle";
            this.lblSignInTitle.Size = new System.Drawing.Size(204, 72);
            this.lblSignInTitle.TabIndex = 0;
            this.lblSignInTitle.Text = "Sign in";
            // 
            // lblSignInDescription
            // 
            this.lblSignInDescription.AutoSize = true;
            this.lblSignInDescription.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSignInDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblSignInDescription.Location = new System.Drawing.Point(41, 86);
            this.lblSignInDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSignInDescription.Name = "lblSignInDescription";
            this.lblSignInDescription.Size = new System.Drawing.Size(489, 25);
            this.lblSignInDescription.TabIndex = 1;
            this.lblSignInDescription.Text = "Use your assigned staff account to open your workspace.";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblEmail.Location = new System.Drawing.Point(38, 138);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(103, 23);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Work email";
            // 
            // pnlEmailInput
            // 
            this.pnlEmailInput.BackColor = System.Drawing.Color.White;
            this.pnlEmailInput.Controls.Add(this.txtEmail);
            this.pnlEmailInput.Location = new System.Drawing.Point(31, 165);
            this.pnlEmailInput.Margin = new System.Windows.Forms.Padding(4);
            this.pnlEmailInput.Name = "pnlEmailInput";
            this.pnlEmailInput.Size = new System.Drawing.Size(575, 51);
            this.pnlEmailInput.TabIndex = 1;
            this.pnlEmailInput.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedInput_Paint);
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.txtEmail.Location = new System.Drawing.Point(18, 16);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(538, 23);
            this.txtEmail.TabIndex = 0;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            this.txtEmail.Enter += new System.EventHandler(this.TextBox_Enter);
            this.txtEmail.Leave += new System.EventHandler(this.TextBox_Leave);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblPassword.Location = new System.Drawing.Point(38, 238);
            this.lblPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(85, 23);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Password";
            // 
            // pnlPasswordInput
            // 
            this.pnlPasswordInput.BackColor = System.Drawing.Color.White;
            this.pnlPasswordInput.Controls.Add(this.txtPassword);
            this.pnlPasswordInput.Controls.Add(this.btnTogglePassword);
            this.pnlPasswordInput.Location = new System.Drawing.Point(31, 265);
            this.pnlPasswordInput.Margin = new System.Windows.Forms.Padding(4);
            this.pnlPasswordInput.Name = "pnlPasswordInput";
            this.pnlPasswordInput.Size = new System.Drawing.Size(575, 51);
            this.pnlPasswordInput.TabIndex = 5;
            this.pnlPasswordInput.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedInput_Paint);
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.txtPassword.Location = new System.Drawing.Point(18, 16);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(442, 23);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Enter += new System.EventHandler(this.TextBox_Enter);
            this.txtPassword.Leave += new System.EventHandler(this.TextBox_Leave);
            // 
            // btnTogglePassword
            // 
            this.btnTogglePassword.BackColor = System.Drawing.Color.White;
            this.btnTogglePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTogglePassword.FlatAppearance.BorderSize = 0;
            this.btnTogglePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTogglePassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTogglePassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(69)))), ((int)(((byte)(28)))));
            this.btnTogglePassword.Location = new System.Drawing.Point(480, 4);
            this.btnTogglePassword.Margin = new System.Windows.Forms.Padding(4);
            this.btnTogglePassword.Name = "btnTogglePassword";
            this.btnTogglePassword.Size = new System.Drawing.Size(91, 50);
            this.btnTogglePassword.TabIndex = 3;
            this.btnTogglePassword.Text = "Show";
            this.btnTogglePassword.UseVisualStyleBackColor = false;
            this.btnTogglePassword.Click += new System.EventHandler(this.btnTogglePassword_Click);
            // 
            // chkKeepSignedIn
            // 
            this.chkKeepSignedIn.AutoSize = true;
            this.chkKeepSignedIn.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkKeepSignedIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.chkKeepSignedIn.Location = new System.Drawing.Point(38, 342);
            this.chkKeepSignedIn.Margin = new System.Windows.Forms.Padding(4);
            this.chkKeepSignedIn.Name = "chkKeepSignedIn";
            this.chkKeepSignedIn.Size = new System.Drawing.Size(173, 27);
            this.chkKeepSignedIn.TabIndex = 3;
            this.chkKeepSignedIn.Text = "Keep me signed in";
            this.chkKeepSignedIn.UseVisualStyleBackColor = true;
            // 
            // lnkForgotPassword
            // 
            this.lnkForgotPassword.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(69)))), ((int)(((byte)(28)))));
            this.lnkForgotPassword.AutoSize = true;
            this.lnkForgotPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lnkForgotPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lnkForgotPassword.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.lnkForgotPassword.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(69)))), ((int)(((byte)(28)))));
            this.lnkForgotPassword.Location = new System.Drawing.Point(446, 342);
            this.lnkForgotPassword.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lnkForgotPassword.Name = "lnkForgotPassword";
            this.lnkForgotPassword.Size = new System.Drawing.Size(152, 23);
            this.lnkForgotPassword.TabIndex = 4;
            this.lnkForgotPassword.TabStop = true;
            this.lnkForgotPassword.Text = "Forgot password?";
            this.lnkForgotPassword.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkForgotPassword_LinkClicked);
            // 
            // btnSignIn
            // 
            this.btnSignIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.btnSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSignIn.FlatAppearance.BorderSize = 0;
            this.btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSignIn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSignIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.btnSignIn.Location = new System.Drawing.Point(31, 386);
            this.btnSignIn.Margin = new System.Windows.Forms.Padding(4);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(575, 60);
            this.btnSignIn.TabIndex = 4;
            this.btnSignIn.Text = "Sign in  →";
            this.btnSignIn.UseVisualStyleBackColor = false;
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);
            this.btnSignIn.MouseEnter += new System.EventHandler(this.btnSignIn_MouseEnter);
            this.btnSignIn.MouseLeave += new System.EventHandler(this.btnSignIn_MouseLeave);
            this.btnSignIn.Resize += new System.EventHandler(this.btnSignIn_Resize);
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(218)))), ((int)(((byte)(212)))));
            this.pnlDivider.Location = new System.Drawing.Point(0, 468);
            this.pnlDivider.Margin = new System.Windows.Forms.Padding(4);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(575, 1);
            this.pnlDivider.TabIndex = 6;
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnSignIn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(1800, 1055);
            this.Controls.Add(this.tlpMain);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1370, 938);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UMVC Canteen Inventory System";
            this.tlpMain.ResumeLayout(false);
            this.pnlBranding.ResumeLayout(false);
            this.pnlBranding.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlBrandMessage.ResumeLayout(false);
            this.pnlBrandMessage.PerformLayout();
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
