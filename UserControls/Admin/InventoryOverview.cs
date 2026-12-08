using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Interfaces;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Services;
using UMVC_Canteen_InventorySystem.Setup;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class InventoryOverview : UserControl
    {
        private readonly IProductService productService;
        private readonly IDatabaseConnection database;
        private IList<Product> loadedProducts = new List<Product>();
        private bool responsiveLayoutEnabled;
        private bool compactMetrics;

        public InventoryOverview() : this(CreateDatabase(), CreateProductService()) { }

        public InventoryOverview(IDatabaseConnection database, IProductService productService)
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            Resize += (sender, args) => { if (responsiveLayoutEnabled) ApplyMetricsLayout(); };
            Load += (sender, args) => { responsiveLayoutEnabled = true; ApplyMetricsLayout(); };
            this.database = database ?? throw new ArgumentNullException(nameof(database));
            this.productService = productService ?? throw new ArgumentNullException(nameof(productService));
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            InventoryInputHint.Set(search, "Search by product name or code");
            categoryFilter.Items.Add("All categories");
            categoryFilter.SelectedIndex = 0;
            stockFilter.Items.AddRange(new object[] { "All stock levels", "In stock", "Low stock", "Out of stock" });
            stockFilter.SelectedIndex = 0;
            search.TextChanged += (sender, args) => RefreshProductGrid();
            categoryFilter.SelectedIndexChanged += (sender, args) => RefreshProductGrid();
            stockFilter.SelectedIndexChanged += (sender, args) => RefreshProductGrid();

            try
            {
                new ProductCatalogInitializer(database).EnsureReady();
                foreach (ProductCategory category in productService.GetCategories()) categoryFilter.Items.Add(category.CategoryName);
                LoadProducts();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, "The product catalog could not be loaded. Check the MySQL connection and catalog schema.\r\n\r\n" + exception.Message,
                    "Product catalog unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyMetricsLayout()
        {
            bool useCompactMetrics = metrics.ClientSize.Width < 1000;
            if (compactMetrics != useCompactMetrics)
            {
                metrics.SuspendLayout();
                metrics.Controls.Remove(activeCard);
                metrics.Controls.Remove(unitsCard);
                metrics.Controls.Remove(criticalCard);
                metrics.Controls.Remove(emptyCard);
                metrics.ColumnStyles.Clear();
                metrics.RowStyles.Clear();

                if (useCompactMetrics)
                {
                    metrics.ColumnCount = 2;
                    metrics.RowCount = 2;
                    metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                    metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
                    metrics.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
                    metrics.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
                    activeCard.Margin = new Padding(0, 0, 7, 5);
                    unitsCard.Margin = new Padding(7, 0, 0, 5);
                    criticalCard.Margin = new Padding(0, 5, 7, 0);
                    emptyCard.Margin = new Padding(7, 5, 0, 0);
                    metrics.Controls.Add(activeCard, 0, 0);
                    metrics.Controls.Add(unitsCard, 1, 0);
                    metrics.Controls.Add(criticalCard, 0, 1);
                    metrics.Controls.Add(emptyCard, 1, 1);
                    metrics.Height = 196;
                }
                else
                {
                    metrics.ColumnCount = 4;
                    metrics.RowCount = 1;
                    metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                    metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                    metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                    metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                    metrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                    activeCard.Margin = new Padding(0, 0, 7, 0);
                    unitsCard.Margin = new Padding(7, 0, 7, 0);
                    criticalCard.Margin = new Padding(7, 0, 7, 0);
                    emptyCard.Margin = new Padding(7, 0, 0, 0);
                    metrics.Controls.Add(activeCard, 0, 0);
                    metrics.Controls.Add(unitsCard, 1, 0);
                    metrics.Controls.Add(criticalCard, 2, 0);
                    metrics.Controls.Add(emptyCard, 3, 0);
                    metrics.Height = 92;
                }

                compactMetrics = useCompactMetrics;
                metrics.ResumeLayout(true);
            }

            int verticalShift = useCompactMetrics ? 104 : 0;
            searchField.Top = 297 + verticalShift;
            categoryFilterHolder.Top = 297 + verticalShift;
            stockFilterHolder.Top = 297 + verticalShift;
            productsFrame.Top = 359 + verticalShift;
            editProduct.Top = 700 + verticalShift;
            stockOperations.Top = 700 + verticalShift;
            AutoScrollMinSize = new System.Drawing.Size(Math.Max(755, productsFrame.Right + 28),
                Math.Max(765, Math.Max(productsFrame.Bottom, editProduct.Bottom) + 50));
        }

        private static IDatabaseConnection CreateDatabase() => new global::UMVC_Canteen_InventorySystem.Database();

        private static IProductService CreateProductService()
        {
            IDatabaseConnection connection = CreateDatabase();
            return new ProductService(new ProductRepository(connection), new CategoryRepository(connection));
        }

        private void LoadProducts()
        {
            loadedProducts = productService.GetProducts();
            RefreshProductGrid();
        }

        private void RefreshProductGrid()
        {
            if (products == null || products.IsDisposed) return;
            IEnumerable<Product> filtered = loadedProducts;
            string query = search.Text.Trim();
            if (query.Length > 0 && !string.Equals(query, "Search by product name or code", StringComparison.OrdinalIgnoreCase))
                filtered = filtered.Where(product => Contains(product.ProductName, query) || Contains(product.ProductCode, query));

            string categoryName = categoryFilter.SelectedItem as string;
            if (!string.IsNullOrEmpty(categoryName) && categoryName != "All categories")
                filtered = filtered.Where(product => product.CategoryName == categoryName);

            string statusFilter = stockFilter.SelectedItem as string;
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All stock levels")
                filtered = filtered.Where(product => string.Equals(productService.GetStockStatus(product), statusFilter, StringComparison.OrdinalIgnoreCase));

            var rows = filtered.ToList();
            products.Rows.Clear();
            foreach (Product product in rows)
            {
                int rowIndex = products.Rows.Add(product.ProductName, product.ProductCode, product.CategoryName,
                    product.SellingPrice.ToString("C2", CultureInfo.GetCultureInfo("en-US")),
                    product.CostPrice.ToString("C2", CultureInfo.GetCultureInfo("en-US")),
                    product.StockQuantity, product.CriticalStockLevel, productService.GetStockStatus(product), "Adjust stock");
                DataGridViewRow row = products.Rows[rowIndex];
                row.Tag = product;
                row.Cells[0].Style.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
                row.Cells[7].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                row.Cells[7].Style.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
                string status = productService.GetStockStatus(product);
                if (status == "In stock")
                {
                    row.Cells[7].Style.BackColor = System.Drawing.Color.FromArgb(232, 243, 235);
                    row.Cells[7].Style.ForeColor = System.Drawing.Color.FromArgb(43, 107, 80);
                }
                else if (status == "Low stock")
                {
                    row.Cells[7].Style.BackColor = System.Drawing.Color.FromArgb(255, 244, 206);
                    row.Cells[7].Style.ForeColor = System.Drawing.Color.FromArgb(156, 69, 28);
                }
                else
                {
                    row.Cells[7].Style.BackColor = System.Drawing.Color.FromArgb(250, 233, 230);
                    row.Cells[7].Style.ForeColor = System.Drawing.Color.FromArgb(149, 52, 43);
                }
            }

            activeValue.Text = loadedProducts.Count.ToString();
            unitsValue.Text = loadedProducts.Sum(product => product.StockQuantity).ToString();
            criticalValue.Text = loadedProducts.Count(product => product.StockQuantity <= product.CriticalStockLevel && product.StockQuantity > 0).ToString();
            emptyValue.Text = loadedProducts.Count(product => product.StockQuantity <= 0).ToString();
            activeTitle.Text = "Active products";
            unitsTitle.Text = "Units on hand";
            criticalTitle.Text = "At or below critical";
            emptyTitle.Text = "Out of stock";
        }

        private static bool Contains(string value, string query) =>
            !string.IsNullOrEmpty(value) && value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;

        private void OpenAdd(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventoryEditor(null, database, productService);

        private void OpenEdit(object sender, EventArgs e)
        {
            Product product = products.SelectedRows.Count > 0 ? products.SelectedRows[0].Tag as Product : null;
            if (product == null)
            {
                MessageBox.Show(this, "Select a product to edit.", "Product", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            (FindForm() as AdminMainForm)?.OpenInventoryEditor(product, database, productService);
        }

        private void OpenStock(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventoryStock();
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(addProduct, 9);
            roundedCorners.SetCornerRadius(activeCard, 14);
            roundedCorners.SetCornerRadius(unitsCard, 14);
            roundedCorners.SetCornerRadius(criticalCard, 14);
            roundedCorners.SetCornerRadius(emptyCard, 14);
            roundedCorners.SetCornerRadius(searchBox, 8);
            roundedCorners.SetCornerRadius(categoryFilterBox, 8);
            roundedCorners.SetCornerRadius(stockFilterBox, 8);
            roundedCorners.SetCornerRadius(productsFrame, 13);
            roundedCorners.SetCornerRadius(editProduct, 9);
            roundedCorners.SetCornerRadius(stockOperations, 9);
        }
    }
}
