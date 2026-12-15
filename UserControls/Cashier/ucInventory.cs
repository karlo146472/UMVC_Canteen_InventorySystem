using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls
{
    public partial class ucInventory : UserControl, IPageLoading
    {
        private readonly List<InventoryProduct> catalog = new List<InventoryProduct>();
        private RoundedCorners roundedCorners;

        public ucInventory()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            ProductCatalogStyle.Apply(products, productsFrame, productsProduct, productsCategory, productsUnitPrice, productsOnHand);

            roundedCorners = new RoundedCorners(components);
            roundedCorners.SetCornerRadius(activeCard, 14);
            roundedCorners.SetCornerRadius(unitsCard, 14);
            roundedCorners.SetCornerRadius(criticalCard, 14);
            roundedCorners.SetCornerRadius(emptyCard, 14);
            roundedCorners.SetCornerRadius(alertBanner, 12);
            roundedCorners.SetCornerRadius(categoryBox, 8);
            roundedCorners.SetCornerRadius(stockBox, 8);
            roundedCorners.SetCornerRadius(productsFrame, 13);

            PosSearchStyle.Apply(searchBox, search, roundedCorners, "Search by name, SKU, or barcode");
        }

        async Task IPageLoading.LoadPageAsync()
        {
            var data = await Task.Run(() => (Products: CanteenStore.Catalog.GetProducts(), Categories: CanteenStore.Catalog.GetCategories()));
            if (IsDisposed) return;
            catalog.AddRange(data.Products.Select(p => new InventoryProduct(p.ProductName, p.ProductCode, p.Barcode,
                p.CategoryName, p.SellingPrice, p.CostPrice, p.StockQuantity, p.CriticalStockLevel, "", p.UnitOfMeasurement)));
            categoryFilter.Items.Add("All categories");
            categoryFilter.Items.AddRange(data.Categories.Select(c => c.CategoryName).Cast<object>().ToArray());
            categoryFilter.SelectedIndex = 0;
            stockFilter.Items.AddRange(new object[] { "All stock levels", "In stock", "Low stock", "Out of stock" });
            stockFilter.SelectedIndex = 0;
            UpdateOverviewStats();
            search.TextChanged += (sender, args) => RefreshProducts();
            categoryFilter.SelectedIndexChanged += (sender, args) => RefreshProducts();
            stockFilter.SelectedIndexChanged += (sender, args) => RefreshProducts();
            RefreshProducts();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.F2)
                return base.ProcessCmdKey(ref msg, keyData);

            search.Focus();
            search.SelectAll();
            return true;
        }

        private void UpdateOverviewStats()
        {
            activeValue.Text = catalog.Count.ToString();
            activeDetail.Text = "Across " + catalog.Select(product => product.Category).Distinct().Count() + " categories";
            unitsValue.Text = catalog.Sum(product => product.OnHand).ToString();
            criticalValue.Text = catalog.Count(product => product.StockStatus == "Low stock").ToString();
            emptyValue.Text = catalog.Count(product => product.OnHand <= 0).ToString();

            InventoryProduct criticalProduct = catalog
                .Where(product => product.OnHand > 0 && product.OnHand <= product.CriticalLevel)
                .OrderBy(product => product.OnHand)
                .FirstOrDefault();
            alertBanner.Visible = criticalProduct != null;
            if (criticalProduct != null)
            {
                alertTitle.Text = criticalProduct.Name + " reached the critical stock level";
                alertDetail.Text = criticalProduct.OnHand + " units on hand  ·  threshold " +
                    criticalProduct.CriticalLevel + "  ·  " + criticalProduct.Supplier;
            }
            else
            {
                int removedHeight = searchBox.Top - alertBanner.Top;
                searchBox.Top -= removedHeight;
                categoryBox.Top -= removedHeight;
                stockBox.Top -= removedHeight;
                productsFrame.SetBounds(productsFrame.Left, productsFrame.Top - removedHeight,
                    productsFrame.Width, productsFrame.Height + removedHeight);
                AutoScrollMinSize = new Size(AutoScrollMinSize.Width, AutoScrollMinSize.Height - removedHeight);
            }
        }

        private void RefreshProducts()
        {
            if (products.IsDisposed) return;

            string query = search.Text.Trim();
            string selectedCategory = categoryFilter.SelectedItem as string;
            string selectedStock = stockFilter.SelectedItem as string;
            var filtered = catalog.Where(product =>
                (string.IsNullOrEmpty(selectedCategory) || selectedCategory == "All categories" || product.Category == selectedCategory) &&
                (string.IsNullOrEmpty(selectedStock) || selectedStock == "All stock levels" || product.StockStatus == selectedStock) &&
                (query.Length == 0 || product.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 product.Code.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 (product.Barcode ?? string.Empty).IndexOf(query, StringComparison.Ordinal) >= 0)).ToList();

            products.Rows.Clear();
            foreach (InventoryProduct product in filtered)
            {
                int rowIndex = products.Rows.Add(product.Name, product.Code, product.Barcode, product.Category,
                    product.UnitPrice.ToString("C2", Peso.Culture),
                    product.CostPrice.ToString("C2", Peso.Culture),
                    ProductUnits.FormatQuantity(product.OnHand, product.UnitOfMeasurement), product.CriticalLevel.ToString(), product.StockStatus);
                DataGridViewRow row = products.Rows[rowIndex];
                row.Tag = product;
                row.Cells[productsStatus.Index].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                row.Cells[productsStatus.Index].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                if (product.StockStatus == "Low stock")
                {
                    row.Cells[productsStatus.Index].Style.BackColor = Color.FromArgb(255, 244, 206);
                    row.Cells[productsStatus.Index].Style.ForeColor = Color.FromArgb(156, 69, 28);
                }
                else if (product.StockStatus == "Out of stock")
                {
                    row.Cells[productsStatus.Index].Style.BackColor = Color.FromArgb(250, 229, 226);
                    row.Cells[productsStatus.Index].Style.ForeColor = Color.FromArgb(149, 52, 43);
                }
                else
                {
                    row.Cells[productsStatus.Index].Style.BackColor = Color.FromArgb(232, 243, 235);
                    row.Cells[productsStatus.Index].Style.ForeColor = Color.FromArgb(43, 107, 80);
                }
                row.Cells[productsStatus.Index].Style.SelectionForeColor = row.Cells[productsStatus.Index].Style.ForeColor;
            }
        }

        private sealed class InventoryProduct
        {
            public InventoryProduct(string name, string code, string barcode, string category, decimal unitPrice,
                decimal costPrice, int onHand, int criticalLevel, string supplier, string unitOfMeasurement)
            {
                Name = name;
                Code = code;
                Barcode = barcode;
                Category = category;
                UnitPrice = unitPrice;
                CostPrice = costPrice;
                OnHand = onHand;
                CriticalLevel = criticalLevel;
                Supplier = supplier;
                UnitOfMeasurement = unitOfMeasurement;
                StockStatus = onHand <= 0 ? "Out of stock" : onHand <= criticalLevel ? "Low stock" : "In stock";
            }

            public string Name { get; private set; }
            public string Code { get; private set; }
            public string Barcode { get; }
            public string Category { get; private set; }
            public decimal UnitPrice { get; private set; }
            public decimal CostPrice { get; private set; }
            public int OnHand { get; private set; }
            public int CriticalLevel { get; private set; }
            public string Supplier { get; private set; }
            public string UnitOfMeasurement { get; }
            public string StockStatus { get; private set; }
        }
    }
}
