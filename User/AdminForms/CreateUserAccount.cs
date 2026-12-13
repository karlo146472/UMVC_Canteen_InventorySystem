using System;
using System.Net.Mail;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;
using UMVC_Canteen_InventorySystem.Repositories;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class CreateUserAccount : Form
    {
        public CreateUserAccount() : this(false) { }

        internal CreateUserAccount(bool firstAdmin)
        {
            InitializeComponent();
            InventoryInputHint.Set(fullName, "Enter full name", showWhileFocused: true);
            InventoryInputHint.Set(workEmail, "name@umvc.example");
            InventoryInputHint.Set(password, "password");
            role.SelectedIndex = 0;
            if (firstAdmin)
            {
                role.SelectedItem = "Admin / Manager";
                role.Enabled = false;
                Text = "Create the first administrator";
            }
            ActiveControl = fullName;
            // The designer starts this button disabled; the click handler performs the
            // field validation and presents a message for any missing information.
            submit.Enabled = true;
            AcceptButton = submit;
            submit.Click += SubmitUser;
            cancel.Click += (sender, args) => { DialogResult = DialogResult.Cancel; Close(); };
            close.Click += (sender, args) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        internal static bool ShowForAdmin(Form owner, string returnButtonText)
        {
            using (var dialog = new CreateUserAccount())
            {
                if (ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, dialog) != DialogResult.OK)
                    return false;

                try
                {
                    string selected = dialog.UserRole;
                    string role = selected == "Admin / Manager" ? CanteenStore.Admin :
                        selected == "Inventory Clerk" ? CanteenStore.Clerk : selected;
                    CanteenStore.CreateAccount(dialog.FullName, dialog.WorkEmail, role, dialog.InitialPassword);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(owner, exception.Message, "Create user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                using (var confirmation = new AdminConfirmationDialog("User account created",
                    "The user account was saved successfully.", dialog.FullName, returnButtonText))
                {
                    ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, confirmation);
                }
                return true;
            }
        }

        public string FullName => fullName.Text.Trim();
        public string WorkEmail => workEmail.Text.Trim();
        public string UserRole => Convert.ToString(role.SelectedItem);
        internal string InitialPassword => password.Text;

        private void SubmitUser(object sender, EventArgs e)
        {
            if (FullName.Length == 0)
            {
                MessageBox.Show(this, "Enter the user's full name.", "Create user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                fullName.Focus();
                return;
            }
            try
            {
                var parsedEmail = new MailAddress(WorkEmail);
                if (!parsedEmail.Address.Equals(WorkEmail, StringComparison.OrdinalIgnoreCase)) throw new FormatException();
            }
            catch
            {
                MessageBox.Show(this, "Enter a valid work email address.", "Create user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                workEmail.Focus();
                return;
            }
            if (role.SelectedIndex <= 0)
            {
                MessageBox.Show(this, "Select a role for this user.", "Create user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                role.Focus();
                return;
            }
            if (password.Text.Length < 12)
            {
                MessageBox.Show(this, "Enter a password with at least 12 characters.", "Create user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                password.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
