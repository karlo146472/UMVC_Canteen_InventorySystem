using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Interfaces;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Setup;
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
            InventoryInputHint.Set(threshold, "Enter threshold");
            InventoryInputHint.Set(category, "Select category");
            supplier.Enabled = false;
            supplier.Items.Clear();
            supplier.Items.Add("Supplier is selected on a purchase order");
            supplier.SelectedIndex = 0;
            save.Click += SaveProduct;
            upload.Click += SelectProductImage;

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            try
            {
                new ProductCatalogInitializer(database).EnsureReady();
                category.DataSource = productService.GetCategories().ToList();
                category.DisplayMember = "CategoryName";
                category.ValueMember = "CategoryID";
                if (product != null) LoadProduct(product);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "Product categories could not be loaded. Check the MySQL connection.\r\n\r\n" + exception.Message,
                    "Product catalog unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
                save.Enabled = false;
            }
        }

        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(cancel, 9);
            roundedCorners.SetCornerRadius(save, 9);
            roundedCorners.SetCornerRadius(info, 15);
            roundedCorners.SetCornerRadius(codeBox, 8);
            roundedCorners.SetCornerRadius(productNameBox, 8);
            roundedCorners.SetCornerRadius(categoryBox, 8);
            roundedCorners.SetCornerRadius(supplierBox, 8);
            roundedCorners.SetCornerRadius(descriptionBox, 8);
            roundedCorners.SetCornerRadius(imageCard, 15);
            roundedCorners.SetCornerRadius(upload, 9);
            roundedCorners.SetCornerRadius(pricing, 15);
            roundedCorners.SetCornerRadius(managerBadge, 8);
            roundedCorners.SetCornerRadius(unitPriceBox, 8);
            roundedCorners.SetCornerRadius(costPriceBox, 8);
            roundedCorners.SetCornerRadius(settings, 15);
            roundedCorners.SetCornerRadius(thresholdBox, 8);
            roundedCorners.SetCornerRadius(afterCreation, 15);
            roundedCorners.SetCornerRadius(viewStock, 9);
        }

        private void ApplyResponsiveLayout()
        {
            if (editorColumns == null || heading == null) return;

            int availableWidth = Math.Max(320, ClientSize.Width - 56);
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
                    editorColumns.RowStyles.Add(new RowStyle(SizeType.Absolute, 540F));
                    editorColumns.RowStyles.Add(new RowStyle(SizeType.Absolute, 540F));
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
            editorColumns.Height = useStackedLayout ? 1080 : 540;
            editorColumns.Location = new System.Drawing.Point(28, useStackedLayout ? 240 : 187);
            if (useStackedLayout)
            {
                heading.Width = Math.Max(280, availableWidth - 250);
                subtitle.Width = availableWidth;
                int actionX = Math.Max(28, ClientSize.Width - 28 - cancel.Width - 10 - save.Width);
                cancel.Location = new System.Drawing.Point(actionX, 184);
                save.Location = new System.Drawing.Point(actionX + cancel.Width + 10, 184);
            }
            else
            {
                heading.Width = 460;
                subtitle.Width = 660;
                int actionX = Math.Max(28, ClientSize.Width - 28 - cancel.Width - 10 - save.Width);
                cancel.Location = new System.Drawing.Point(actionX, 113);
                save.Location = new System.Drawing.Point(actionX + cancel.Width + 10, 113);
            }

            AutoScrollMinSize = new System.Drawing.Size(Math.Max(755, editorColumns.Right + 28), Math.Max(765, editorColumns.Bottom + 80));
            editorColumns.ResumeLayout(true);
        }

        public void ShowEditMode()
        {
            heading.Text = "Edit product";
            subtitle.Text = "Manage catalog information and reorder settings.";
            save.Text = "Save changes";
            stockLabel.Text = editingProduct == null ? "Current stock" : "Current stock: " + editingProduct.StockQuantity;
            managerBadge.Visible = true;
            afterCreation.Visible = false;
        }

        private void LoadProduct(Product product)
        {
            editingProduct = product;
            code.Text = product.ProductCode;
            productName.Text = product.ProductName;
            description.Text = product.Description;
            unitPrice.Text = product.SellingPrice.ToString("0.00", CultureInfo.InvariantCulture);
            costPrice.Text = product.CostPrice.ToString("0.00", CultureInfo.InvariantCulture);
            threshold.Text = product.CriticalStockLevel.ToString(CultureInfo.InvariantCulture);
            selectedImagePath = product.ProductImage;
            if (product.CategoryID > 0) category.SelectedValue = product.CategoryID;
            ShowEditMode();
        }

        private void SaveProduct(object sender, EventArgs e)
        {
            decimal sellingPrice;
            decimal cost;
            int criticalLevel;
            if (!decimal.TryParse(unitPrice.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out sellingPrice) &&
                !decimal.TryParse(unitPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out sellingPrice))
            {
                MessageBox.Show(this, "Enter a valid selling price.", "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                unitPrice.Focus();
                return;
            }
            if (!decimal.TryParse(costPrice.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out cost) &&
                !decimal.TryParse(costPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out cost))
            {
                MessageBox.Show(this, "Enter a valid cost price.", "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                costPrice.Focus();
                return;
            }
            if (!int.TryParse(threshold.Text, out criticalLevel))
            {
                MessageBox.Show(this, "Enter a whole-number critical stock level.", "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                threshold.Focus();
                return;
            }
            Product product = editingProduct ?? new Product { StockQuantity = 0, IsActive = true };
            product.ProductCode = code.Text;
            product.ProductName = productName.Text;
            product.CategoryID = category.SelectedValue is int ? (int)category.SelectedValue : 0;
            product.Description = description.Text;
            product.SellingPrice = sellingPrice;
            product.CostPrice = cost;
            product.CriticalStockLevel = criticalLevel;
            product.ProductImage = selectedImagePath;
            try
            {
                productService.SaveProduct(product);
                (FindForm() as AdminMainForm)?.OpenInventory();
            }
            catch (ArgumentException exception)
            {
                MessageBox.Show(this, exception.Message, "Product details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The product could not be saved. Check for a duplicate product code and verify the database connection.\r\n\r\n" + exception.Message,
                    "Save product failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void ReturnToInventory(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventory();
        private void OpenStock(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventoryStock();
    }
}
