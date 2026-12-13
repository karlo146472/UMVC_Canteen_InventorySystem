using System;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class frmAdminAddProduct : Form
    {
        public frmAdminAddProduct()
        {
            InitializeComponent();
            cmbCategory.SelectedIndex = 0;
            cmbPrimarySupplier.SelectedIndex = 0;
        }

        internal frmAdminAddProduct(string sku, string productName, string category, int stockOnHand,
            int criticalStockLevel) : this()
        {
            Text = lblModalTitle.Text = "Edit product";
            lblModalDescription.Text = $"Manage catalog information and reorder settings for {sku}.";
            btnCreateProduct.Text = "Save changes";
            txtSku.Text = sku;
            txtProductName.Text = productName;
            cmbCategory.SelectedItem = category;
            lblOpeningStock.Text = "Stock on hand";
            lblOpeningStockValue.Text = FormatUnits(stockOnHand);
            txtCriticalStockLevel.Text = FormatUnits(criticalStockLevel);

            // The reference supplies pricing and catalog details for this demo item.
            if (sku == "SNK-426")
            {
                cmbPrimarySupplier.SelectedItem = "Northline Foods";
                txtDescription.Text = "Crunchy oat cookies in a resealable 150 g pouch.";
                nudUnitPrice.Value = 4.20m;
                nudCostPrice.Value = 2.10m;
            }
        }

        private static string FormatUnits(int quantity)
        {
            return quantity == 1 ? "1 unit" : $"{quantity} units";
        }

        protected override void OnLoad(EventArgs e)
        {
            // Apply the existing inventory hints after the controls have handles.
            InventoryInputHint.Set(txtProductBarcode, "Enter product barcode or scan", true);
            InventoryInputHint.Set(txtSku, "Enter SKU", true);
            InventoryInputHint.Set(txtProductName, "Enter product name", true);
            InventoryInputHint.Set(txtDescription, "Describe the product", true);
            InventoryInputHint.Set(txtCriticalStockLevel, "Enter threshold", true);
            base.OnLoad(e);
        }
    }
}
