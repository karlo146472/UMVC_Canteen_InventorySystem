using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls
{
    public partial class ucInventory : UserControl
    {
        private readonly List<InventoryProduct> sampleProducts = CreateSampleProducts();
        private RoundedCorners roundedCorners;

        public ucInventory()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            roundedCorners = new RoundedCorners(components);
            roundedCorners.SetCornerRadius(activeCard, 14);
            roundedCorners.SetCornerRadius(unitsCard, 14);
            roundedCorners.SetCornerRadius(criticalCard, 14);
            roundedCorners.SetCornerRadius(emptyCard, 14);
            roundedCorners.SetCornerRadius(alertBanner, 12);
            roundedCorners.SetCornerRadius(categoryBox, 8);
            roundedCorners.SetCornerRadius(stockBox, 8);
            roundedCorners.SetCornerRadius(productsFrame, 13);

            PosSearchStyle.Apply(searchBox, search, roundedCorners, "Search by product name or code");
            categoryFilter.Items.AddRange(new object[] { "All categories", "Beverages", "Snacks", "Bakery", "Essentials" });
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
            activeValue.Text = sampleProducts.Count.ToString();
            activeDetail.Text = "Across " + sampleProducts.Select(product => product.Category).Distinct().Count() + " categories";
            unitsValue.Text = sampleProducts.Sum(product => product.OnHand).ToString();
            criticalValue.Text = sampleProducts.Count(product => product.OnHand <= product.CriticalLevel).ToString();
            emptyValue.Text = sampleProducts.Count(product => product.OnHand <= 0).ToString();

            InventoryProduct criticalProduct = sampleProducts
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
        }

        private void RefreshProducts()
        {
            if (products.IsDisposed) return;

            string query = search.Text.Trim();
            string selectedCategory = categoryFilter.SelectedItem as string;
            string selectedStock = stockFilter.SelectedItem as string;
            var filtered = sampleProducts.Where(product =>
                (string.IsNullOrEmpty(selectedCategory) || selectedCategory == "All categories" || product.Category == selectedCategory) &&
                (string.IsNullOrEmpty(selectedStock) || selectedStock == "All stock levels" || product.StockStatus == selectedStock) &&
                (query.Length == 0 || product.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 product.Code.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();

            products.Rows.Clear();
            foreach (InventoryProduct product in filtered)
            {
                int rowIndex = products.Rows.Add(product.Name, product.Code, product.Category,
                    product.UnitPrice.ToString("C2", CultureInfo.GetCultureInfo("en-US")),
                    product.CostPrice.ToString("C2", CultureInfo.GetCultureInfo("en-US")),
                    product.OnHand.ToString(), product.CriticalLevel.ToString(), product.StockStatus);
                DataGridViewRow row = products.Rows[rowIndex];
                row.Tag = product;
                row.Cells[0].Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                row.Cells[7].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                row.Cells[7].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                if (product.StockStatus == "Low stock")
                {
                    row.Cells[7].Style.BackColor = Color.FromArgb(255, 244, 206);
                    row.Cells[7].Style.ForeColor = Color.FromArgb(156, 69, 28);
                }
                else if (product.StockStatus == "Out of stock")
                {
                    row.Cells[7].Style.BackColor = Color.FromArgb(250, 229, 226);
                    row.Cells[7].Style.ForeColor = Color.FromArgb(149, 52, 43);
                }
                else
                {
                    row.Cells[7].Style.BackColor = Color.FromArgb(232, 243, 235);
                    row.Cells[7].Style.ForeColor = Color.FromArgb(43, 107, 80);
                }
            }
        }

        private static List<InventoryProduct> CreateSampleProducts()
        {
            return new List<InventoryProduct>
            {
                new InventoryProduct("Iced Coffee", "DRK-101", "Beverages", 4.50m, 2.10m, 36, 10, "Northline Foods"),
                new InventoryProduct("Sea Salt Chips", "SNK-204", "Snacks", 6.75m, 3.20m, 24, 8, "Northline Foods"),
                new InventoryProduct("Butter Croissant", "BKY-301", "Bakery", 3.25m, 1.40m, 12, 6, "Daily Bakehouse"),
                new InventoryProduct("Fresh Milk", "ESS-412", "Essentials", 3.80m, 2.05m, 18, 6, "Northline Foods"),
                new InventoryProduct("Sparkling Water", "DRK-115", "Beverages", 2.40m, 0.90m, 30, 10, "Northline Foods"),
                new InventoryProduct("Oat Cookies", "SNK-426", "Snacks", 4.20m, 2.10m, 5, 5, "Northline Foods")
            };
        }

        private sealed class InventoryProduct
        {
            public InventoryProduct(string name, string code, string category, decimal unitPrice,
                decimal costPrice, int onHand, int criticalLevel, string supplier)
            {
                Name = name;
                Code = code;
                Category = category;
                UnitPrice = unitPrice;
                CostPrice = costPrice;
                OnHand = onHand;
                CriticalLevel = criticalLevel;
                Supplier = supplier;
                StockStatus = onHand <= 0 ? "Out of stock" : onHand <= criticalLevel ? "Low stock" : "In stock";
            }

            public string Name { get; private set; }
            public string Code { get; private set; }
            public string Category { get; private set; }
            public decimal UnitPrice { get; private set; }
            public decimal CostPrice { get; private set; }
            public int OnHand { get; private set; }
            public int CriticalLevel { get; private set; }
            public string Supplier { get; private set; }
            public string StockStatus { get; private set; }
        }
    }
}
