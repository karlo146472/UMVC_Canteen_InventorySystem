using System;
using System.Drawing;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucAdminInventoryPreview : UserControl, IPageLoading
    {
        private bool reloading;
        private List<ClerkInventoryItem> products;
        private bool openStockInOnSelection;
        private int headingHeight;
        private int actionsTop;

        public ucAdminInventoryPreview()
        {
            InitializeComponent();
            Load += (sender, args) => TransactionTableStyle.FitScrollableSections(pnlStockLevelsContent, tlpSections, 320);
            btnAddProduct.Click += btnAddProduct_Click;
            dgvStockLevels.SelectionChanged += dgvStockLevels_SelectionChanged;
            btnStockIn.Click += (sender, e) => OpenStockIn();
            btnStockOut.Click += (sender, e) => ShowStockMovement(item => new frmClerkStockOut(new List<ClerkInventoryItem> { item }));
            btnAdjustStock.Click += (sender, e) => ShowStockMovement(item => new frmClerkAdjustStock(products, item));
            dgvStockLevels_SelectionChanged(this, EventArgs.Empty);
            dgvStockLevels.CellContentClick += dgvStockLevels_CellContentClick;
            cmbCategoryFilter.SelectedIndex = 0;
            cmbStockLevelFilter.SelectedIndex = 0;
            cmbCategoryFilter.SelectedIndexChanged += ApplyStockFilters;
            cmbStockLevelFilter.SelectedIndexChanged += ApplyStockFilters;
            txtSearchProduct.TextChanged += ApplyStockFilters;
        }

        private void ApplyStockFilters(object sender, EventArgs e)
        {
            if (reloading) return;
            string query = txtSearchProduct.Text.Trim();
            string category = cmbCategoryFilter.SelectedIndex > 0 ? cmbCategoryFilter.Text : null;
            string stockLevel = cmbStockLevelFilter.SelectedIndex > 0 ? cmbStockLevelFilter.Text : null;

            // The grid cannot hide its current row. Clear selection before applying filters.
            dgvStockLevels.CurrentCell = null;
            dgvStockLevels.ClearSelection();
            foreach (DataGridViewRow row in dgvStockLevels.Rows)
            {
                row.Visible = row.Tag is ClerkInventoryItem item && BarcodeHelper.MatchesSearch(item.Product, query) && (category == null ||
                    string.Equals(row.Cells[colCategory.Index].Value as string, category, StringComparison.OrdinalIgnoreCase))
                    && (stockLevel == null ||
                    string.Equals(row.Cells[colStockStatus.Index].Value as string, stockLevel, StringComparison.OrdinalIgnoreCase));
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var owner = FindForm();
            if (owner != null && InventoryProductEditor.ShowAddModal(owner, "Back to Inventory"))
                ReloadInventory();
        }

        private void dgvStockLevels_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (openStockInOnSelection || e.RowIndex < 0 || e.ColumnIndex != colAction.Index)
                return;

            if (dgvStockLevels.Rows[e.RowIndex].Tag is ClerkInventoryItem item && FindForm() is AdminMainForm owner)
                owner.OpenInventoryEditor(item.Product, new global::UMVC_Canteen_InventorySystem.Database(), CanteenStore.Catalog);
        }

        private void dgvStockLevels_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dgvStockLevels.SelectedRows.Count == 1 &&
                !dgvStockLevels.SelectedRows[0].IsNewRow;
            foreach (var button in new[] { btnStockIn, btnStockOut, btnAdjustStock })
            {
                button.Enabled = hasSelection;
                button.BackColor = hasSelection ? Color.White : Color.FromArgb(239, 236, 230);
            }

            if (!reloading && hasSelection && openStockInOnSelection && IsHandleCreated)
                BeginInvoke((MethodInvoker)(() =>
                {
                    if (openStockInOnSelection && !IsDisposed && FindForm() != null &&
                        dgvStockLevels.SelectedRows.Count == 1)
                        OpenStockIn();
                }));
        }

        internal void OpenStockInOnNextSelection()
        {
            dgvStockLevels.ClearSelection();
            openStockInOnSelection = true;
        }

        private void OpenStockIn()
        {
            openStockInOnSelection = false;
            ShowStockMovement(item => new frmClerkStockIn(new List<ClerkInventoryItem> { item }));
        }

        private void ShowStockMovement(Func<ClerkInventoryItem, Form> createDialog)
        {
            if (dgvStockLevels.SelectedRows.Count != 1 ||
                !(dgvStockLevels.SelectedRows[0].Tag is ClerkInventoryItem item))
                return;

            using (var dialog = createDialog(item))
                if (ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) == DialogResult.OK)
                    ReloadInventory();
        }

        async Task IPageLoading.LoadPageAsync()
        {
            var data = await Task.Run(ReadInventory);
            if (IsDisposed) return;
            InventoryInputHint.Set(txtSearchProduct, "Search by product name or code", true);
            RenderInventory(data.Products, data.Categories, data.Movements);
            headingHeight = pnlPageHeading.Height;
            actionsTop = flpStockActions.Top;
            pnlPageHeading.SizeChanged += QueueHeadingLayout;
            UpdateHeadingLayout();
        }

        private static (List<ClerkInventoryItem> Products, object[] Categories, DataTable Movements) ReadInventory() =>
            (ucClerkInventory.LoadItems(), ucClerkInventory.ReadCategoryNames(), CanteenStore.Movements());

        private void ReloadInventory()
        {
            try
            {
                var data = ReadInventory();
                RenderInventory(data.Products, data.Categories, data.Movements);
            }
            catch (Exception exception)
            {
                MessageBox.Show(FindForm(), exception.Message, "Load inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RenderInventory(List<ClerkInventoryItem> updated, object[] categories, DataTable movements)
        {
            products = updated;
            try
            {
                reloading = true;
                string selectedCategory = cmbCategoryFilter.SelectedItem as string;
                cmbCategoryFilter.Items.Clear();
                cmbCategoryFilter.Items.Add("All categories");
                cmbCategoryFilter.Items.AddRange(categories);
                cmbCategoryFilter.SelectedIndex = Math.Max(0, cmbCategoryFilter.Items.IndexOf(selectedCategory ?? ""));
                dgvStockLevels.Rows.Clear();
                foreach (var item in products)
                {
                    var product = item.Product;
                    int index = dgvStockLevels.Rows.Add(product.ProductName, product.ProductCode, item.Category, product.SupplierName ?? "Unassigned",
                        ProductUnits.FormatQuantity(product.StockQuantity, product.UnitOfMeasurement), product.CriticalStockLevel, item.StockStatus);
                    dgvStockLevels.Rows[index].Tag = item;
                    dgvStockLevels.Rows[index].Cells[colSupplier.Index].ToolTipText = product.SupplierName;
                }
                dgvStockMovements.Rows.Clear();
                foreach (DataRow row in movements.Rows)
                    dgvStockMovements.Rows.Add(CanteenStore.LocalDate(row[0]).ToString("g"),
                        row[1], row[2], ProductUnits.FormatStockQuantity(Convert.ToInt64(row[3]), row["UnitOfMeasurement"] as string), row[4], row[5]);
                dgvStockMovements.ClearSelection();
                lblActiveProductsValue.Text = products.Count.ToString("N0");
                lblUnitsOnHandValue.Text = products.Sum(item => (long)item.Product.StockQuantity).ToString("N0");
                lblCriticalStockValue.Text = products.Count(item => item.StockStatus == "Low stock").ToString("N0");
                lblOutOfStockValue.Text = products.Count(item => item.Product.StockQuantity == 0).ToString("N0");
            }
            finally
            {
                reloading = false;
            }
            ApplyStockFilters(this, EventArgs.Empty);
        }

        private void QueueHeadingLayout(object sender, EventArgs e)
        {
            if (IsHandleCreated && !Disposing)
                BeginInvoke((MethodInvoker)UpdateHeadingLayout);
        }

        // Move the four actions onto their own line when space is tight.
        private void UpdateHeadingLayout()
        {
            if (IsDisposed || Disposing)
                return;

            int width = pnlPageHeading.ClientSize.Width;
            int gap = 8 * DeviceDpi / 96;
            lblPageDescription.MaximumSize = new Size(Math.Max(1, width), 0);
            bool stack = Math.Max(lblPageTitle.Right, lblPageDescription.Right) + gap + flpStockActions.Width > width;
            flpStockActions.Top = stack ? lblPageDescription.Bottom + gap : actionsTop;

            var row = tlpSections.RowStyles[0];
            int height = Math.Max(headingHeight, Math.Max(lblPageDescription.Bottom, flpStockActions.Bottom));
            if (row.Height == height)
                return;

            tlpSections.SuspendLayout();
            row.Height = height;
            TransactionTableStyle.FitScrollableSections(pnlStockLevelsContent, tlpSections, 320);
            tlpSections.ResumeLayout(true);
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
            else if (e.RowIndex >= 0 && e.ColumnIndex == colAction.Index)
            {
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground |
                    DataGridViewPaintParts.Border | DataGridViewPaintParts.Focus);
                Image icon = Properties.Resources.InventoryEdit;
                int padding = e.CellStyle.Padding.Left;
                int x = e.CellBounds.Left + padding;
                int y = e.CellBounds.Top + (e.CellBounds.Height - icon.Height) / 2;
                e.Graphics.DrawImageUnscaled(icon, x, y);
                int textOffset = padding + icon.Width + 6;
                var textBounds = new Rectangle(e.CellBounds.Left + textOffset, e.CellBounds.Top,
                    Math.Max(0, e.CellBounds.Width - textOffset), e.CellBounds.Height);
                TextRenderer.DrawText(e.Graphics, colAction.Text, e.CellStyle.Font, textBounds,
                    e.CellStyle.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                e.Handled = true;
            }
        }

        private void dgvStockMovements_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == colMovementType.Index)
                ClerkGridBadges.Paint(dgvStockMovements, e);
        }
    }
}
