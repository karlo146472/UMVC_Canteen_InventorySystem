using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Clerk
{
    public partial class ucClerkStockLevels : UserControl
    {
        private List<ClerkInventoryItem> products;
        private bool dataLoaded;
        private int headingRowHeight;
        private int actionTop;

        public ucClerkStockLevels()
        {
            InitializeComponent();
            cmbCategoryFilter.SelectedIndex = 0;
            cmbStockLevelFilter.SelectedIndex = 0;
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !dataLoaded)
            {
                InventoryInputHint.Set(txtSearchProduct, "Search by name, SKU, or barcode", true);
                ApplyPageFonts();
                headingRowHeight = (int)tlpSections.RowStyles[0].Height;
                actionTop = flpStockActions.Top;
                pnlPageHeading.SizeChanged += QueueHeadingResize;
                ResizeHeading();
                cmbCategoryFilter.Items.Clear();
                cmbCategoryFilter.Items.Add("All categories");
                cmbCategoryFilter.Items.AddRange(CanteenStore.Catalog.GetCategories().Select(c => c.CategoryName).Cast<object>().ToArray());
                cmbCategoryFilter.SelectedIndex = 0;
                LoadStockLevels();
                cmbCategoryFilter.SelectedIndexChanged += (sender, args) => LoadStockLevels();
                cmbStockLevelFilter.SelectedIndexChanged += (sender, args) => LoadStockLevels();
                txtSearchProduct.TextChanged += (sender, args) => LoadStockLevels();
                LoadStockMovements();
                dataLoaded = true;
            }

            base.OnLoad(e);
        }

        private void QueueHeadingResize(object sender, EventArgs e)
        {
            // Reflow after the table finishes its current layout pass.
            if (IsHandleCreated && !IsDisposed && !Disposing)
                BeginInvoke((MethodInvoker)ResizeHeading);
        }

        // Give actions their own line when the title and buttons cannot fit side by side.
        private void ResizeHeading()
        {
            if (IsDisposed || Disposing)
                return;

            int gap = (int)Math.Round(8 * DeviceDpi / 96f);
            lblPageDescription.MaximumSize = new System.Drawing.Size(pnlPageHeading.ClientSize.Width, 0);
            bool stackActions = lblPageTitle.Right + gap + flpStockActions.Width > pnlPageHeading.ClientSize.Width;
            int top = stackActions ? lblPageDescription.Bottom + gap : actionTop;
            int height = Math.Max(headingRowHeight, stackActions
                ? top + flpStockActions.Height : lblPageDescription.Bottom);
            flpStockActions.Top = top;

            var row = tlpSections.RowStyles[0];
            if (row.Height == height)
                return;

            int difference = height - (int)row.Height;
            tlpSections.SuspendLayout();
            row.Height = height;
            tlpSections.Height += difference;
            tlpSections.ResumeLayout(true);
        }

        private void ApplyPageFonts()
        {
            if (!(FindForm() is ClerkMainForm clerk))
                return;

            clerk.ApplyPoppins(lblPageTitle, "Poppins", System.Drawing.FontStyle.Bold);
            clerk.ApplyPoppins(lblPageDescription, "Poppins", System.Drawing.FontStyle.Regular);
            clerk.ApplyPoppins(lblBreadcrumbHome, "Poppins", System.Drawing.FontStyle.Regular);
            clerk.ApplyPoppins(lblBreadcrumbSeparator, "Poppins", System.Drawing.FontStyle.Regular);
            foreach (Control control in new Control[] { lblRecentStockMovements, lblBreadcrumbCurrent, btnStockIn, btnStockOut })
                clerk.ApplyPoppins(control, "Poppins SemiBold", System.Drawing.FontStyle.Bold);

            foreach (Control control in new Control[]
            {
                lblActiveProductsTitle, lblUnitsOnHandTitle, lblCriticalStockTitle, lblOutOfStockTitle
            })
                clerk.ApplyPoppins(control, "Poppins Medium", System.Drawing.FontStyle.Regular);

            foreach (Control control in new Control[]
            {
                lblActiveProductsValue, lblUnitsOnHandValue, lblCriticalStockValue, lblOutOfStockValue
            })
                clerk.ApplyPoppins(control, "Poppins", System.Drawing.FontStyle.Bold);
        }

        // Read the same temporary catalog as Inventory so newly added products appear here too.
        private void LoadStockLevels()
        {
            if (products == null)
                products = ucClerkInventory.LoadItems();
            dgvStockLevels.Rows.Clear();
            foreach (var item in products)
            {
                var product = item.Product;
                string query = txtSearchProduct.Text.Trim();
                if (cmbCategoryFilter.SelectedIndex > 0 && cmbCategoryFilter.Text != item.Category) continue;
                if (cmbStockLevelFilter.SelectedIndex > 0 && !string.Equals(cmbStockLevelFilter.Text, item.StockStatus,
                    StringComparison.OrdinalIgnoreCase)) continue;
                if (!BarcodeHelper.MatchesSearch(product, query)) continue;
                int rowIndex = dgvStockLevels.Rows.Add(product.ProductName, product.ProductCode, product.Barcode, item.Category, product.SupplierName ?? "Unassigned",
                    ProductUnits.FormatQuantity(product.StockQuantity, product.UnitOfMeasurement), product.CriticalStockLevel, item.StockStatus);
                dgvStockLevels.Rows[rowIndex].Tag = item;
                dgvStockLevels.Rows[rowIndex].Cells[colSupplier.Index].ToolTipText = product.SupplierName;
            }

            lblActiveProductsValue.Text = products.Count(item => item.Product.IsActive).ToString();
            lblUnitsOnHandValue.Text = products.Sum(item => item.Product.StockQuantity).ToString();
            lblCriticalStockValue.Text = products.Count(item =>
                item.StockStatus == "Low stock").ToString();
            lblOutOfStockValue.Text = products.Count(item => item.Product.StockQuantity == 0).ToString();
            dgvStockLevels.ClearSelection();
        }

        private void LoadStockMovements()
        {
            dgvStockMovements.Rows.Clear();
            foreach (System.Data.DataRow row in CanteenStore.Movements().Rows)
                dgvStockMovements.Rows.Add(CanteenStore.LocalDate(row[0]).ToString("g"), row[1], row[2], ProductUnits.FormatStockQuantity(Convert.ToInt64(row[3]), row["UnitOfMeasurement"] as string), row[4], row[5]);
            dgvStockMovements.ClearSelection();
        }

        private void Reload()
        {
            var updated = ucClerkInventory.LoadItems();
            products.Clear();
            products.AddRange(updated);
            LoadStockLevels();
            LoadStockMovements();
        }

        private void dgvStockLevels_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colStockStatus.Index)
                ClerkGridBadges.Format(e);
        }

        private void dgvStockMovements_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colMovementType.Index)
                ClerkGridBadges.Format(e);
        }

        private void dgvStockLevels_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == colStockStatus.Index)
                ClerkGridBadges.Paint(dgvStockLevels, e);
        }

        private void dgvStockMovements_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == colMovementType.Index)
                ClerkGridBadges.Paint(dgvStockMovements, e);
        }

        private void btnStockIn_Click(object sender, EventArgs e)
        {
            using (var dialog = new frmClerkStockIn(products))
                if (ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) == DialogResult.OK) Reload();
        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {
            using (var dialog = new frmClerkStockOut(products))
                if (ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) == DialogResult.OK) Reload();
        }

        private void dgvStockLevels_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvStockLevels.Rows.Count || e.ColumnIndex != colAction.Index)
                return;

            if (!(dgvStockLevels.Rows[e.RowIndex].Tag is ClerkInventoryItem item))
                return;

            using (var dialog = new frmClerkAdjustStock(products, item))
                if (ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) == DialogResult.OK) Reload();
        }

        private void dgvStockMovements_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
