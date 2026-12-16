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
    public partial class frmClerkStockOut : Form
    {
        private readonly Product product;

        public frmClerkStockOut()
        {
            InitializeComponent();
            btnRecordStockOut.Click += SaveMovement;
            btnRecordStockOut.Enabled = false;
        }

        internal frmClerkStockOut(ClerkInventoryItem item) : this()
        {
            product = item.Product;
            txtProduct.Text = product.ProductName;
            txtBatchReference.Text = CanteenStore.NewReference("BATCH");
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode)
            {
                if (Owner is ClerkMainForm clerk)
                    ApplyClerkFonts(clerk);

                cmbReason.SelectedIndex = 1;
                UpdateStockImpact();
            }

            base.OnLoad(e);
        }

        private void nudQuantityRemoved_ValueChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        private void MovementInputChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        // Preview the removal without changing stock or creating a movement record.
        private void UpdateStockImpact()
        {
            if (product == null)
                return;

            string unit = product.UnitOfMeasurement;
            lblQuantityUnit.Text = ProductUnits.IsValid(unit) ? unit : "units";
            nudQuantityRemoved.AccessibleName = "Quantity removed (" + lblQuantityUnit.Text + ")";
            int current = product.StockQuantity;
            bool validQuantity = int.TryParse(nudQuantityRemoved.Text, NumberStyles.None,
                CultureInfo.CurrentCulture, out int removed) &&
                removed >= nudQuantityRemoved.Minimum && removed <= nudQuantityRemoved.Maximum;

            lblCurrentQuantityValue.Text = ProductUnits.FormatStockQuantity(current, unit);
            lblRemovedQuantityValue.Text = validQuantity ? "−" + ProductUnits.FormatStockQuantity(removed, unit) : "—";
            lblNewQuantityValue.Text = "—";
            btnRecordStockOut.Enabled = false;

            if (current <= 0)
                lblValidation.Text = "No stock available";
            else if (!validQuantity)
                lblValidation.Text = "Enter a whole quantity from 1 to 100,000.";
            else if (removed > current)
                lblValidation.Text = "Insufficient stock";
            else
            {
                lblNewQuantityValue.Text = ProductUnits.FormatStockQuantity(current - removed, unit);
                bool hasReason = cmbReason.SelectedIndex > 0;
                lblValidation.Text = hasReason ? string.Empty : "Select a reason.";
                btnRecordStockOut.Enabled = hasReason;
            }
        }

        private async void SaveMovement(object sender, EventArgs args)
        {
            if (product == null) return;
            try
            {
                int quantity = (int)nudQuantityRemoved.Value;
                string reference = txtBatchReference.Text.Trim();
                string notes = string.Join(" · ", new[] { Convert.ToString(cmbReason.SelectedItem), txtNotes.Text.Trim() }).Trim();
                await ButtonLoading.RunAsync(btnRecordStockOut, "Recording…",
                    () => CanteenStore.PostStock(product.ProductID, "StockOut", quantity, null, reference, notes));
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

            foreach (Control control in new Control[] { lblProduct, lblQuantityRemoved, lblReason, lblBatchReference, lblNotes })
                clerk.ApplyPoppins(control, "Poppins Medium", FontStyle.Regular);

            foreach (Control control in new Control[] { lblCurrentQuantity, lblRemovedQuantity, lblNewQuantity })
                clerk.ApplyPoppins(control, "Poppins", FontStyle.Regular);

            foreach (Control control in new Control[]
            {
                lblStockImpact, lblCurrentQuantityValue, lblRemovedQuantityValue, lblNewQuantityValue,
                btnCancel, btnRecordStockOut
            })
                clerk.ApplyPoppins(control, "Poppins SemiBold", FontStyle.Bold);
        }
    }
}
