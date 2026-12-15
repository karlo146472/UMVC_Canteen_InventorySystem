using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    public partial class frmClerkStockIn : Form
    {
        private List<ClerkInventoryItem> products;
        private bool previewLoaded;
        private readonly bool isAdminPreview;

        public frmClerkStockIn()
        {
            InitializeComponent();
            btnRecordStockIn.Click += SaveMovement;
        }

        internal frmClerkStockIn(List<ClerkInventoryItem> products) : this()
        {
            this.products = products;
        }

        internal frmClerkStockIn(string product, int quantity) : this()
        {
            isAdminPreview = true;
            btnRecordStockIn.Click -= SaveMovement;
            cmbProduct.Visible = false;
            txtPreviewProduct.Text = product;
            txtPreviewProduct.Visible = true;
            lblCurrentQuantityValue.Text = $"{quantity} units";
            cmbSupplier.Items.AddRange(new object[] { "Harvest Bakery Co.", "Northline Foods" });
            cmbSupplier.SelectedIndex = 0;
            lblNewQuantityValue.Text = $"{quantity + 24} units";
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !previewLoaded && !isAdminPreview)
            {
                InventoryInputHint.Set(txtSupplierReference, "Enter supplier reference", true);
                if (Owner is ClerkMainForm clerk)
                    ApplyClerkFonts(clerk);

                LoadProducts();
                LoadSuppliers();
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

        private void LoadSuppliers()
        {
            cmbSupplier.DisplayMember = "SupplierName";
            cmbSupplier.ValueMember = "SupplierID";
            cmbSupplier.DataSource = CanteenStore.Suppliers();
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        private void nudQuantityReceived_ValueChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        private void UpdateStockImpact()
        {
            if (!previewLoaded)
                return;

            int index = cmbProduct.SelectedIndex;
            bool hasProduct = index >= 0 && index < products.Count;
            string unit = hasProduct ? products[index].Product.UnitOfMeasurement : null;
            lblQuantityUnit.Text = ProductUnits.IsValid(unit) ? unit : hasProduct ? "units" : string.Empty;
            nudQuantityReceived.AccessibleName = "Quantity received" +
                (lblQuantityUnit.Text.Length == 0 ? string.Empty : " (" + lblQuantityUnit.Text + ")");
            int? current = index >= 0 && index < products.Count ? (int?)products[index].Product.StockQuantity : null;
            bool validQuantity = int.TryParse(nudQuantityReceived.Text, NumberStyles.None,
                CultureInfo.CurrentCulture, out int received) &&
                received >= nudQuantityReceived.Minimum && received <= nudQuantityReceived.Maximum;

            lblCurrentQuantityValue.Text = current.HasValue ? ProductUnits.FormatStockQuantity(current.Value, unit) : "—";
            lblIncomingQuantityValue.Text = validQuantity ? "+" + ProductUnits.FormatStockQuantity(received, unit) : "—";
            lblNewQuantityValue.Text = current.HasValue && validQuantity
                ? ProductUnits.FormatStockQuantity((long)current.Value + received, unit) : "—";
        }

        private async void SaveMovement(object sender, EventArgs args)
        {
            if (cmbProduct.SelectedIndex < 0) return;
            try
            {
                int productId = products[cmbProduct.SelectedIndex].Product.ProductID;
                int quantity = (int)nudQuantityReceived.Value;
                int? supplierId = cmbSupplier.SelectedValue is int id ? (int?)id : null;
                string reference = txtSupplierReference.Text.Trim();
                string notes = txtNotes.Text.Trim();
                await ButtonLoading.RunAsync(btnRecordStockIn, "Recording…",
                    () => CanteenStore.PostStock(productId, "StockIn", quantity, supplierId, reference, notes));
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
