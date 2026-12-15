using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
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
    public partial class InventoryOverview : UserControl, IPageLoading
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
            ProductCatalogStyle.Apply(products, productsFrame, productsProduct, productsCategory, productsUnitprice, productsOnhand);
            ApplyCornerRadiusSettings();
            viewport.SizeChanged += (sender, args) =>
            {
                if (responsiveLayoutEnabled && viewport.IsHandleCreated)
                    viewport.BeginInvoke((MethodInvoker)ApplyOverviewLayout);
            };
            Load += (sender, args) => { responsiveLayoutEnabled = true; ApplyOverviewLayout(); };
            this.database = database ?? throw new ArgumentNullException(nameof(database));
            this.productService = productService ?? throw new ArgumentNullException(nameof(productService));
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            InventoryInputHint.Set(search, "Search by name, SKU, or barcode");
            categoryFilter.Items.Add("All categories");
            categoryFilter.SelectedIndex = 0;
            stockFilter.Items.AddRange(new object[] { "All stock levels", "In stock", "Low stock", "Out of stock" });
            stockFilter.SelectedIndex = 0;
            search.TextChanged += (sender, args) => RefreshProductGrid();
            categoryFilter.SelectedIndexChanged += (sender, args) => RefreshProductGrid();
            stockFilter.SelectedIndexChanged += (sender, args) => RefreshProductGrid();

        }

        async Task IPageLoading.LoadPageAsync()
        {
            var data = await Task.Run(() =>
            {
                new ProductCatalogInitializer(database).EnsureReady();
                return (Categories: productService.GetCategories(), Products: productService.GetProducts());
            });
            if (IsDisposed) return;
            foreach (ProductCategory category in data.Categories) categoryFilter.Items.Add(category.CategoryName);
            loadedProducts = data.Products;
            RefreshProductGrid();
        }

        private void ApplyOverviewLayout()
        {
            bool useCompactMetrics = viewport.Width < LogicalToDeviceUnits(1056);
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
                    int columnGap = LogicalToDeviceUnits(7);
                    int rowGap = LogicalToDeviceUnits(5);
                    activeCard.Margin = new Padding(0, 0, columnGap, rowGap);
                    unitsCard.Margin = new Padding(columnGap, 0, 0, rowGap);
                    criticalCard.Margin = new Padding(0, rowGap, columnGap, 0);
                    emptyCard.Margin = new Padding(columnGap, rowGap, 0, 0);
                    metrics.Controls.Add(activeCard, 0, 0);
                    metrics.Controls.Add(unitsCard, 1, 0);
                    metrics.Controls.Add(criticalCard, 0, 1);
                    metrics.Controls.Add(emptyCard, 1, 1);
                    metrics.Height = LogicalToDeviceUnits(196);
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
                    int columnGap = LogicalToDeviceUnits(7);
                    activeCard.Margin = new Padding(0, 0, columnGap, 0);
                    unitsCard.Margin = new Padding(columnGap, 0, columnGap, 0);
                    criticalCard.Margin = new Padding(columnGap, 0, columnGap, 0);
                    emptyCard.Margin = new Padding(columnGap, 0, 0, 0);
                    metrics.Controls.Add(activeCard, 0, 0);
                    metrics.Controls.Add(unitsCard, 1, 0);
                    metrics.Controls.Add(criticalCard, 2, 0);
                    metrics.Controls.Add(emptyCard, 3, 0);
                    metrics.Height = LogicalToDeviceUnits(92);
                }

                compactMetrics = useCompactMetrics;
                metrics.ResumeLayout(true);
            }

            int gap = LogicalToDeviceUnits(18);
            int titleWidth = Math.Max(TextRenderer.MeasureText(heading.Text, heading.Font).Width,
                TextRenderer.MeasureText(subtitle.Text, subtitle.Font).Width);
            bool actionsBelowTitle = viewport.Width - SystemInformation.VerticalScrollBarWidth
                < titleWidth + actions.Width + heading.Left * 2 + gap;
            actions.Top = actionsBelowTitle ? subtitle.Bottom + LogicalToDeviceUnits(10) : heading.Top + LogicalToDeviceUnits(14);
            metrics.Top = actionsBelowTitle ? actions.Bottom + gap : subtitle.Bottom + LogicalToDeviceUnits(9);
            int filtersTop = metrics.Bottom + gap;
            int tableTop = filtersTop + searchField.Height + gap;
            int minimumWidth = LogicalToDeviceUnits(755);
            int minimumHeight = tableTop + LogicalToDeviceUnits(240) + gap;
            int availableWidth = viewport.Width;
            if (minimumHeight > viewport.Height ||
                (viewport.Width < minimumWidth && minimumHeight > viewport.Height - SystemInformation.HorizontalScrollBarHeight))
                availableWidth -= SystemInformation.VerticalScrollBarWidth;
            int availableHeight = viewport.Height;
            if (availableWidth < minimumWidth)
                availableHeight -= SystemInformation.HorizontalScrollBarHeight;

            searchField.Top = categoryFilterHolder.Top = stockFilterHolder.Top = filtersTop;
            productsFrame.Top = tableTop;
            int surfaceHeight = Math.Max(minimumHeight, availableHeight);
            surface.Size = new System.Drawing.Size(Math.Max(minimumWidth, availableWidth), surfaceHeight);
            productsFrame.Height = surfaceHeight - tableTop - gap;
            actions.Left = Math.Max(heading.Left, availableWidth - heading.Left - actions.Width);
            int titleRight = actionsBelowTitle ? surface.Width - heading.Left : actions.Left - gap;
            heading.Width = subtitle.Width = titleRight - heading.Left;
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
                filtered = filtered.Where(product => BarcodeHelper.MatchesSearch(product, query));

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
                int rowIndex = products.Rows.Add(product.ProductName, product.ProductCode, product.Barcode, product.CategoryName,
                    product.SupplierName ?? "Unassigned",
                    product.SellingPrice.ToString("C2", Peso.Culture),
                    product.CostPrice.ToString("C2", Peso.Culture),
                    ProductUnits.FormatQuantity(product.StockQuantity, product.UnitOfMeasurement), product.CriticalStockLevel, productService.GetStockStatus(product), "Adjust stock");
                DataGridViewRow row = products.Rows[rowIndex];
                row.Tag = product;
                row.Cells[productsSupplier.Index].ToolTipText = product.SupplierName;
                row.Cells[productsStatus.Index].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                row.Cells[productsStatus.Index].Style.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
                string status = productService.GetStockStatus(product);
                if (status == "In stock")
                {
                    row.Cells[productsStatus.Index].Style.BackColor = System.Drawing.Color.FromArgb(232, 243, 235);
                    row.Cells[productsStatus.Index].Style.ForeColor = System.Drawing.Color.FromArgb(43, 107, 80);
                }
                else if (status == "Low stock")
                {
                    row.Cells[productsStatus.Index].Style.BackColor = System.Drawing.Color.FromArgb(255, 244, 206);
                    row.Cells[productsStatus.Index].Style.ForeColor = System.Drawing.Color.FromArgb(156, 69, 28);
                }
                else
                {
                    row.Cells[productsStatus.Index].Style.BackColor = System.Drawing.Color.FromArgb(250, 233, 230);
                    row.Cells[productsStatus.Index].Style.ForeColor = System.Drawing.Color.FromArgb(149, 52, 43);
                }
                row.Cells[productsStatus.Index].Style.SelectionForeColor = row.Cells[productsStatus.Index].Style.ForeColor;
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

        private void OpenAdd(object sender, EventArgs e)
        {
            Form owner = FindForm();
            if (owner != null && InventoryProductEditor.ShowAddModal(owner, "Back to Inventory"))
                LoadProducts();
        }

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
            roundedCorners.SetCardBorder(activeCard, 14);
            roundedCorners.SetCardBorder(unitsCard, 14);
            roundedCorners.SetCardBorder(criticalCard, 14);
            roundedCorners.SetCardBorder(emptyCard, 14);
            roundedCorners.SetCardBorder(searchBox, 8);
            roundedCorners.SetCardBorder(categoryFilterBox, 8);
            roundedCorners.SetCardBorder(stockFilterBox, 8);
            roundedCorners.SetCardBorder(productsFrame, 13);
            roundedCorners.SetCornerRadius(editProduct, 9);
            roundedCorners.SetCornerRadius(stockOperations, 9);
        }
    }
}
