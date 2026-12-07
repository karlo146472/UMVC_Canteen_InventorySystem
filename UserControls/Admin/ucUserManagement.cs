using System;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucUserManagement : UserControl
    {
        public ucUserManagement()
        {
            InitializeComponent();
            InventoryInputHint.Set(search, "Search by name or email");
            roleFilter.SelectedIndex = 0;
            statusFilter.SelectedIndex = 0;

            // The permissions matrix is reference copy from the design.
            permissions.Rows.Add("System access, users and all reports", "Full access", "—", "—");
            permissions.Rows.Add("Process sales and issue receipts", "Allowed", "Allowed", "—");
            permissions.Rows.Add("View inventory levels", "Allowed", "Allowed", "Allowed");
            permissions.Rows.Add("Manage stock, record in/out and update products", "Allowed", "—", "Allowed");
            permissions.Rows.Add("Generate inventory reports", "Allowed", "—", "Allowed");
            permissions.Rows.Add("Adjust selling prices", "Allowed", "—", "—");
            permissions.Rows.Add("Void or refund a sale", "Approve / process", "Request approval", "—");
            permissions.ClearSelection();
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
            if (owner == null)
                return;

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
                dialog.ShowDialog(shade);
            }

            owner.Activate();
            createUser.Focus();
        }
    }
}
