using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    public partial class frmClerkStockOut : Form
    {
        private List<ClerkInventoryItem> products;
        private bool previewLoaded;

        public frmClerkStockOut()
        {
            InitializeComponent();
        }

        internal frmClerkStockOut(List<ClerkInventoryItem> products) : this()
        {
            this.products = products;
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !previewLoaded)
            {
                InventoryInputHint.Set(txtBatchReference, "Enter batch reference", true);
                if (Owner is ClerkMainForm clerk)
                    ApplyClerkFonts(clerk);

                LoadSampleProducts();
                cmbReason.SelectedIndex = 1;
                previewLoaded = true;
                UpdateStockImpact();
            }

            base.OnLoad(e);
        }

        private void LoadSampleProducts()
        {
            if (products == null)
                products = ucClerkInventory.CreateSampleItems();

            foreach (var item in products)
                cmbProduct.Items.Add($"{item.Product.ProductName} · {item.Product.ProductCode}");

            int sampleIndex = products.FindIndex(item => item.Product.ProductCode == "ESS-412");
            if (products.Count > 0)
                cmbProduct.SelectedIndex = sampleIndex >= 0 ? sampleIndex : 0;
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        private void nudQuantityRemoved_ValueChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        // Preview the removal without changing stock or creating a movement record.
        private void UpdateStockImpact()
        {
            if (!previewLoaded)
                return;

            int index = cmbProduct.SelectedIndex;
            int? current = index >= 0 && index < products.Count ? (int?)products[index].Product.StockQuantity : null;
            bool validQuantity = int.TryParse(nudQuantityRemoved.Text, NumberStyles.None,
                CultureInfo.CurrentCulture, out int removed) &&
                removed >= nudQuantityRemoved.Minimum && removed <= nudQuantityRemoved.Maximum;

            lblCurrentQuantityValue.Text = current.HasValue ? $"{current:N0} units" : "—";
            lblRemovedQuantityValue.Text = validQuantity ? $"−{removed:N0} units" : "—";
            lblNewQuantityValue.Text = "—";
            btnRecordStockOut.Enabled = false;

            if (!current.HasValue)
                lblValidation.Text = "Select a product.";
            else if (current.Value <= 0)
                lblValidation.Text = "No stock available";
            else if (!validQuantity)
                lblValidation.Text = "Enter a whole quantity from 1 to 100,000.";
            else if (removed > current.Value)
                lblValidation.Text = "Insufficient stock";
            else
            {
                lblNewQuantityValue.Text = $"{current.Value - removed:N0} units";
                bool hasReason = cmbReason.SelectedIndex > 0;
                lblValidation.Text = hasReason ? string.Empty : "Select a reason.";
                btnRecordStockOut.Enabled = hasReason;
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
