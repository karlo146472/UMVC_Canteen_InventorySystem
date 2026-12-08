using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucUserManagement : UserControl
    {
        private static readonly List<UserAccountSample> userAccounts = new List<UserAccountSample>
        {
            new UserAccountSample("Alex Reyes", "alex.reyes@umvc.example", "Admin / Manager", "Active"),
            new UserAccountSample("Maya Santos", "maya.santos@umvc.example", "Cashier", "Active")
        };

        public ucUserManagement()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            InventoryInputHint.Set(search, "Search by name or email");
            roleFilter.SelectedIndex = 0;
            statusFilter.SelectedIndex = 0;
            search.TextChanged += (sender, args) => RefreshUsers();
            roleFilter.SelectedIndexChanged += (sender, args) => RefreshUsers();
            statusFilter.SelectedIndexChanged += (sender, args) => RefreshUsers();

            // Permissions reference table from the design.
            permissions.Rows.Add("System access, users and all reports", "Full access", "—", "—");
            permissions.Rows.Add("Process sales and issue receipts", "Allowed", "Allowed", "—");
            permissions.Rows.Add("View inventory levels", "Allowed", "Allowed", "Allowed");
            permissions.Rows.Add("Manage stock, record in/out and update products", "Allowed", "—", "Allowed");
            permissions.Rows.Add("Generate inventory reports", "Allowed", "—", "Allowed");
            permissions.Rows.Add("Adjust selling prices", "Allowed", "—", "—");
            permissions.Rows.Add("Void or refund a sale", "Approve / process", "Request approval", "—");
            permissions.ClearSelection();
            RefreshUsers();
            ResizeSurface(this, EventArgs.Empty);
        }

        private void ResizeSurface(object sender, EventArgs e)
        {
            int availableWidth = viewport.Width;
            if (surface.Height > viewport.Height)
                availableWidth -= SystemInformation.VerticalScrollBarWidth;

            surface.Width = Math.Max(1080, availableWidth);
            if (viewport.IsHandleCreated)
                viewport.BeginInvoke((MethodInvoker)viewport.PerformLayout);
        }

        private void OpenCreateUser(object sender, EventArgs e)
        {
            Form owner = FindForm();
            if (owner == null) return;

            using (var shade = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Bounds = owner.RectangleToScreen(owner.ClientRectangle),
                BackColor = Color.Black,
                Opacity = 0.4
            })
            using (var dialog = new CreateUserAccount())
            {
                shade.Show(owner);
                if (dialog.ShowDialog(shade) == DialogResult.OK)
                {
                    if (userAccounts.Any(user => user.Email.Equals(dialog.WorkEmail, StringComparison.OrdinalIgnoreCase)))
                    {
                        MessageBox.Show(owner, "A user with this email address already exists.", "User already exists",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        userAccounts.Add(new UserAccountSample(dialog.FullName, dialog.WorkEmail, dialog.UserRole, "Active"));
                        RefreshUsers();
                    }
                }
            }

            owner.Activate();
            createUser.Focus();
        }

        private void RefreshUsers()
        {
            if (users == null) return;
            string query = search.Text.Trim();
            string selectedRole = roleFilter.SelectedItem as string;
            string selectedStatus = statusFilter.SelectedItem as string;
            users.Rows.Clear();
            foreach (UserAccountSample account in userAccounts.Where(user =>
                (string.IsNullOrEmpty(selectedRole) || selectedRole == "All roles" || user.Role == selectedRole) &&
                (string.IsNullOrEmpty(selectedStatus) || selectedStatus == "All statuses" || user.Status == selectedStatus) &&
                (query.Length == 0 || user.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 user.Email.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)))
            {
                int rowIndex = users.Rows.Add(account.Name, account.Email, account.Role, account.Status);
                users.Rows[rowIndex].Tag = account;
                users.Rows[rowIndex].Cells[0].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                users.Rows[rowIndex].Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (account.Status == "Active")
                {
                    users.Rows[rowIndex].Cells[3].Style.BackColor = Color.FromArgb(232, 243, 235);
                    users.Rows[rowIndex].Cells[3].Style.ForeColor = Color.FromArgb(43, 107, 80);
                }
                else
                {
                    users.Rows[rowIndex].Cells[3].Style.BackColor = Color.FromArgb(255, 244, 206);
                    users.Rows[rowIndex].Cells[3].Style.ForeColor = Color.FromArgb(156, 69, 28);
                }
            }
            users.ClearSelection();
        }

        private sealed class UserAccountSample
        {
            public UserAccountSample(string name, string email, string role, string status)
            { Name = name; Email = email; Role = role; Status = status; }
            public string Name { get; private set; }
            public string Email { get; private set; }
            public string Role { get; private set; }
            public string Status { get; private set; }
        }
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(createUser, 8);
            roundedCorners.SetCornerRadius(searchBox, 8);
            roundedCorners.SetCornerRadius(roleFilterBox, 8);
            roundedCorners.SetCornerRadius(statusFilterBox, 8);
            roundedCorners.SetCornerRadius(users, 12);
            roundedCorners.SetCornerRadius(permissions, 12);
        }
    }
}
