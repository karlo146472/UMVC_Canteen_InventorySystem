using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Drawing;
using System.Data;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Interfaces;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Setup;
using UMVC_Canteen_InventorySystem.Services;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class InventoryProductEditor : UserControl
    {
        private readonly IDatabaseConnection database;
        private readonly IProductService productService;
        private Product editingProduct;
        private string selectedImagePath;
        private bool stackedLayout;
        private bool runtimeLayoutEnabled;
        private Action<Product> completeModalSave;

        internal static bool ShowAddModal(Form owner, string returnButtonText)
        {
            var product = ShowProductModal(owner, null);
            if (product == null) return false;

            ShowCreatedConfirmation(owner, product, returnButtonText);
            return true;
        }

        internal static bool ShowEditModal(Form owner, Product product) => ShowProductModal(owner, product) != null;

        private static Product ShowProductModal(Form owner, Product existingProduct)
        {
            var workArea = Screen.FromControl(owner).WorkingArea;
            using (var dialog = new Form
            {
                Text = existingProduct == null ? "Add product" : "Edit product",
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                ClientSize = new Size(Math.Min(1214, workArea.Width - 32), Math.Min(900, workArea.Height - 64))
            })
            {
                Product savedProduct = null;
                var editor = new InventoryProductEditor(CreateDatabase(), CreateProductService(), existingProduct)
                {
                    Dock = DockStyle.Fill
                };
                dialog.Controls.Add(editor);
                editor.afterCreation.Visible = false;
                if (owner is ClerkMainForm) editor.addCategory.Visible = false;
                if (existingProduct == null) editor.ConfigureAddProductFields();
                editor.completeModalSave = product =>
                {
                    savedProduct = product;
                    dialog.DialogResult = DialogResult.OK;
                };

                return ClerkMainForm.ShowDimmedDialog(owner, dialog) == DialogResult.OK ? savedProduct : null;
            }
        }

        private void ConfigureAddProductFields()
        {
            identifiers.SuspendLayout();
            sources.SuspendLayout();
            identifiers.Controls.Remove(codeField);
            sources.Controls.Remove(barcodeField);
            var codeMargin = codeField.Margin;
            codeField.Margin = barcodeField.Margin;
            barcodeField.Margin = codeMargin;
            barcodeLabel.Text = "Barcode *";
            barcode.AccessibleName = barcodeLabel.Text;
            barcodeField.TabIndex = 0;
            productNameField.TabIndex = 1;
            categoryField.TabIndex = 0;
            codeField.TabIndex = 1;
            codeLabel.Text = "Product code (automatic)";
            code.AccessibleName = codeLabel.Text;
            code.ReadOnly = true;
            thresholdValue.ReadOnly = false;
            thresholdValue.TabStop = true;
            thresholdValue.Text = StockThresholdPolicy.FallbackUnits.ToString(CultureInfo.InvariantCulture);
            category.SelectedIndexChanged += (sender, args) => RefreshAutomaticProductCode();
            identifiers.Controls.Add(barcodeField, 0, 0);
            sources.Controls.Add(codeField, 1, 0);
            sources.ResumeLayout();
            identifiers.ResumeLayout();

            ShowSupplierField();
            ShowCodeCategoryNote(sources);
            LoadSuppliers();
            RefreshAutomaticProductCode();
        }

        private void ShowSupplierField()
        {
            int rowHeight = identifiers.Height + sources.Top - identifiers.Bottom;
            identifiers.Top += rowHeight;
            sources.Top += rowHeight;
            descriptionField.Top += rowHeight;
            measurementField.Top += rowHeight;
            info.Height += rowHeight;
            imageCard.Top += rowHeight;
            supplierField.TabIndex = 1;
            identifiers.TabIndex = 2;
            sources.TabIndex = 3;
            descriptionField.TabIndex = 4;
            supplierLabel.Text = "Supplier name *";
            subtitle.Text = "Choose an active supplier registered in Suppliers for this product.";
            roundedCorners.SetCardBorder(supplierBox, 8);
            supplierField.Show();
        }

        private void ShowCodeCategoryNote(Control codeRow)
        {
            int noteSpace = codeCategoryNote.Bottom - codeRow.Height + 4;
            codeRow.Height += noteSpace;
            if (codeRow == identifiers) sources.Top += noteSpace;
            descriptionField.Top += noteSpace;
            measurementField.Top += noteSpace;
            info.Height += noteSpace;
            imageCard.Top += noteSpace;
            codeCategoryNote.Show();
        }

        private void LoadSuppliers()
        {
            supplierPicker.DisplayMember = nameof(KeyValuePair<int, string>.Value);
            supplierPicker.Items.Add(new KeyValuePair<int, string>(0, "Select a supplier"));
            try
            {
                supplierPicker.Items.AddRange(CanteenStore.Suppliers().Rows.Cast<DataRow>()
                    .Select(row => new KeyValuePair<int, string>((int)row["SupplierID"], (string)row["SupplierName"]))
                    .Cast<object>().ToArray());
                if (supplierPicker.Items.Count == 1)
                    supplierPicker.Items[0] = new KeyValuePair<int, string>(0, "No active suppliers");
            }
            catch (System.Data.Common.DbException)
            {
                supplierPicker.Items[0] = new KeyValuePair<int, string>(0, "Suppliers unavailable");
            }
            supplierPicker.SelectedIndex = 0;
        }

        private int originalCategoryId;
        private string originalProductCode;

        private void PreviewEditedProductCode()
        {
            if (!(category.SelectedValue is int categoryId)) return;
            if (categoryId == originalCategoryId)
            {
                code.Text = originalProductCode;
                return;
            }
            RefreshAutomaticProductCode();
        }

        private void RefreshAutomaticProductCode()
        {
            if (!(category.SelectedValue is int categoryId))
            {
                code.Clear();
                return;
            }

            try
            {
                code.Text = CanteenStore.PreviewProductCode(categoryId);
            }
            catch (System.Data.Common.DbException)
            {
                code.Clear();
            }
        }

        private static void ShowCreatedConfirmation(Form owner, Product product, string returnButtonText)
        {
            using (var confirmation = new AdminConfirmationDialog("Product created",
                "The product was saved successfully.", product.ProductName, returnButtonText))
            {
                ClerkMainForm.ShowDimmedDialog(owner, confirmation);
            }
        }

        public InventoryProductEditor() : this(CreateDatabase(), CreateProductService(), null) { }

        private static IDatabaseConnection CreateDatabase() => new global::UMVC_Canteen_InventorySystem.Database();

        private static IProductService CreateProductService()
        {
            IDatabaseConnection connection = CreateDatabase();
            return new UMVC_Canteen_InventorySystem.Services.ProductService(
                new UMVC_Canteen_InventorySystem.Repositories.ProductRepository(connection),
                new UMVC_Canteen_InventorySystem.Repositories.CategoryRepository(connection));
        }

        public InventoryProductEditor(IDatabaseConnection database, IProductService productService, Product product)
        {
            InitializeComponent();
            ProductUnits.Populate(unitPicker);
            roundedCorners.SetCardBorder(unitBox, 8);
            ApplyCornerRadiusSettings();
            Resize += (sender, args) => { if (runtimeLayoutEnabled) ApplyResponsiveLayout(); };
            Load += (sender, args) => { runtimeLayoutEnabled = true; ApplyResponsiveLayout(); };
            this.database = database ?? throw new ArgumentNullException(nameof(database));
            this.productService = productService ?? throw new ArgumentNullException(nameof(productService));
            InventoryInputHint.Set(code, "Enter product code");
            InventoryInputHint.Set(productName, "Enter product name");
            InventoryInputHint.Set(description, "Describe the product");
            InventoryInputHint.Set(unitPrice, "0.00");
            InventoryInputHint.Set(costPrice, "0.00");
            thresholdValue.Text = StockThresholdPolicy.FallbackUnits + " units · default";
            InventoryInputHint.Set(category, "Select category");
            InventoryInputHint.SetBarcode(barcode);
            addCategory.Click += AddCategory;
            save.Click += SaveProduct;
            upload.Click += SelectProductImage;

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            try
            {
                new ProductCatalogInitializer(database).EnsureReady();
                category.DisplayMember = "CategoryName";
                category.ValueMember = "CategoryID";
                LoadCategories();
                if (product != null) LoadProduct(product);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "Product categories could not be loaded. Check the MySQL connection.\r\n\r\n" + exception.Message,
                    "Product catalog unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
                save.Enabled = false;
                addCategory.Enabled = false;
            }
        }

        private void AddCategory(object sender, EventArgs e)
        {
            using (var dialog = new AddCategoryDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    LoadCategories(dialog.CategoryId);
                    category.Focus();
                }
                catch (System.Data.Common.DbException)
                {
                    MessageBox.Show(this, "The category was saved. Reopen the product form to refresh the list.",
                        "Product categories", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void LoadCategories(int? selectedCategoryId = null)
        {
            category.DataSource = productService.GetCategories().ToList();
            if (selectedCategoryId.HasValue) category.SelectedValue = selectedCategoryId.Value;
        }

        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(cancel, 9);
            roundedCorners.SetCornerRadius(save, 9);
            roundedCorners.SetCardBorder(info, 15);
            roundedCorners.SetCardBorder(codeBox, 8);
            roundedCorners.SetCardBorder(productNameBox, 8);
            roundedCorners.SetCardBorder(categoryBox, 8);
            roundedCorners.SetCardBorder(barcodeBox, 8);
            roundedCorners.SetCardBorder(descriptionBox, 8);
            roundedCorners.SetCardBorder(imageCard, 15);
            roundedCorners.SetCornerRadius(upload, 9);
            roundedCorners.SetCardBorder(pricing, 15);
            roundedCorners.SetCardBorder(unitPriceBox, 8);
            roundedCorners.SetCardBorder(costPriceBox, 8);
            roundedCorners.SetCardBorder(settings, 15);
            roundedCorners.SetCardBorder(openingStockBox, 8);
            roundedCorners.SetCardBorder(thresholdBox, 8);
            roundedCorners.SetCardBorder(afterCreation, 15);
            roundedCorners.SetCornerRadius(viewStock, 9);
        }

        private void ApplyResponsiveLayout()
        {
            if (editorColumns == null || heading == null) return;

            int availableWidth = Math.Max(699, editorViewport.ClientSize.Width - 56);
            bool useStackedLayout = availableWidth < 1100;
            editorColumns.SuspendLayout();

            if (stackedLayout != useStackedLayout)
            {
                editorColumns.Controls.Remove(leftColumn);
                editorColumns.Controls.Remove(rightColumn);
                editorColumns.ColumnStyles.Clear();
                editorColumns.RowStyles.Clear();

                if (useStackedLayout)
                {
                    editorColumns.ColumnCount = 1;
                    editorColumns.RowCount = 2;
                    editorColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                    editorColumns.RowStyles.Add(new RowStyle(SizeType.Absolute, 640F));
                    editorColumns.RowStyles.Add(new RowStyle(SizeType.Absolute, 640F));
                    leftColumn.Margin = Padding.Empty;
                    rightColumn.Margin = Padding.Empty;
                    editorColumns.Controls.Add(leftColumn, 0, 0);
                    editorColumns.Controls.Add(rightColumn, 0, 1);
                }
                else
                {
                    editorColumns.ColumnCount = 2;
                    editorColumns.RowCount = 1;
                    editorColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61.9F));
                    editorColumns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38.1F));
                    editorColumns.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                    leftColumn.Margin = new Padding(0, 0, 8, 0);
                    rightColumn.Margin = new Padding(8, 0, 0, 0);
                    editorColumns.Controls.Add(leftColumn, 0, 0);
                    editorColumns.Controls.Add(rightColumn, 1, 0);
                }

                stackedLayout = useStackedLayout;
            }

            editorColumns.Width = availableWidth;
            editorColumns.Height = useStackedLayout ? 1280 : 640;
            editorColumns.Location = new System.Drawing.Point(28, useStackedLayout ? 240 : 187);
            if (useStackedLayout)
            {
                heading.Width = Math.Max(280, availableWidth - 250);
                subtitle.Width = availableWidth;
            }
            else
            {
                heading.Width = 460;
                subtitle.Width = 660;
            }

            editorViewport.AutoScrollMinSize = new Size(755, editorColumns.Bottom + 24);
            editorColumns.ResumeLayout(true);
        }

        public void ShowEditMode()
        {
            heading.Text = "Edit product";
            subtitle.Text = "Update catalog details and critical stock settings for this product.";
            save.Text = "Save changes";
            stockLabel.Text = editingProduct == null ? "Current stock" : "Stock on hand: " + ProductUnits.FormatQuantity(editingProduct.StockQuantity, editingProduct.UnitOfMeasurement);
            openingStockBox.Visible = false;
            thresholdField.Top = openingStockBox.Top;
            settings.Height = thresholdField.Bottom + 19;
            afterCreation.Visible = false;
        }

        private void LoadProduct(Product product)
        {
            editingProduct = product;
            originalCategoryId = product.CategoryID;
            originalProductCode = product.ProductCode;
            code.ReadOnly = true;
            ShowSupplierField();
            ShowCodeCategoryNote(identifiers);
            supplierLabel.Text = "Supplier name";
            supplierPicker.Hide();
            supplierBox.Controls.Add(new TextBox
            {
                AccessibleName = supplierLabel.Text,
                Text = string.IsNullOrWhiteSpace(product.SupplierName) ? "Unassigned" : product.SupplierName,
                ReadOnly = true,
                TabStop = false,
                BackColor = supplierBox.BackColor,
                BorderStyle = BorderStyle.None,
                Font = supplierPicker.Font,
                Location = supplierPicker.Location,
                Width = supplierPicker.Width,
                Anchor = supplierPicker.Anchor
            });
            code.Text = product.ProductCode;
            barcode.Text = product.Barcode;
            if (!string.IsNullOrWhiteSpace(product.Barcode)) barcodeLabel.Text = "Barcode *";
            productName.Text = product.ProductName;
            description.Text = product.Description;
            unitPrice.Text = product.SellingPrice.ToString("0.00", Peso.Culture);
            costPrice.Text = product.CostPrice.ToString("0.00", Peso.Culture);
            thresholdValue.ReadOnly = false;
            thresholdValue.TabStop = true;
            thresholdValue.Text = product.CriticalStockLevel.ToString(CultureInfo.InvariantCulture);
            ProductUnits.Select(unitPicker, product.UnitOfMeasurement);
            selectedImagePath = product.ProductImage;
            if (product.CategoryID > 0) category.SelectedValue = product.CategoryID;
            category.SelectedIndexChanged += (sender, args) => PreviewEditedProductCode();
            ShowEditMode();
        }

        private async void SaveProduct(object sender, EventArgs e)
        {
            string name = productName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show(this, "Enter a product name.", "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                productName.Focus();
                return;
            }

            if (!(category.SelectedValue is int categoryId) || categoryId <= 0)
            {
                MessageBox.Show(this, "Select a category.", "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                category.Focus();
                return;
            }

            bool generateCode = editingProduct == null ? completeModalSave != null : categoryId != originalCategoryId;
            string productCode = editingProduct != null && !generateCode ? originalProductCode : code.Text.Trim();
            if (!generateCode && string.IsNullOrWhiteSpace(productCode))
            {
                MessageBox.Show(this, editingProduct == null ? "Enter a product code." :
                    "Select a different category to generate a code for this product.",
                    "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (editingProduct == null) code.Focus();
                else category.Focus();
                return;
            }

            int? supplierId = editingProduct == null && supplierPicker.SelectedItem is KeyValuePair<int, string> supplier && supplier.Key > 0
                ? (int?)supplier.Key : null;
            if (editingProduct == null && completeModalSave != null && !supplierId.HasValue)
            {
                MessageBox.Show(this, "Select a supplier.", "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                supplierPicker.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(barcode.Text) &&
                (editingProduct == null ? completeModalSave != null : !string.IsNullOrWhiteSpace(editingProduct.Barcode)))
            {
                MessageBox.Show(this, "Enter or scan a barcode.", "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                barcode.Focus();
                return;
            }

            string selectedUnit = ProductUnits.Selected(unitPicker);
            if (!ProductUnits.IsValid(selectedUnit))
            {
                MessageBox.Show(this, "Select a unit of measurement.", "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                unitPicker.Focus();
                return;
            }

            decimal sellingPrice;
            decimal cost;
            if (!Peso.TryParseProductPrice(unitPrice.Text, out sellingPrice))
            {
                MessageBox.Show(this, "Enter a nonnegative selling price with up to two decimal places.", "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                unitPrice.Focus();
                return;
            }
            if (!Peso.TryParseProductPrice(costPrice.Text, out cost))
            {
                MessageBox.Show(this, "Enter a nonnegative cost price with up to two decimal places.", "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                costPrice.Focus();
                return;
            }
            int openingQuantity = 0;
            if (editingProduct == null &&
                !int.TryParse(openingStock.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out openingQuantity))
            {
                MessageBox.Show(this, "Enter a whole number of units, zero or more.", "Stock on hand",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                openingStock.SelectAll();
                openingStock.Focus();
                return;
            }
            int threshold = 0;
            if ((completeModalSave != null || editingProduct != null) &&
                (!int.TryParse(thresholdValue.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out threshold) || threshold < 1))
            {
                MessageBox.Show(this, "Enter a whole number of 1 or more for critical stock level.", "Stock settings",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                thresholdValue.Focus();
                return;
            }

            var product = new Product
            {
                ProductID = editingProduct?.ProductID ?? 0,
                StockQuantity = editingProduct?.StockQuantity ?? openingQuantity,
                CriticalStockLevel = editingProduct?.CriticalStockLevel ?? threshold,
                IsActive = editingProduct?.IsActive ?? true,
                UnitOfMeasurement = selectedUnit,
                ProductCode = productCode,
                Barcode = barcode.Text,
                ProductName = name,
                CategoryID = categoryId,
                Description = description.Text,
                SellingPrice = sellingPrice,
                CostPrice = cost,
                ProductImage = selectedImagePath
            };
            try
            {
                int? updatedThreshold = editingProduct != null && threshold != editingProduct.CriticalStockLevel
                    ? (int?)threshold : null;
                bool saved = await ButtonLoading.RunAsync(save, "Saving…", () => CanteenStore.TrySaveProduct(product, supplierId,
                    generateCode: generateCode, updatedThreshold: updatedThreshold));
                if (!saved)
                {
                    MessageBox.Show(this, CanteenStore.DuplicateProductBarcodeMessage, "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    barcode.Focus();
                    barcode.SelectAll();
                    return;
                }
            }
            catch (ArgumentException exception)
            {
                MessageBox.Show(this, exception.Message, "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The product could not be saved. Check for a duplicate product code and verify the database connection.\r\n\r\n" + exception.Message,
                    "Save product failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (completeModalSave != null)
            {
                completeModalSave(product);
                return;
            }

            if (FindForm() is AdminMainForm owner)
            {
                if (editingProduct == null)
                    ShowCreatedConfirmation(owner, product, "Back to Inventory");
                owner.OpenInventory();
            }
        }

        private void SelectProductImage(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select product image";
                dialog.Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files|*.*";
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                selectedImagePath = dialog.FileName;
                imageNote.Text = System.IO.Path.GetFileName(selectedImagePath);
            }
        }

        private void ReturnToInventory(object sender, EventArgs e)
        {
            var owner = FindForm();
            if (completeModalSave != null && owner != null)
                owner.DialogResult = DialogResult.Cancel;
            else
                (owner as AdminMainForm)?.OpenInventory();
        }
        private void OpenStock(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventoryStock();
    }
}
