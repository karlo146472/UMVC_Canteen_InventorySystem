using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms
{
    public partial class LoginForm : Form
    {
        private const string EmailPlaceholder = "name@umvc.example";
        private const string PasswordPlaceholder = "Enter your password";
        private bool showingPassword;

        public LoginForm()
        {
            InitializeComponent();
            ApplyAvailableFont();
            SetPlaceholder(txtEmail, EmailPlaceholder);
            SetPlaceholder(txtPassword, PasswordPlaceholder);
            CenterLoginForm();
        }

        private void ApplyAvailableFont()
        {
            // Designer files use Segoe UI so the form opens safely on every machine.
            // Use Poppins when it is installed, otherwise retain that fallback.
            bool poppinsInstalled = FontFamily.Families.Any(f =>
                string.Equals(f.Name, "Poppins", StringComparison.OrdinalIgnoreCase));

            if (poppinsInstalled)
            {
                ApplyFont(this, new Font("Poppins", 10F, FontStyle.Regular));
            }
        }

        private static void ApplyFont(Control parent, Font font)
        {
            foreach (Control child in parent.Controls)
            {
                child.Font = new Font(font.FontFamily, child.Font.Size, child.Font.Style);
                ApplyFont(child, font);
            }
        }

        private void CenterLoginForm()
        {
            int x = Math.Max(0, (pnlLogin.ClientSize.Width - pnlLoginForm.Width) / 2);
            int y = Math.Max(0, (pnlLogin.ClientSize.Height - pnlLoginForm.Height) / 2);
            pnlLoginForm.Location = new Point(x, y);
        }

        private void pnlLogin_Resize(object sender, EventArgs e)
        {
            CenterLoginForm();
        }

        private void SetPlaceholder(TextBox textBox, string placeholder)
        {
            textBox.Tag = placeholder;
            textBox.Text = placeholder;
            textBox.ForeColor = UiTheme.MutedBrown;
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            string placeholder = textBox.Tag as string;
            if (textBox.Text == placeholder)
            {
                textBox.Clear();
                textBox.ForeColor = UiTheme.PrimaryDark;
            }
        }

        private void TextBox_Leave(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                SetPlaceholder(textBox, textBox.Tag as string);
            }
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == PasswordPlaceholder)
            {
                return;
            }

            showingPassword = !showingPassword;
            txtPassword.UseSystemPasswordChar = !showingPassword;
            btnTogglePassword.Text = showingPassword ? "Hide" : "Show";
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            bool emailEmpty = string.IsNullOrWhiteSpace(txtEmail.Text) || txtEmail.Text == EmailPlaceholder;
            bool passwordEmpty = string.IsNullOrWhiteSpace(txtPassword.Text) || txtPassword.Text == PasswordPlaceholder;


            if (emailEmpty || passwordEmpty)
            {
                MessageBox.Show("Enter your work email and password to continue.", "Sign in",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (emailEmpty)
                {
                    txtEmail.Focus();
                }
                else
                {
                    txtPassword.Focus();
                }
                return;
            }

            if (txtEmail.Text == "cashier" && txtPassword.Text == "cashier")
            {
                MainForm cashierForm = new MainForm();
                cashierForm.Show();
                this.Hide();
            }
            else if (txtEmail.Text == "admin" && txtPassword.Text == "admin")
            {
                AdminMainForm cashierForm = new AdminMainForm();
                cashierForm.Show();
                this.Hide();
            }
            else if (txtEmail.Text == "clerk" && txtPassword.Text == "clerk")
            {
                var clerkForm = new ClerkMainForm();
                clerkForm.FormClosed += (closedForm, args) =>
                {
                    txtPassword.Clear();
                    Show();
                    txtPassword.Focus();
                };
                clerkForm.Show();
                Hide();
            }
            else
            {
                MessageBox.Show("The email or password is incorrect.", "Sign in",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                txtPassword.SelectAll();
            }
        }

        private void lnkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Please contact the system administrator to reset your password.",
                "Forgot password", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSignIn_MouseEnter(object sender, EventArgs e)
        {
            btnSignIn.BackColor = Color.FromArgb(255, 224, 124);
        }

        private void btnSignIn_MouseLeave(object sender, EventArgs e)
        {
            btnSignIn.BackColor = UiTheme.PrimaryYellow;
        }

        private void RoundedInput_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = (Panel)sender;
            using (GraphicsPath path = CreateRoundedPath(panel.ClientRectangle, 8))
            using (Pen pen = new Pen(UiTheme.InputBorder, 1F))
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void btnSignIn_Resize(object sender, EventArgs e)
        {
            using (GraphicsPath path = CreateRoundedPath(btnSignIn.ClientRectangle, 10))
            {
                btnSignIn.Region = new Region(path);
            }
        }

        private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Rectangle arc = new Rectangle(bounds.X, bounds.Y, diameter, diameter);
            GraphicsPath path = new GraphicsPath();
            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.X;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
