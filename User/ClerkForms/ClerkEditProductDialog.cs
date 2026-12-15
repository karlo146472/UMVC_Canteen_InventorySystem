using System;
using System.Collections.Generic;
using System.Data;
using UMVC_Canteen_InventorySystem.Repositories;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using UMVC_Canteen_InventorySystem.Models;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;

namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    public partial class ClerkEditProductDialog : Form
    {
        private ClerkInventoryItem item;
        private Func<string, bool> isDuplicateCode;
        private string imagePath;

        internal int? SelectedSupplierId => cmbSupplier.SelectedItem is KeyValuePair<int, string> supplier && supplier.Key > 0
            ? (int?)supplier.Key : null;

        public ClerkEditProductDialog()
        {
            InitializeComponent();
            ProductUnits.Populate(cmbUnit);
            InventoryInputHint.SetBarcode(txtBarcode);
        }

        internal ClerkEditProductDialog(ClerkInventoryItem item, IEnumerable<ProductCategory> categories, Func<string, bool> isDuplicateCode)
            : this()
        {
            this.item = item;
            this.isDuplicateCode = isDuplicateCode;

            var product = item.Product;
            lblSubtitle.Text = $"Manage catalog information and reorder settings for {product.ProductCode}.";
            txtProductCode.Text = product.ProductCode;
            txtProductName.Text = product.ProductName;
            cmbCategory.Items.AddRange(categories.Cast<object>().ToArray());
            cmbCategory.SelectedItem = cmbCategory.Items.OfType<ProductCategory>()
                .FirstOrDefault(category => category.CategoryID == product.CategoryID);
            cmbCategory.SelectedIndexChanged += (sender, args) => PreviewEditedProductCode();
            txtBarcode.Text = product.Barcode;
            txtDescription.Text = product.Description;
            txtSellingPrice.Text = product.SellingPrice.ToString("C2", Peso.Culture);
            txtCostPrice.Text = product.CostPrice.ToString("0.00", Peso.Culture);
            ProductUnits.Select(cmbUnit, product.UnitOfMeasurement);
            cmbSupplier.DisplayMember = nameof(KeyValuePair<int, string>.Value);
            cmbSupplier.Items.Add(new KeyValuePair<int, string>(0, "Select a supplier"));
            cmbSupplier.SelectedIndex = 0;
            foreach (DataRow supplier in CanteenStore.Suppliers().Rows)
            {
                int supplierId = (int)supplier["SupplierID"];
                int index = cmbSupplier.Items.Add(new KeyValuePair<int, string>(supplierId, (string)supplier["SupplierName"]));
                if (supplierId == product.SupplierID)
                    cmbSupplier.SelectedIndex = index;
            }
            lblOnHandValue.Text = ProductUnits.FormatQuantity(product.StockQuantity, product.UnitOfMeasurement);
            txtCriticalStockValue.Text = product.CriticalStockLevel.ToString(CultureInfo.InvariantCulture);
            SetImagePath(product.ProductImage);
        }

        private void PreviewEditedProductCode()
        {
            if (!(cmbCategory.SelectedItem is ProductCategory category)) return;
            if (category.CategoryID == item.Product.CategoryID)
            {
                txtProductCode.Text = item.Product.ProductCode;
                return;
            }

            try
            {
                txtProductCode.Text = CanteenStore.PreviewProductCode(category.CategoryID);
            }
            catch (System.Data.Common.DbException)
            {
                txtProductCode.Clear();
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            int? supplierId = SelectedSupplierId;
            if (!supplierId.HasValue)
            {
                ShowError(cmbSupplier, "Select a supplier.");
                return;
            }

            string code = txtProductCode.Text.Trim();
            string name = txtProductName.Text.Trim();

            if (!(cmbCategory.SelectedItem is ProductCategory category))
            {
                ShowError(cmbCategory, "Select a category.");
                return;
            }

            bool categoryChanged = category.CategoryID != item.Product.CategoryID;
            if (!categoryChanged && code.Length == 0)
            {
                ShowError(txtProductCode, "Enter a product code.");
                return;
            }

            if (!categoryChanged && isDuplicateCode(code))
            {
                ShowError(txtProductCode, "That product code is already in use.");
                return;
            }

            if (name.Length == 0)
            {
                ShowError(txtProductName, "Enter a product name.");
                return;
            }

            string selectedUnit = ProductUnits.Selected(cmbUnit);
            if (!ProductUnits.IsValid(selectedUnit))
            {
                ShowError(cmbUnit, "Select a unit of measurement.");
                return;
            }

            string barcode;
            try { barcode = BarcodeHelper.Normalize(txtBarcode.Text); }
            catch (ArgumentException exception)
            {
                ShowError(txtBarcode, exception.Message);
                return;
            }

            if (barcode == null)
            {
                ShowError(txtBarcode, "Enter or scan a barcode.");
                return;
            }

            if (!Peso.TryParseProductPrice(txtSellingPrice.Text, out decimal sellingPrice))
            {
                ShowError(txtSellingPrice, "Enter a nonnegative unit price with up to two decimal places.");
                return;
            }
            if (!Peso.TryParseProductPrice(txtCostPrice.Text, out decimal costPrice))
            {
                ShowError(txtCostPrice, "Enter a nonnegative cost price with up to two decimal places.");
                return;
            }

            if (!int.TryParse(txtCriticalStockValue.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int threshold) ||
                threshold < 1)
            {
                ShowError(txtCriticalStockValue, "Enter a whole number of 1 or more for critical stock level.");
                return;
            }

            var product = new Product
            {
                ProductID = item.Product.ProductID, ProductName = name, ProductCode = code,
                CategoryID = category.CategoryID, Barcode = barcode, Description = txtDescription.Text.Trim(),
                UnitOfMeasurement = selectedUnit, SellingPrice = sellingPrice, CostPrice = costPrice,
                ProductImage = imagePath, StockQuantity = item.Product.StockQuantity
            };
            int? updatedThreshold = threshold != item.Product.CriticalStockLevel ? (int?)threshold : null;
            try
            {
                bool saved = await ButtonLoading.RunAsync(btnSave, "Saving…",
                    () => CanteenStore.TrySaveProduct(product, supplierId, categoryChanged, updatedThreshold));
                if (!saved)
                {
                    ShowError(txtBarcode, CanteenStore.DuplicateProductBarcodeMessage);
                    txtBarcode.SelectAll();
                    return;
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Save product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowError(Control field, string message)
        {
            lblError.Text = message;
            field.Focus();
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (var picker = new OpenFileDialog())
            {
                picker.Title = "Choose a product image";
                picker.Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif";
                if (picker.ShowDialog(this) != DialogResult.OK)
                    return;

                SetImagePath(picker.FileName);
            }
        }

        // Keep the local file reference in memory until Save is clicked.
        private void SetImagePath(string path)
        {
            imagePath = path;
            lblImageName.Text = string.IsNullOrEmpty(path) ? "No image added" : Path.GetFileName(path);
        }
    }
}
