using System;
using System.Drawing;
using System.IO;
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

        public ClerkEditProductDialog()
        {
            InitializeComponent();
            InventoryInputHint.SetBarcode(txtBarcode);
        }

        internal ClerkEditProductDialog(ClerkInventoryItem item, string[] categories, Func<string, bool> isDuplicateCode)
            : this()
        {
            this.item = item;
            this.isDuplicateCode = isDuplicateCode;

            var product = item.Product;
            lblSubtitle.Text = $"Manage catalog information and reorder settings for {product.ProductCode}.";
            txtProductCode.Text = product.ProductCode;
            txtProductName.Text = product.ProductName;
            cmbCategory.Items.AddRange(categories);
            cmbCategory.SelectedItem = item.Category;
            txtBarcode.Text = product.Barcode;
            txtCostPrice.ReadOnly = true;
            txtDescription.Text = product.Description;
            txtSellingPrice.Text = product.SellingPrice.ToString("C2", Peso.Culture);
            txtCostPrice.Text = product.CostPrice.ToString("0.00", Peso.Culture);
            lblOnHandValue.Text = $"{product.StockQuantity} units";
            lblCriticalStockValue.Text = product.CriticalStockLevel.ToString(Peso.Culture) + " units";
            SetImagePath(product.ProductImage);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string code = txtProductCode.Text.Trim();
            string name = txtProductName.Text.Trim();

            if (code.Length == 0)
            {
                ShowError(txtProductCode, "Enter a product code.");
                return;
            }

            if (isDuplicateCode(code))
            {
                ShowError(txtProductCode, "That product code is already in use.");
                return;
            }

            if (name.Length == 0)
            {
                ShowError(txtProductName, "Enter a product name.");
                return;
            }

            if (!(cmbCategory.SelectedItem is string category))
            {
                ShowError(cmbCategory, "Select a category.");
                return;
            }

            string barcode;
            try { barcode = BarcodeHelper.Normalize(txtBarcode.Text); }
            catch (ArgumentException exception)
            {
                ShowError(txtBarcode, exception.Message);
                return;
            }

            // Apply edits only after every field passes validation.
            var product = item.Product;
            product.ProductCode = code;
            product.Barcode = barcode;
            product.ProductName = name;
            product.Description = txtDescription.Text.Trim();
            product.ProductImage = imagePath;
            item.Category = category;
            DialogResult = DialogResult.OK;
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
