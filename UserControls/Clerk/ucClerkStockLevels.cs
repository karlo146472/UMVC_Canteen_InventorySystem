using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using UMVC_Canteen_InventorySystem.UserControls.Admin;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Clerk
{
    public partial class ucClerkStockLevels : UserControl, IPageLoading
    {
        private List<ClerkInventoryItem> products;
        private int headingRowHeight;
        private int actionTop;

        public ucClerkStockLevels()
        {
            InitializeComponent();
            Load += (sender, args) => TransactionTableStyle.FitScrollableSections(pnlStockLevelsContent, tlpSections, 320);
            cmbCategoryFilter.SelectedIndex = 0;
            cmbStockLevelFilter.SelectedIndex = 0;
        }

        async Task IPageLoading.LoadPageAsync()
        {
            var data = await Task.Run(() => (Products: ucClerkInventory.LoadItems(), Categories: ucClerkInventory.ReadCategoryNames(), Movements: CanteenStore.Movements()));
            if (IsDisposed) return;
            products = data.Products;
            InventoryInputHint.Set(txtSearchProduct, "Search by name, SKU, or barcode", true);
            ApplyPageFonts();
            headingRowHeight = (int)tlpSections.RowStyles[0].Height;
            actionTop = flpStockActions.Top;
            pnlPageHeading.SizeChanged += QueueHeadingResize;
            ResizeHeading();
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add("All categories");
            cmbCategoryFilter.Items.AddRange(data.Categories);
            cmbCategoryFilter.SelectedIndex = 0;
            LoadStockLevels();
            cmbCategoryFilter.SelectedIndexChanged += (sender, args) => LoadStockLevels();
            cmbStockLevelFilter.SelectedIndexChanged += (sender, args) => LoadStockLevels();
            txtSearchProduct.TextChanged += (sender, args) => LoadStockLevels();
            LoadStockMovements(data.Movements);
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

            int gap = LogicalToDeviceUnits(8);
            int width = pnlPageHeading.ClientSize.Width;
            lblPageDescription.MaximumSize = new Size(Math.Max(1, width), 0);
            int actionsWidth = flpStockActions.PreferredSize.Width;
            bool stackActions = Math.Max(lblPageTitle.Right, lblPageDescription.Right) + gap + actionsWidth > width;
            flpStockActions.Left = Math.Max(0, width - actionsWidth);
            flpStockActions.Top = stackActions ? lblPageDescription.Bottom + gap : actionTop;
            int height = Math.Max(headingRowHeight, Math.Max(lblPageDescription.Bottom, flpStockActions.Bottom) + gap);

            var row = tlpSections.RowStyles[0];
            if (row.Height == height)
                return;

            tlpSections.SuspendLayout();
            row.Height = height;
            TransactionTableStyle.FitScrollableSections(pnlStockLevelsContent, tlpSections, 320);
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
            foreach (Control control in new Control[] { lblRecentStockMovements, lblBreadcrumbCurrent, btnStockIn, btnStockOut, btnAdjustStock })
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

        private void btnAdjustStock_Click(object sender, EventArgs e) =>
            ShowStockMovement(item => new frmClerkAdjustStock(item), "Adjust stock");

        private void LoadStockLevels()
        {
            int? selectedProductId = SelectedStockItem()?.Product.ProductID;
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
            if (selectedProductId.HasValue)
            {
                foreach (DataGridViewRow row in dgvStockLevels.Rows)
                {
                    if (!(row.Tag is ClerkInventoryItem item) || item.Product.ProductID != selectedProductId.Value) continue;
                    dgvStockLevels.CurrentCell = row.Cells[colProductName.Index];
                    row.Selected = true;
                    break;
                }
            }
        }

        private void LoadStockMovements(DataTable movements)
        {
            dgvStockMovements.Rows.Clear();
            foreach (DataRow row in movements.Rows)
                dgvStockMovements.Rows.Add(CanteenStore.LocalDate(row[0]).ToString("g"), row[1], row[2], ProductUnits.FormatStockQuantity(Convert.ToInt64(row[3]), row["UnitOfMeasurement"] as string), row[4], row[5]);
            dgvStockMovements.ClearSelection();
        }

        private void Reload()
        {
            var updated = ucClerkInventory.LoadItems();
            products.Clear();
            products.AddRange(updated);
            LoadStockLevels();
            LoadStockMovements(CanteenStore.Movements());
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

        private void btnStockIn_Click(object sender, EventArgs e) =>
            ShowStockMovement(item => new frmClerkStockIn(item), "Stock in");

        private void btnStockOut_Click(object sender, EventArgs e) =>
            ShowStockMovement(item => new frmClerkStockOut(item), "Stock out");

        private ClerkInventoryItem SelectedStockItem() => dgvStockLevels.SelectedRows.Count == 1
            ? dgvStockLevels.SelectedRows[0].Tag as ClerkInventoryItem : null;

        private void ShowStockMovement(Func<ClerkInventoryItem, Form> createDialog, string title)
        {
            var item = SelectedStockItem();
            if (item == null)
            {
                MessageBox.Show(this, "Select a product in the table first.", title,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvStockLevels.Focus();
                return;
            }

            try
            {
                using (var dialog = createDialog(item))
                    if (ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) == DialogResult.OK) Reload();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvStockLevels_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvStockLevels.Rows.Count)
                return;

            if (!(dgvStockLevels.Rows[e.RowIndex].Tag is ClerkInventoryItem item))
                return;

            if (e.ColumnIndex == colEdit.Index && FindForm() is Form owner)
            {
                if (InventoryProductEditor.ShowEditModal(owner, item.Product)) Reload();
            }
        }

        private void dgvStockMovements_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
