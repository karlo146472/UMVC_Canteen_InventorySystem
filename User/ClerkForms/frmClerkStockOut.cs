using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    public partial class frmClerkStockOut : Form
    {
        private List<ClerkInventoryItem> products;
        private bool previewLoaded;
        private readonly bool isAdminPreview;

        public frmClerkStockOut()
        {
            InitializeComponent();
            btnRecordStockOut.Click += SaveMovement;
        }

        internal frmClerkStockOut(List<ClerkInventoryItem> products) : this()
        {
            this.products = products;
        }

        internal frmClerkStockOut(string product, int quantity) : this()
        {
            isAdminPreview = true;
            btnRecordStockOut.Click -= SaveMovement;
            cmbProduct.Visible = false;
            txtPreviewProduct.Text = product;
            txtPreviewProduct.Visible = true;
            lblCurrentQuantityValue.Text = $"{quantity} units";
            cmbReason.Items.Clear();
            cmbReason.Items.AddRange(new object[] { "Expired items", "Damaged items", "Spoiled items", "Internal consumption", "Other" });
            cmbReason.SelectedIndex = 0;
            int removed = Math.Min(quantity, 3);
            nudQuantityRemoved.Visible = false;
            txtPreviewQuantityRemoved.Text = $"{removed} units";
            txtPreviewQuantityRemoved.Visible = true;
            lblRemovedQuantityValue.Text = $"−{removed} units";
            lblNewQuantityValue.Text = $"{quantity - removed} units";
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !previewLoaded && !isAdminPreview)
            {
                InventoryInputHint.Set(txtBatchReference, "Enter batch reference", true);
                if (Owner is ClerkMainForm clerk)
                    ApplyClerkFonts(clerk);

                LoadProducts();
                cmbReason.SelectedIndex = 1;
                previewLoaded = true;
                UpdateStockImpact();
            }

            base.OnLoad(e);
        }

        private void LoadProducts()
        {
            if (products == null)
                products = ucClerkInventory.LoadItems();

            foreach (var item in products)
                cmbProduct.Items.Add(BarcodeHelper.ProductChoice(item.Product));

            if (products.Count > 0) cmbProduct.SelectedIndex = 0;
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
            bool hasProduct = index >= 0 && index < products.Count;
            string unit = hasProduct ? products[index].Product.UnitOfMeasurement : null;
            lblQuantityUnit.Text = ProductUnits.IsValid(unit) ? unit : hasProduct ? "units" : string.Empty;
            nudQuantityRemoved.AccessibleName = "Quantity removed" +
                (lblQuantityUnit.Text.Length == 0 ? string.Empty : " (" + lblQuantityUnit.Text + ")");
            int? current = index >= 0 && index < products.Count ? (int?)products[index].Product.StockQuantity : null;
            bool validQuantity = int.TryParse(nudQuantityRemoved.Text, NumberStyles.None,
                CultureInfo.CurrentCulture, out int removed) &&
                removed >= nudQuantityRemoved.Minimum && removed <= nudQuantityRemoved.Maximum;

            lblCurrentQuantityValue.Text = current.HasValue ? ProductUnits.FormatStockQuantity(current.Value, unit) : "—";
            lblRemovedQuantityValue.Text = validQuantity ? "−" + ProductUnits.FormatStockQuantity(removed, unit) : "—";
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
                lblNewQuantityValue.Text = ProductUnits.FormatStockQuantity(current.Value - removed, unit);
                bool hasReason = cmbReason.SelectedIndex > 0;
                lblValidation.Text = hasReason ? string.Empty : "Select a reason.";
                btnRecordStockOut.Enabled = hasReason;
            }
        }

        private async void SaveMovement(object sender, EventArgs args)
        {
            if (cmbProduct.SelectedIndex < 0) return;
            try
            {
                int productId = products[cmbProduct.SelectedIndex].Product.ProductID;
                int quantity = (int)nudQuantityRemoved.Value;
                string reference = txtBatchReference.Text.Trim();
                string notes = string.Join(" · ", new[] { Convert.ToString(cmbReason.SelectedItem), txtNotes.Text.Trim() }).Trim();
                await ButtonLoading.RunAsync(btnRecordStockOut, "Recording…",
                    () => CanteenStore.PostStock(productId, "StockOut", quantity, null, reference, notes));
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
