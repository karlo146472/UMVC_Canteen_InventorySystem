using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using System.Linq;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Clerk
{
    public partial class ucClerkInventory : UserControl
    {
        private List<ClerkInventoryItem> items;
        private bool dataLoaded;

        public ucClerkInventory()
        {
            InitializeComponent();
            ProductCatalogStyle.Apply(dgvProducts, pnlProductTable, colProductName, colCategory, colSellingPrice, colStockQuantity);
            cmbCategoryFilter.SelectedIndex = 0;
            cmbStockLevelFilter.SelectedIndex = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !dataLoaded)
            {
                InventoryInputHint.Set(txtSearchProduct, "Search by name, SKU, or barcode", true);
                if (FindForm() is ClerkMainForm clerk)
                    clerk.ApplyPoppins(btnAddProduct, "Poppins Medium", FontStyle.Regular);

                LoadProducts();
                dataLoaded = true;
                txtSearchProduct.TextChanged += (sender, args) => RenderRows();
                cmbCategoryFilter.SelectedIndexChanged += (sender, args) => RenderRows();
                cmbStockLevelFilter.SelectedIndexChanged += (sender, args) => RenderRows();
            }

            base.OnLoad(e);
        }

        internal static List<ClerkInventoryItem> LoadItems() =>
            CanteenStore.Catalog.GetProducts().Select(product => new ClerkInventoryItem(product)).ToList();

        private void LoadProducts()
        {
            if (items == null) items = LoadItems();
            dgvProducts.Rows.Clear();
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add("All categories");
            cmbCategoryFilter.Items.AddRange(CanteenStore.Catalog.GetCategories().Select(c => c.CategoryName).Cast<object>().ToArray());
            cmbCategoryFilter.SelectedIndex = 0;

            RenderRows();

            UpdateInventorySummary();
            dgvProducts.ClearSelection();
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var suppliers = CanteenStore.Suppliers().Rows.Cast<System.Data.DataRow>()
                .Select(row => new KeyValuePair<int, string>((int)row["SupplierID"], (string)row["SupplierName"]));
            using (var dialog = new frmClerkAddProduct(CanteenStore.Catalog.GetCategories(), suppliers))
            {
                if (ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) != DialogResult.OK)
                    return;

                SaveItem(dialog.CreatedProduct, generateCode: true, supplierId: dialog.SelectedSupplierId);
            }
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAction.Index)
                return;

            var row = dgvProducts.Rows[e.RowIndex];
            if (!(row.Tag is ClerkInventoryItem item))
                return;

            var categories = CanteenStore.Catalog.GetCategories();
            using (var dialog = new ClerkEditProductDialog(item, categories, code => items.Any(other =>
                other != item && string.Equals(other.Product.ProductCode, code, StringComparison.OrdinalIgnoreCase))))
            {
                if (ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) != DialogResult.OK)
                    return;

                SaveItem(item, generateCode: dialog.GenerateProductCode, supplierId: dialog.SelectedSupplierId,
                    updatedThreshold: dialog.UpdatedCriticalStockLevel);
            }
        }

        private void SaveItem(ClerkInventoryItem item, bool generateCode = false, int? supplierId = null,
            int? updatedThreshold = null)
        {
            try
            {
                CanteenStore.SaveProduct(item.Product, supplierId, generateCode, updatedThreshold);
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Save product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            var current = LoadItems();
            items.Clear();
            items.AddRange(current);
            LoadProducts();
        }

        private void RenderRows()
        {
            dgvProducts.Rows.Clear();
            string query = txtSearchProduct.Text.Trim();
            foreach (var item in items)
            {
                if (cmbCategoryFilter.SelectedIndex > 0 && cmbCategoryFilter.Text != item.Category) continue;
                if (cmbStockLevelFilter.SelectedIndex > 0 && !string.Equals(cmbStockLevelFilter.Text, item.StockStatus,
                    StringComparison.OrdinalIgnoreCase)) continue;
                if (!BarcodeHelper.MatchesSearch(item.Product, query)) continue;
                AddProductRow(item);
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
            row.SetValues(product.ProductName, product.ProductCode, product.Barcode, item.Category, product.SupplierName ?? "Unassigned", product.SellingPrice,
                product.CostPrice, ProductUnits.FormatQuantity(product.StockQuantity, product.UnitOfMeasurement), product.CriticalStockLevel, item.StockStatus);
            row.Cells["colSupplier"].ToolTipText = product.SupplierName;
        }

        private void UpdateInventorySummary()
        {
            lblActiveProductsValue.Text = items.Count(item => item.Product.IsActive).ToString();
            lblUnitsOnHandValue.Text = items.Sum(item => item.Product.StockQuantity).ToString();
            lblOutOfStockValue.Text = items.Count(item => item.Product.StockQuantity == 0).ToString();
            lblCriticalStockValue.Text = items.Count(item =>
                item.StockStatus == "Low stock").ToString();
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

    internal sealed class ClerkInventoryItem
    {
        internal Product Product { get; }
        internal string Category { get; set; }

        internal ClerkInventoryItem(Product product)
        {
            Product = product;
            Category = product.CategoryName;
        }

        internal ClerkInventoryItem(string name, string code, string category,
            decimal sellingPrice, decimal costPrice, int quantity)
        {
            Product = new Product
            {
                ProductName = name,
                ProductCode = code,
                SellingPrice = sellingPrice,
                CostPrice = costPrice,
                StockQuantity = quantity,
                IsActive = true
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
