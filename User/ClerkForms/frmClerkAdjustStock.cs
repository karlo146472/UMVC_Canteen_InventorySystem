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
    public partial class frmClerkAdjustStock : Form
    {
        private readonly Product product;

        public frmClerkAdjustStock()
        {
            InitializeComponent();
            btnSaveAdjustment.Click += SaveMovement;
            btnSaveAdjustment.Enabled = false;
        }

        internal frmClerkAdjustStock(ClerkInventoryItem item) : this()
        {
            product = item.Product;
            txtProduct.Text = product.ProductName;
            txtCountReference.Text = CanteenStore.NewReference("COUNT");
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode)
            {
                if (Owner is ClerkMainForm clerk)
                    ApplyClerkFonts(clerk);

                cmbReason.SelectedIndex = 1;
                if (product != null)
                {
                    nudCountedQuantity.Text = product.StockQuantity.ToString(CultureInfo.CurrentCulture);
                    txtNotes.Clear();
                }

                UpdateStockImpact();
            }

            base.OnLoad(e);
        }

        private void nudCountedQuantity_ValueChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        private void MovementInputChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        // Show the physical count and its signed difference without changing inventory.
        private void UpdateStockImpact()
        {
            if (product == null)
                return;

            string unit = product.UnitOfMeasurement;
            lblQuantityUnit.Text = ProductUnits.IsValid(unit) ? unit : "units";
            nudCountedQuantity.AccessibleName = "Counted quantity (" + lblQuantityUnit.Text + ")";
            int current = product.StockQuantity;
            bool validCount = int.TryParse(nudCountedQuantity.Text, NumberStyles.None,
                CultureInfo.CurrentCulture, out int counted) &&
                counted >= nudCountedQuantity.Minimum && counted <= nudCountedQuantity.Maximum;

            lblCurrentQuantityValue.Text = ProductUnits.FormatStockQuantity(current, unit);
            lblQuantityVarianceValue.Text = "—";
            lblNewQuantityValue.Text = "—";

            if (!validCount)
                lblValidation.Text = "Enter a whole count from 0 to 100,000.";
            else
            {
                long variance = (long)counted - current;
                lblQuantityVarianceValue.Text = (variance > 0 ? "+" : string.Empty) + ProductUnits.FormatStockQuantity(variance, unit);
                lblNewQuantityValue.Text = ProductUnits.FormatStockQuantity(counted, unit);
                lblValidation.Text = GetAdjustmentMessage(variance);
            }

            btnSaveAdjustment.Enabled = lblValidation.Text.Length == 0;
        }

        private string GetAdjustmentMessage(long variance)
        {
            if (variance == 0)
                return "No stock discrepancy detected.";

            if (cmbReason.SelectedIndex <= 0)
                return "Select a reason.";

            if (string.Equals(cmbReason.SelectedItem as string, "Other", StringComparison.Ordinal) &&
                string.IsNullOrWhiteSpace(txtNotes.Text))
                return "Explain the reason in Notes.";

            return string.Empty;
        }

        private async void SaveMovement(object sender, EventArgs args)
        {
            if (product == null) return;
            try
            {
                int quantity = (int)nudCountedQuantity.Value;
                string reference = txtCountReference.Text.Trim();
                string notes = string.Join(" · ", new[] { Convert.ToString(cmbReason.SelectedItem), txtNotes.Text.Trim() }).Trim();
                await ButtonLoading.RunAsync(btnSaveAdjustment, "Saving…",
                    () => CanteenStore.PostStock(product.ProductID, "Adjustment", quantity, null, reference, notes));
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

            foreach (Control control in new Control[] { lblProduct, lblCountedQuantity, lblReason, lblCountReference, lblNotes })
                clerk.ApplyPoppins(control, "Poppins Medium", FontStyle.Regular);

            foreach (Control control in new Control[] { lblCurrentQuantity, lblQuantityVariance, lblNewQuantity })
                clerk.ApplyPoppins(control, "Poppins", FontStyle.Regular);

            foreach (Control control in new Control[]
            {
                lblStockImpact, lblCurrentQuantityValue, lblQuantityVarianceValue, lblNewQuantityValue,
                btnCancel, btnSaveAdjustment
            })
                clerk.ApplyPoppins(control, "Poppins SemiBold", FontStyle.Bold);
        }
    }
}
