using System;
using System.Net.Mail;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;
using UMVC_Canteen_InventorySystem.Repositories;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class CreateUserAccount : Form
    {
        private readonly bool firstAdmin;
        private int? editingUserId;

        public CreateUserAccount() : this(false) { }

        internal CreateUserAccount(bool firstAdmin)
        {
            this.firstAdmin = firstAdmin;
            InitializeComponent();
            InventoryInputHint.Set(middleName, "Optional", showWhileFocused: true);
            InventoryInputHint.Set(workEmail, "name@umvc.example");
            InventoryInputHint.Set(password, "password");
            role.SelectedIndex = 0;
            if (firstAdmin)
            {
                role.SelectedItem = "Admin / Manager";
                role.Enabled = false;
                Text = "Create the first administrator";
            }
            ActiveControl = firstName;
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

                using (var confirmation = new AdminConfirmationDialog("User account created",
                    "The user account was saved successfully.", dialog.FullName, returnButtonText))
                {
                    ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, confirmation);
                }
                return true;
            }
        }

        internal void ConfigureNameEdit(int userId, string name, string savedFirstName, string savedMiddleName, string savedLastName)
        {
            editingUserId = userId;
            Text = heading.Text = "Edit user";
            subtitle.Text = "Update the name on this staff account.";
            submit.Text = "Save changes";

            workEmailLabel.Visible = workEmailOutline.Visible = false;
            passwordLabel.Visible = passwordOutline.Visible = false;
            roleLabel.Visible = roleOutline.Visible = roleHint.Visible = false;

            footer.Top = firstNameOutline.Bottom + 24;
            ClientSize = new System.Drawing.Size(ClientSize.Width, footer.Bottom + LogicalToDeviceUnits(1));

            if (savedFirstName != null && savedLastName != null)
            {
                firstName.Text = savedFirstName;
                middleName.Text = savedMiddleName;
                lastName.Text = savedLastName;
                return;
            }

            string[] parts = name.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return;

            firstName.Text = parts[0];
            if (parts.Length >= 2)
                lastName.Text = parts[parts.Length - 1];
            if (parts.Length > 2)
                middleName.Text = string.Join(" ", parts, 1, parts.Length - 2);
        }

        internal string FirstName => firstName.Text.Trim();
        internal string MiddleName => string.IsNullOrWhiteSpace(middleName.Text) ? null : middleName.Text.Trim();
        internal string LastName => lastName.Text.Trim();

        public string FullName
        {
            get
            {
                string middle = middleName.Text.Trim();
                return firstName.Text.Trim() + (middle.Length == 0 ? " " : " " + middle + " ") + lastName.Text.Trim();
            }
        }
        public string WorkEmail => workEmail.Text.Trim();
        public string UserRole => Convert.ToString(role.SelectedItem);
        internal string InitialPassword => password.Text;

        private async void SubmitUser(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(firstName.Text))
            {
                MessageBox.Show(this, "Enter the user's first name.", "Create user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                firstName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(lastName.Text))
            {
                MessageBox.Show(this, "Enter the user's last name.", "Create user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lastName.Focus();
                return;
            }
            if (FullName.Length > 100)
            {
                MessageBox.Show(this, "Use 100 characters or fewer for the combined name.", "Create user", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                firstName.Focus();
                return;
            }
            string first = FirstName;
            string middle = MiddleName;
            string last = LastName;
            if (editingUserId is int userId)
            {
                await SaveUser(() =>
                {
                    CanteenStore.UpdateUserName(userId, first, middle, last);
                    return true;
                });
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

            string email = WorkEmail;
            string initialPassword = InitialPassword;
            string selected = UserRole;
            string accountRole = selected == "Admin / Manager" ? CanteenStore.Admin :
                selected == "Inventory Clerk" ? CanteenStore.Clerk : selected;
            await SaveUser(() => CanteenStore.TryCreateAccount(first, middle, last, email, accountRole, initialPassword, firstAdmin));
        }

        private async Task SaveUser(Func<bool> work)
        {
            try
            {
                if (!await ButtonLoading.RunAsync(submit, "Saving…", work))
                {
                    MessageBox.Show(this, "This work email is already registered. Enter a different email address.",
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    workEmail.Focus();
                    workEmail.SelectAll();
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
