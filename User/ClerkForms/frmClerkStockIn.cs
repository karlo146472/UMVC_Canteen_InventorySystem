using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    public partial class frmClerkStockIn : Form
    {
        private List<ClerkInventoryItem> products;
        private bool previewLoaded;

        public frmClerkStockIn()
        {
            InitializeComponent();
        }

        internal frmClerkStockIn(List<ClerkInventoryItem> products) : this()
        {
            this.products = products;
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !previewLoaded)
            {
                InventoryInputHint.Set(txtSupplierReference, "Enter supplier reference", true);
                if (Owner is ClerkMainForm clerk)
                    ApplyClerkFonts(clerk);

                LoadSampleProducts();
                LoadSampleSuppliers();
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

            int sampleIndex = products.FindIndex(item => item.Product.ProductCode == "BKY-301");
            if (products.Count > 0)
                cmbProduct.SelectedIndex = sampleIndex >= 0 ? sampleIndex : 0;
        }

        private void LoadSampleSuppliers()
        {
            string[] sampleSuppliers = { "Harvest Bakery Co.", "Northline Foods" };
            var suppliers = sampleSuppliers.Concat(products.Select(item => item.Supplier))
                .Where(name => !string.IsNullOrWhiteSpace(name)).Distinct(StringComparer.OrdinalIgnoreCase);

            cmbSupplier.Items.Add("Select supplier");
            cmbSupplier.Items.AddRange(suppliers.ToArray());
            cmbSupplier.SelectedItem = sampleSuppliers[0];
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        private void nudQuantityReceived_ValueChanged(object sender, EventArgs e)
        {
            UpdateStockImpact();
        }

        // Read the current sample quantity and show the projection without changing stock.
        private void UpdateStockImpact()
        {
            if (!previewLoaded)
                return;

            int index = cmbProduct.SelectedIndex;
            int? current = index >= 0 && index < products.Count ? (int?)products[index].Product.StockQuantity : null;
            bool validQuantity = int.TryParse(nudQuantityReceived.Text, NumberStyles.None,
                CultureInfo.CurrentCulture, out int received) &&
                received >= nudQuantityReceived.Minimum && received <= nudQuantityReceived.Maximum;

            lblCurrentQuantityValue.Text = current.HasValue ? $"{current:N0} units" : "—";
            lblIncomingQuantityValue.Text = validQuantity ? $"+{received:N0} units" : "—";
            lblNewQuantityValue.Text = current.HasValue && validQuantity
                ? $"{(long)current.Value + received:N0} units" : "—";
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
