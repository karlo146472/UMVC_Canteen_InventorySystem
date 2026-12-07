using System;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class PurchaseOrderEditor : UserControl
    {
        public PurchaseOrderEditor()
        {
            InitializeComponent();
            InventoryInputHint.Set(supplier, "Select supplier");
            ResizeSurface(this, EventArgs.Empty);
        }

        internal event EventHandler CancelRequested;

        private void ResizeSurface(object sender, EventArgs e)
        {
            surface.Width = Math.Max(925, viewport.ClientSize.Width);
        }

        private void GoBack(object sender, EventArgs e)
        {
            CancelRequested?.Invoke(this, EventArgs.Empty);
        }

        private void AddLineItem(object sender, EventArgs e)
        {
            int rowIndex = lineItems.Rows.Add();
            lineItems.CurrentCell = lineItems.Rows[rowIndex].Cells[lineItemsProduct.Index];
            lineItems.Focus();
            lineItems.BeginEdit(true);
        }
    }
}
