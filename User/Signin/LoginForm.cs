using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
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
            lblVersion.Text = $"UMVC Version {typeof(LoginForm).Assembly.GetName().Version.ToString(3)}";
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
            int margin = LogicalToDeviceUnits(24);
            int preferredWidth = (int)(pnlLogin.ClientSize.Width * 0.52);
            pnlLoginForm.Width = Math.Min(Math.Max(0, pnlLogin.ClientSize.Width - margin * 2),
                Math.Max(LogicalToDeviceUnits(365), Math.Min(LogicalToDeviceUnits(520), preferredWidth)));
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

        private async void btnSignIn_Click(object sender, EventArgs e)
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


            try
            {
                string email = txtEmail.Text.Trim();
                string password = txtPassword.Text;
                var account = await ButtonLoading.RunAsync(btnSignIn, "Signing in…", () => CanteenStore.SignIn(email, password));
                if (account == null)
                {
                    MessageBox.Show(this, "The username or password is incorrect, or the account is inactive.",
                        "Sign in", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.SelectAll();
                    return;
                }
                CanteenStore.CurrentUser = account;
                Form main;
                switch (account.Role)
                {
                    case CanteenStore.Admin: main = new AdminMainForm(); break;
                    case CanteenStore.Cashier: main = new MainForm(); break;
                    case CanteenStore.Clerk: main = new ClerkMainForm(); break;
                    default: throw new InvalidOperationException("This role cannot sign in.");
                }
                main.FormClosed += (closed, args) =>
                {
                    CanteenStore.CurrentUser = null;
                    SetPlaceholder(txtPassword, PasswordPlaceholder);
                    Show();
                    txtPassword.Focus();
                };
                Hide();
                main.Show();
            }
            catch (Exception exception)
            {
                CanteenStore.CurrentUser = null;
                Show();
                MessageBox.Show(this, exception.Message, "Sign in failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            lblPasswordPlaceholder.Visible = txtPassword.Text == PasswordPlaceholder;
        }

        private void lblPasswordPlaceholder_Click(object sender, EventArgs e)
        {
            txtPassword.Focus();
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
