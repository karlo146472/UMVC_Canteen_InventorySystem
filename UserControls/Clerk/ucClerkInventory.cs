using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Clerk
{
    public partial class ucClerkInventory : UserControl
    {
        private List<ClerkInventoryItem> items;
        private bool sampleDataLoaded;

        public ucClerkInventory()
        {
            InitializeComponent();
            cmbCategoryFilter.SelectedIndex = 0;
            cmbStockLevelFilter.SelectedIndex = 0;
        }

        internal ucClerkInventory(List<ClerkInventoryItem> items) : this()
        {
            this.items = items;
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !sampleDataLoaded)
            {
                InventoryInputHint.Set(txtSearchProduct, "Search by product name or code", true);
                if (FindForm() is ClerkMainForm clerk)
                    clerk.ApplyPoppins(btnAddProduct, "Poppins Medium", FontStyle.Regular);

                LoadSampleProducts();
                sampleDataLoaded = true;
            }

            base.OnLoad(e);
        }

        internal static List<ClerkInventoryItem> CreateSampleItems()
        {
            return new List<ClerkInventoryItem>
            {
                new ClerkInventoryItem("Iced Coffee", "DRK-101", "Beverages", 45m, 25m, 36, 10),
                new ClerkInventoryItem("Sea Salt Chips", "SNK-204", "Snacks", 25m, 14m, 24, 8),
                new ClerkInventoryItem("Butter Croissant", "BKY-301", "Bakery", 35m, 20m, 12, 6),
                new ClerkInventoryItem("Fresh Milk", "ESS-412", "Essentials", 38m, 25m, 18, 6),
                new ClerkInventoryItem("Sparkling Water", "DRK-115", "Beverages", 24m, 14m, 30, 10),
                new ClerkInventoryItem("Oat Cookies", "SNK-426", "Snacks", 20m, 12m, 5, 5)
                {
                    Supplier = "Northline Foods",
                    Product = { Description = "Crunchy oat cookies in a resealable 150 g pouch." }
                }
            };
        }

        private void LoadSampleProducts()
        {
            if (items == null)
                items = CreateSampleItems();

            foreach (var item in items)
                AddProductRow(item);

            UpdateInventorySummary();
            dgvProducts.ClearSelection();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var categories = cmbCategoryFilter.Items.Cast<string>().Skip(1).ToArray();
            var suppliers = items.Select(item => item.Supplier).Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(name => name).ToArray();

            using (var dialog = new frmClerkAddProduct(categories, suppliers, code => items.Any(item =>
                string.Equals(item.Product.ProductCode, code, StringComparison.OrdinalIgnoreCase))))
            {
                if (ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) != DialogResult.OK)
                    return;

                var product = dialog.CreatedProduct;
                items.Add(product);
                int rowIndex = AddProductRow(product);
                UpdateInventorySummary();
                dgvProducts.FirstDisplayedScrollingRowIndex = rowIndex;
            }
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index)
                return;

            var row = dgvProducts.Rows[e.RowIndex];
            if (!(row.Tag is ClerkInventoryItem item))
                return;

            string[] categories = cmbCategoryFilter.Items.Cast<string>().Skip(1).ToArray();
            using (var dialog = new ClerkEditProductDialog(item, categories, code => items.Any(other =>
                other != item && string.Equals(other.Product.ProductCode, code, StringComparison.OrdinalIgnoreCase))))
            {
                if (ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) != DialogResult.OK)
                    return;

                RefreshProductRow(row, item);
                UpdateInventorySummary();
            }
        }

        private int AddProductRow(ClerkInventoryItem item)
        {
            int index = dgvProducts.Rows.Add();
            var row = dgvProducts.Rows[index];
            row.Tag = item;
            RefreshProductRow(row, item);
            return index;
        }

        // Refresh the edited row without disturbing the other products or scroll position.
        private static void RefreshProductRow(DataGridViewRow row, ClerkInventoryItem item)
        {
            var product = item.Product;
            row.SetValues(product.ProductName, product.ProductCode, item.Category, product.SellingPrice,
                product.CostPrice, product.StockQuantity, product.CriticalStockLevel, item.StockStatus);
        }

        private void UpdateInventorySummary()
        {
            lblActiveProductsValue.Text = items.Count(item => item.Product.IsActive).ToString();
            lblUnitsOnHandValue.Text = items.Sum(item => item.Product.StockQuantity).ToString();
            lblOutOfStockValue.Text = items.Count(item => item.Product.StockQuantity == 0).ToString();
            lblCriticalStockValue.Text = items.Count(item =>
                item.Product.StockQuantity <= item.Product.CriticalStockLevel).ToString();
        }

        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colStatus.Index)
                ClerkGridBadges.Format(e);
        }

        private void dgvProducts_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == colStatus.Index)
                ClerkGridBadges.Paint(dgvProducts, e);
        }

        private void lblActiveProductsTitle_Click(object sender, EventArgs e)
        {

        }
    }

    // Category and supplier names belong to the temporary Clerk inventory.
    internal sealed class ClerkInventoryItem
    {
        internal Product Product { get; }
        internal string Category { get; set; }
        internal string Supplier { get; set; }

        internal ClerkInventoryItem(string name, string code, string category,
            decimal sellingPrice, decimal costPrice, int quantity, int criticalStock)
        {
            Product = new Product
            {
                ProductName = name,
                ProductCode = code,
                SellingPrice = sellingPrice,
                CostPrice = costPrice,
                StockQuantity = quantity,
                IsActive = true,
                CriticalStockLevel = criticalStock
            };
            Category = category;
        }

        internal string StockStatus
        {
            get
            {
                if (Product.StockQuantity == 0)
                    return "Out of stock";

                return Product.StockQuantity <= Product.CriticalStockLevel ? "Low stock" : "In stock";
            }
        }
    }
}
