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
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.tlpMain.SuspendLayout();
            this.pnlBranding.SuspendLayout();
            this.pnlBrandMessage.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.pnlLoginForm.SuspendLayout();
            this.pnlEmailInput.SuspendLayout();
            this.pnlPasswordInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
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
            this.tlpMain.Size = new System.Drawing.Size(1440, 960);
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
            this.pnlBranding.Size = new System.Drawing.Size(561, 960);
            this.pnlBranding.TabIndex = 0;
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBrandName.ForeColor = System.Drawing.Color.White;
            this.lblBrandName.Location = new System.Drawing.Point(170, 82);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(85, 32);
            this.lblBrandName.TabIndex = 1;
            this.lblBrandName.Text = "UMVC";
            // 
            // lblUniversityName
            // 
            this.lblUniversityName.AutoSize = true;
            this.lblUniversityName.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblUniversityName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(205)))), ((int)(((byte)(198)))));
            this.lblUniversityName.Location = new System.Drawing.Point(171, 114);
            this.lblUniversityName.Name = "lblUniversityName";
            this.lblUniversityName.Size = new System.Drawing.Size(338, 25);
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
            this.pnlBrandMessage.Location = new System.Drawing.Point(64, 333);
            this.pnlBrandMessage.Name = "pnlBrandMessage";
            this.pnlBrandMessage.Size = new System.Drawing.Size(430, 300);
            this.pnlBrandMessage.TabIndex = 3;
            // 
            // pnlAccentLine
            // 
            this.pnlAccentLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.pnlAccentLine.Location = new System.Drawing.Point(0, 0);
            this.pnlAccentLine.Name = "pnlAccentLine";
            this.pnlAccentLine.Size = new System.Drawing.Size(52, 4);
            this.pnlAccentLine.TabIndex = 0;
            // 
            // lblSystemName
            // 
            this.lblSystemName.AutoSize = true;
            this.lblSystemName.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSystemName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(216)))), ((int)(((byte)(95)))));
            this.lblSystemName.Location = new System.Drawing.Point(11, 35);
            this.lblSystemName.Name = "lblSystemName";
            this.lblSystemName.Size = new System.Drawing.Size(310, 21);
            this.lblSystemName.TabIndex = 1;
            this.lblSystemName.Text = "UMVC Canteen Inventory Management";
            // 
            // lblBrandHeadline
            // 
            this.lblBrandHeadline.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblBrandHeadline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.lblBrandHeadline.Location = new System.Drawing.Point(4, 54);
            this.lblBrandHeadline.Name = "lblBrandHeadline";
            this.lblBrandHeadline.Size = new System.Drawing.Size(403, 131);
            this.lblBrandHeadline.TabIndex = 2;
            this.lblBrandHeadline.Text = "Run the store\r\nfrom one place.";
            // 
            // lblBrandDescription
            // 
            this.lblBrandDescription.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblBrandDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(205)))), ((int)(((byte)(198)))));
            this.lblBrandDescription.Location = new System.Drawing.Point(3, 204);
            this.lblBrandDescription.Name = "lblBrandDescription";
            this.lblBrandDescription.Size = new System.Drawing.Size(395, 55);
            this.lblBrandDescription.TabIndex = 3;
            this.lblBrandDescription.Text = "Ring up sales, track inventory, and manage your team in one workspace.";
            // 
            // pnlLogin
            // 
            this.pnlLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.pnlLogin.Controls.Add(this.pnlLoginForm);
            this.pnlLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogin.Location = new System.Drawing.Point(561, 0);
            this.pnlLogin.Margin = new System.Windows.Forms.Padding(0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(879, 960);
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
            this.pnlLoginForm.Location = new System.Drawing.Point(156, 296);
            this.pnlLoginForm.Name = "pnlLoginForm";
            this.pnlLoginForm.Padding = new System.Windows.Forms.Padding(5);
            this.pnlLoginForm.Size = new System.Drawing.Size(526, 379);
            this.pnlLoginForm.TabIndex = 0;
            // 
            // lblSignInTitle
            // 
            this.lblSignInTitle.AutoSize = true;
            this.lblSignInTitle.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold);
            this.lblSignInTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblSignInTitle.Location = new System.Drawing.Point(30, 6);
            this.lblSignInTitle.Name = "lblSignInTitle";
            this.lblSignInTitle.Size = new System.Drawing.Size(164, 59);
            this.lblSignInTitle.TabIndex = 0;
            this.lblSignInTitle.Text = "Sign in";
            // 
            // lblSignInDescription
            // 
            this.lblSignInDescription.AutoSize = true;
            this.lblSignInDescription.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSignInDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblSignInDescription.Location = new System.Drawing.Point(33, 69);
            this.lblSignInDescription.Name = "lblSignInDescription";
            this.lblSignInDescription.Size = new System.Drawing.Size(383, 20);
            this.lblSignInDescription.TabIndex = 1;
            this.lblSignInDescription.Text = "Use your assigned staff account to open your workspace.";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblEmail.Location = new System.Drawing.Point(30, 110);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(87, 19);
            this.lblEmail.TabIndex = 2;
            this.lblEmail.Text = "Work email";
            // 
            // pnlEmailInput
            // 
            this.pnlEmailInput.BackColor = System.Drawing.Color.White;
            this.pnlEmailInput.Controls.Add(this.txtEmail);
            this.pnlEmailInput.Location = new System.Drawing.Point(25, 132);
            this.pnlEmailInput.Name = "pnlEmailInput";
            this.pnlEmailInput.Size = new System.Drawing.Size(460, 41);
            this.pnlEmailInput.TabIndex = 3;
            this.pnlEmailInput.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedInput_Paint);
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.txtEmail.Location = new System.Drawing.Point(14, 13);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(430, 18);
            this.txtEmail.TabIndex = 0;
            this.txtEmail.Enter += new System.EventHandler(this.TextBox_Enter);
            this.txtEmail.Leave += new System.EventHandler(this.TextBox_Leave);
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.lblPassword.Location = new System.Drawing.Point(30, 190);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(73, 19);
            this.lblPassword.TabIndex = 4;
            this.lblPassword.Text = "Password";
            // 
            // pnlPasswordInput
            // 
            this.pnlPasswordInput.BackColor = System.Drawing.Color.White;
            this.pnlPasswordInput.Controls.Add(this.txtPassword);
            this.pnlPasswordInput.Controls.Add(this.btnTogglePassword);
            this.pnlPasswordInput.Location = new System.Drawing.Point(25, 212);
            this.pnlPasswordInput.Name = "pnlPasswordInput";
            this.pnlPasswordInput.Size = new System.Drawing.Size(460, 41);
            this.pnlPasswordInput.TabIndex = 5;
            this.pnlPasswordInput.Paint += new System.Windows.Forms.PaintEventHandler(this.RoundedInput_Paint);
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.txtPassword.Location = new System.Drawing.Point(14, 13);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(354, 18);
            this.txtPassword.TabIndex = 1;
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
            this.btnTogglePassword.Location = new System.Drawing.Point(384, 3);
            this.btnTogglePassword.Name = "btnTogglePassword";
            this.btnTogglePassword.Size = new System.Drawing.Size(73, 40);
            this.btnTogglePassword.TabIndex = 2;
            this.btnTogglePassword.Text = "Show";
            this.btnTogglePassword.UseVisualStyleBackColor = false;
            this.btnTogglePassword.Click += new System.EventHandler(this.btnTogglePassword_Click);
            // 
            // chkKeepSignedIn
            // 
            this.chkKeepSignedIn.AutoSize = true;
            this.chkKeepSignedIn.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkKeepSignedIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(37)))), ((int)(((byte)(34)))));
            this.chkKeepSignedIn.Location = new System.Drawing.Point(30, 274);
            this.chkKeepSignedIn.Name = "chkKeepSignedIn";
            this.chkKeepSignedIn.Size = new System.Drawing.Size(140, 23);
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
            this.lnkForgotPassword.Location = new System.Drawing.Point(357, 274);
            this.lnkForgotPassword.Name = "lnkForgotPassword";
            this.lnkForgotPassword.Size = new System.Drawing.Size(128, 19);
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
            this.btnSignIn.Location = new System.Drawing.Point(25, 309);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(460, 48);
            this.btnSignIn.TabIndex = 5;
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
            this.pnlDivider.Location = new System.Drawing.Point(0, 374);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(460, 1);
            this.pnlDivider.TabIndex = 6;
            // 
            // picLogo
            // 
            this.picLogo.Image = global::UMVC_Canteen_InventorySystem.Properties.Resources.UMV_CanteenLogo;
            this.picLogo.Location = new System.Drawing.Point(64, 64);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(100, 100);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // LoginForm
            // 
            this.AcceptButton = this.btnSignIn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(245)))), ((int)(((byte)(239)))));
            this.ClientSize = new System.Drawing.Size(1440, 960);
            this.Controls.Add(this.tlpMain);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1100, 760);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UMVC Canteen Inventory System";
            this.tlpMain.ResumeLayout(false);
            this.pnlBranding.ResumeLayout(false);
            this.pnlBranding.PerformLayout();
            this.pnlBrandMessage.ResumeLayout(false);
            this.pnlBrandMessage.PerformLayout();
            this.pnlLogin.ResumeLayout(false);
            this.pnlLoginForm.ResumeLayout(false);
            this.pnlLoginForm.PerformLayout();
            this.pnlEmailInput.ResumeLayout(false);
            this.pnlEmailInput.PerformLayout();
            this.pnlPasswordInput.ResumeLayout(false);
            this.pnlPasswordInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
