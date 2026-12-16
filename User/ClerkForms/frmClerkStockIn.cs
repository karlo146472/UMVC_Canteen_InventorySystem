using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    public partial class frmClerkStockIn : Form
    {
        private readonly Product product;

        public frmClerkStockIn()
        {
            InitializeComponent();
            btnRecordStockIn.Click += SaveMovement;
            btnRecordStockIn.Enabled = false;
        }

        internal frmClerkStockIn(ClerkInventoryItem item) : this()
        {
            product = item.Product;
            txtProduct.Text = product.ProductName;
            txtSupplier.Text = string.IsNullOrWhiteSpace(product.SupplierName) ? "Unassigned" : product.SupplierName;
            btnRecordStockIn.Enabled = true;
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode)
            {
                InventoryInputHint.Set(txtSupplierReference, "Enter supplier reference", true);
                if (Owner is ClerkMainForm clerk)
                    ApplyClerkFonts(clerk);

                UpdateStockImpact();
            }

            base.OnLoad(e);
        }

        private void nudQuantityReceived_ValueChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        private void UpdateStockImpact()
        {
            if (product == null)
                return;

            string unit = product.UnitOfMeasurement;
            lblQuantityUnit.Text = ProductUnits.IsValid(unit) ? unit : "units";
            nudQuantityReceived.AccessibleName = "Quantity received (" + lblQuantityUnit.Text + ")";
            bool validQuantity = int.TryParse(nudQuantityReceived.Text, NumberStyles.None,
                CultureInfo.CurrentCulture, out int received) &&
                received >= nudQuantityReceived.Minimum && received <= nudQuantityReceived.Maximum;

            lblCurrentQuantityValue.Text = ProductUnits.FormatStockQuantity(product.StockQuantity, unit);
            lblIncomingQuantityValue.Text = validQuantity ? "+" + ProductUnits.FormatStockQuantity(received, unit) : "—";
            lblNewQuantityValue.Text = validQuantity
                ? ProductUnits.FormatStockQuantity((long)product.StockQuantity + received, unit) : "—";
        }

        private async void SaveMovement(object sender, EventArgs args)
        {
            if (product == null) return;
            try
            {
                int quantity = (int)nudQuantityReceived.Value;
                string reference = txtSupplierReference.Text.Trim();
                string notes = txtNotes.Text.Trim();
                await ButtonLoading.RunAsync(btnRecordStockIn, "Recording…",
                    () => CanteenStore.PostStock(product.ProductID, "StockIn", quantity, product.SupplierID, reference, notes));
                DialogResult = DialogResult.OK;
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Stock movement", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplyClerkFonts(ClerkMainForm clerk)
        {
            clerk.ApplyPoppins(lblModalTitle, "Poppins", FontStyle.Bold);

            foreach (Control control in new Control[] { lblProduct, lblQuantityReceived, lblSupplier, lblSupplierReference, lblNotes })
                clerk.ApplyPoppins(control, "Poppins Medium", FontStyle.Regular);

            foreach (Control control in new Control[] { lblCurrentQuantity, lblIncomingQuantity, lblNewQuantity })
                clerk.ApplyPoppins(control, "Poppins", FontStyle.Regular);

            foreach (Control control in new Control[]
            {
                lblStockImpact, lblCurrentQuantityValue, lblIncomingQuantityValue, lblNewQuantityValue,
                btnCancel, btnRecordStockIn
            })
                clerk.ApplyPoppins(control, "Poppins SemiBold", FontStyle.Bold);
        }
    }
}
