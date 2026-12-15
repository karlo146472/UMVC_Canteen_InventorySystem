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
    public partial class frmClerkAdjustStock : Form
    {
        private List<ClerkInventoryItem> products;
        private readonly ClerkInventoryItem initialProduct;
        private bool previewLoaded;
        private readonly bool isAdminPreview;

        public frmClerkAdjustStock()
        {
            InitializeComponent();
            btnSaveAdjustment.Click += SaveMovement;
        }

        internal frmClerkAdjustStock(List<ClerkInventoryItem> products, ClerkInventoryItem initialProduct) : this()
        {
            this.products = products;
            this.initialProduct = initialProduct;
        }

        internal frmClerkAdjustStock(string product, int quantity) : this()
        {
            isAdminPreview = true;
            btnSaveAdjustment.Click -= SaveMovement;
            cmbProduct.Visible = false;
            txtPreviewProduct.Text = product;
            txtPreviewProduct.Visible = true;
            lblCurrentQuantityValue.Text = $"{quantity} units";
            cmbReason.Items.Clear();
            cmbReason.Items.AddRange(new object[]
            {
                "Physical count correction", "Damaged stock correction", "Missing stock correction",
                "Receiving discrepancy", "Other"
            });
            cmbReason.SelectedIndex = 0;
            nudCountedQuantity.Visible = false;
            txtPreviewCountedQuantity.Text = $"{quantity + 1} units";
            txtPreviewCountedQuantity.Visible = true;
            lblNewQuantityValue.Text = $"{quantity + 1} units";
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !previewLoaded && !isAdminPreview)
            {
                InventoryInputHint.Set(txtCountReference, "Enter count reference", true);
                if (Owner is ClerkMainForm clerk)
                    ApplyClerkFonts(clerk);

                LoadProducts();
                cmbReason.SelectedIndex = 1;
                previewLoaded = true;
                if (initialProduct != null)
                {
                    ResetCountToRecordedStock();
                    txtCountReference.Clear();
                    txtNotes.Clear();
                }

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

            if (products.Count > 0) cmbProduct.SelectedIndex = Math.Max(0, products.IndexOf(initialProduct));
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!previewLoaded)
                return;

            ResetCountToRecordedStock();
            UpdateStockImpact();
        }

        private void nudCountedQuantity_ValueChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        private void AdjustmentInputChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        private int? GetRecordedQuantity()
        {
            int index = cmbProduct.SelectedIndex;
            return index >= 0 && index < products.Count
                ? (int?)products[index].Product.StockQuantity : null;
        }

        // A new product selection starts from its own recorded quantity.
        private void ResetCountToRecordedStock()
        {
            int? current = GetRecordedQuantity();
            nudCountedQuantity.Text = current?.ToString(CultureInfo.CurrentCulture) ?? string.Empty;
        }

        // Show the physical count and its signed difference without changing inventory.
        private void UpdateStockImpact()
        {
            if (!previewLoaded)
                return;

            int index = cmbProduct.SelectedIndex;
            bool hasProduct = index >= 0 && index < products.Count;
            string unit = hasProduct ? products[index].Product.UnitOfMeasurement : null;
            lblQuantityUnit.Text = ProductUnits.IsValid(unit) ? unit : hasProduct ? "units" : string.Empty;
            nudCountedQuantity.AccessibleName = "Counted quantity" +
                (lblQuantityUnit.Text.Length == 0 ? string.Empty : " (" + lblQuantityUnit.Text + ")");
            int? current = GetRecordedQuantity();
            bool validCount = int.TryParse(nudCountedQuantity.Text, NumberStyles.None,
                CultureInfo.CurrentCulture, out int counted) &&
                counted >= nudCountedQuantity.Minimum && counted <= nudCountedQuantity.Maximum;

            lblCurrentQuantityValue.Text = current.HasValue ? ProductUnits.FormatStockQuantity(current.Value, unit) : "—";
            lblQuantityVarianceValue.Text = "—";
            lblNewQuantityValue.Text = "—";

            if (!current.HasValue)
                lblValidation.Text = "Select a product.";
            else if (!validCount)
                lblValidation.Text = "Enter a whole count from 0 to 100,000.";
            else
            {
                long variance = (long)counted - current.Value;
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
            if (cmbProduct.SelectedIndex < 0) return;
            try
            {
                int productId = products[cmbProduct.SelectedIndex].Product.ProductID;
                int quantity = (int)nudCountedQuantity.Value;
                string reference = txtCountReference.Text.Trim();
                string notes = string.Join(" · ", new[] { Convert.ToString(cmbReason.SelectedItem), txtNotes.Text.Trim() }).Trim();
                await ButtonLoading.RunAsync(btnSaveAdjustment, "Saving…",
                    () => CanteenStore.PostStock(productId, "Adjustment", quantity, null, reference, notes));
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
