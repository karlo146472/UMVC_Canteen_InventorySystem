using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;

namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    public partial class ClerkEditProductDialog : Form
    {
        private static readonly CultureInfo PriceCulture = CultureInfo.GetCultureInfo("en-PH");

        private ClerkInventoryItem item;
        private Func<string, bool> isDuplicateCode;
        private string imagePath;

        public ClerkEditProductDialog()
        {
            InitializeComponent();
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
            cmbSupplier.Items.Add("Northline Foods");
            cmbSupplier.Text = item.Supplier ?? string.Empty;
            txtDescription.Text = product.Description;
            txtSellingPrice.Text = product.SellingPrice.ToString("₱#,##0.00", PriceCulture);
            txtCostPrice.Text = product.CostPrice.ToString("0.00", PriceCulture);
            lblOnHandValue.Text = $"{product.StockQuantity} units";
            txtCriticalStock.Text = product.CriticalStockLevel.ToString(PriceCulture);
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

            if (!decimal.TryParse(txtCostPrice.Text.Trim(), NumberStyles.AllowDecimalPoint, PriceCulture, out decimal cost)
                || decimal.Round(cost, 2) != cost)
            {
                ShowError(txtCostPrice, "Enter a non-negative cost with up to two decimal places.");
                return;
            }

            if (!int.TryParse(txtCriticalStock.Text.Trim(), NumberStyles.None, PriceCulture, out int critical))
            {
                ShowError(txtCriticalStock, "Enter a non-negative whole number for critical stock.");
                return;
            }

            // Apply edits only after every field passes validation.
            var product = item.Product;
            product.ProductCode = code;
            product.ProductName = name;
            product.Description = txtDescription.Text.Trim();
            product.CostPrice = cost;
            product.CriticalStockLevel = critical;
            product.ProductImage = imagePath;
            item.Category = category;
            item.Supplier = cmbSupplier.Text.Trim();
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
