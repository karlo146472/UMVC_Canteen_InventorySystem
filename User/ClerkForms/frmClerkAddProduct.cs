using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Repositories;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;
using UMVC_Canteen_InventorySystem.Utilities;
using UMVC_Canteen_InventorySystem.Services;

namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    public partial class frmClerkAddProduct : Form
    {
        private string selectedImagePath;

        public frmClerkAddProduct()
        {
            InitializeComponent();
            ProductUnits.Populate(cmbUnit);
            cmbCategory.SelectedIndex = 0;
            cmbSupplier.DisplayMember = nameof(KeyValuePair<int, string>.Value);
            cmbSupplier.Items.Add(new KeyValuePair<int, string>(0, "Select a supplier"));
            cmbSupplier.SelectedIndex = 0;
            InventoryInputHint.SetBarcode(txtBarcode);
            txtCriticalStockLevel.Text = StockThresholdPolicy.FallbackUnits.ToString(CultureInfo.InvariantCulture);
        }

        internal frmClerkAddProduct(IEnumerable<ProductCategory> categories, IEnumerable<KeyValuePair<int, string>> suppliers) : this()
        {
            cmbCategory.Items.AddRange(categories.Cast<object>().ToArray());
            cmbSupplier.Items.AddRange(suppliers.Cast<object>().ToArray());
            if (cmbSupplier.Items.Count == 1)
                cmbSupplier.Items[0] = new KeyValuePair<int, string>(0, "No active suppliers");
            cmbCategory.SelectedIndexChanged += (sender, args) => RefreshProductCode();
        }

        private void RefreshProductCode()
        {
            lblValidation.Text = string.Empty;
            if (!(cmbCategory.SelectedItem is ProductCategory category))
            {
                txtProductCode.Clear();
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

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode)
            {
                var workArea = Screen.FromControl(Owner ?? this).WorkingArea;
                ClientSize = new Size(ClientSize.Width, Math.Min(ClientSize.Height, workArea.Height - LogicalToDeviceUnits(24)));
                InventoryInputHint.Set(txtProductCode, "Generated from category", true);
                InventoryInputHint.Set(txtProductName, "Enter product name", true);
                if (Owner is ClerkMainForm clerk)
                    ApplyClerkFonts(clerk);
            }

            base.OnLoad(e);
        }

        private async void btnCreateProduct_Click(object sender, EventArgs e)
        {
            string code = txtProductCode.Text.Trim();
            string name = txtProductName.Text.Trim();

            if (!(cmbSupplier.SelectedItem is KeyValuePair<int, string> supplier) || supplier.Key <= 0)
            {
                ShowValidation(cmbSupplier, "Select a supplier.");
                return;
            }

            if (name.Length == 0)
            {
                ShowValidation(txtProductName, "Enter a product name.");
                return;
            }

            if (!(cmbCategory.SelectedItem is ProductCategory category))
            {
                ShowValidation(cmbCategory, "Select a category.");
                return;
            }

            string selectedUnit = ProductUnits.Selected(cmbUnit);
            if (!ProductUnits.IsValid(selectedUnit))
            {
                ShowValidation(cmbUnit, "Select a unit of measurement.");
                return;
            }

            string barcode;
            try { barcode = BarcodeHelper.Normalize(txtBarcode.Text); }
            catch (ArgumentException exception)
            {
                ShowValidation(txtBarcode, exception.Message);
                return;
            }

            if (barcode == null)
            {
                ShowValidation(txtBarcode, "Enter or scan a barcode.");
                return;
            }

            decimal sellingPrice = nudUnitPrice.Value;
            decimal costPrice = nudCostPrice.Value;
            if (!Peso.IsValidProductPrice(sellingPrice))
            {
                ShowValidation(nudUnitPrice, "Enter a nonnegative unit price with up to two decimal places.");
                return;
            }
            if (!Peso.IsValidProductPrice(costPrice))
            {
                ShowValidation(nudCostPrice, "Enter a nonnegative cost price with up to two decimal places.");
                return;
            }

            if (!int.TryParse(txtOpeningStock.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int openingStock))
            {
                ShowValidation(txtOpeningStock, "Enter a whole number of units, zero or more.");
                return;
            }

            if (!int.TryParse(txtCriticalStockLevel.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int threshold) ||
                threshold < 1)
            {
                ShowValidation(txtCriticalStockLevel, "Enter a whole number of 1 or more for critical stock level.");
                return;
            }

            var createdProduct = new ClerkInventoryItem(name, code, category.CategoryName,
                sellingPrice, costPrice, openingStock)
            {
                Product =
                {
                    CategoryID = category.CategoryID,
                    UnitOfMeasurement = selectedUnit,
                    Barcode = barcode,
                    Description = txtDescription.Text.Trim(),
                    ProductImage = selectedImagePath,
                    CriticalStockLevel = threshold
                }
            };
            try
            {
                bool saved = await ButtonLoading.RunAsync(btnCreateProduct, "Creating…",
                    () => CanteenStore.TrySaveProduct(createdProduct.Product, supplier.Key, generateCode: true));
                if (!saved)
                {
                    ShowValidation(txtBarcode, CanteenStore.DuplicateProductBarcodeMessage);
                    txtBarcode.SelectAll();
                    return;
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Create product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUploadImage_Click(object sender, EventArgs e)
        {
            using (var picker = new OpenFileDialog
            {
                Title = "Choose a product image",
                Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif",
                CheckFileExists = true
            })
            {
                if (picker.ShowDialog(this) == DialogResult.OK)
                    SetProductImage(picker.FileName);
            }
        }

        private void SetProductImage(string path)
        {
            if (path.Length > 255)
            {
                ShowValidation(btnUploadImage, "Choose an image with a shorter folder path.");
                return;
            }

            selectedImagePath = path;
            lblImageStatus.Text = Path.GetFileName(path);
            lblValidation.Text = string.Empty;
        }

        private void ShowValidation(Control input, string message)
        {
            lblValidation.Text = message;
            input.Focus();
        }

        // Reuse the Clerk window's bundled Poppins faces for GDI+ labels and buttons.
        private void ApplyClerkFonts(ClerkMainForm clerk)
        {
            clerk.ApplyPoppins(lblModalTitle, "Poppins", FontStyle.Bold);
            clerk.ApplyPoppins(lblModalDescription, "Poppins", FontStyle.Regular);
            clerk.ApplyPoppins(lblOpeningStock, "Poppins", FontStyle.Regular);
            clerk.ApplyPoppins(lblImageStatus, "Poppins", FontStyle.Regular);

            foreach (Control control in new Control[]
            {
                lblProductInformation, lblPricing, lblStockSettings, lblProductImage,
                btnUploadImage, btnCancel, btnCreateProduct
            })
                clerk.ApplyPoppins(control, "Poppins SemiBold", FontStyle.Bold);

            foreach (Control control in new Control[]
            {
                lblProductCode, lblProductName, lblCategory, lblBarcode, lblDescription, lblSupplierName, lblUnit,
                lblUnitPrice, lblCostPrice, lblCriticalStockLevel
            })
                clerk.ApplyPoppins(control, "Poppins Medium", FontStyle.Regular);
        }
    }
}
