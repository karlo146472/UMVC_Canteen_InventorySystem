using System;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucSupplier : UserControl
    {
        private PurchaseOrderEditor editor;

        public ucSupplier()
        {
            InitializeComponent();
            InventoryInputHint.Set(search, "Search suppliers by name or email");
            supplierFilter.SelectedIndex = 0;
            orderFilter.SelectedIndex = 0;
            ResizeSurface(this, EventArgs.Empty);
        }

        private void ResizeSurface(object sender, EventArgs e)
        {
            surface.Width = Math.Max(880, viewport.ClientSize.Width);
        }

        private void OpenAddSupplier(object sender, EventArgs e)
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
            using (var dialog = new AddSupplierDialog())
            {
                shade.Show(owner);
                dialog.ShowDialog(shade);
            }

            owner.Activate();
            addSupplier.Focus();
        }

        private void OpenPurchaseOrder(object sender, EventArgs e)
        {
            editor = new PurchaseOrderEditor { Dock = DockStyle.Fill };
            editor.CancelRequested += ClosePurchaseOrder;
            viewport.Visible = false;
            Controls.Add(editor);
            editor.Focus();
        }

        private void ClosePurchaseOrder(object sender, EventArgs e)
        {
            editor.Dispose();
            editor = null;
            viewport.Visible = true;
            createOrder.Focus();
        }
    }
}
