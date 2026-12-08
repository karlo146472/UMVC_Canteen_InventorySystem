using System;
using System.Net.Mail;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class CreateUserAccount : Form
    {
        public CreateUserAccount()
        {
            InitializeComponent();
            InventoryInputHint.Set(fullName, "Enter full name", showWhileFocused: true);
            InventoryInputHint.Set(workEmail, "name@umvc.example");
            InventoryInputHint.Set(password, "password");
            role.SelectedIndex = 0;
            ActiveControl = fullName;
            // The designer starts this button disabled; the click handler performs the
            // field validation and presents a message for any missing information.
            submit.Enabled = true;
            AcceptButton = submit;
            submit.Click += SubmitUser;
            cancel.Click += (sender, args) => { DialogResult = DialogResult.Cancel; Close(); };
            close.Click += (sender, args) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        public string FullName => fullName.Text.Trim();
        public string WorkEmail => workEmail.Text.Trim();
        public string UserRole => Convert.ToString(role.SelectedItem);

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
            if (password.Text.Length < 8)
            {
                MessageBox.Show(this, "Enter a password with at least eight characters.", "Create user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                password.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
