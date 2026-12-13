using System;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucAdminInventoryPreview : UserControl
    {
        private bool previewLoaded;
        private bool openStockInOnSelection;
        private int headingHeight;
        private int actionsTop;

        public ucAdminInventoryPreview()
        {
            InitializeComponent();
            btnAddProduct.Click += btnAddProduct_Click;
            dgvStockLevels.SelectionChanged += dgvStockLevels_SelectionChanged;
            btnStockIn.Click += (sender, e) => OpenStockIn();
            btnStockOut.Click += (sender, e) => ShowStockMovement((product, quantity) => new frmClerkStockOut(product, quantity));
            btnAdjustStock.Click += (sender, e) => ShowStockMovement((product, quantity) => new frmClerkAdjustStock(product, quantity));
            dgvStockLevels_SelectionChanged(this, EventArgs.Empty);
            dgvStockLevels.CellContentClick += dgvStockLevels_CellContentClick;
            cmbCategoryFilter.SelectedIndex = 0;
            cmbStockLevelFilter.SelectedIndex = 0;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var owner = FindForm();
            if (owner != null)
                InventoryProductEditor.ShowAddModal(owner, "Back to Inventory");
        }

        private void dgvStockLevels_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (openStockInOnSelection || e.RowIndex < 0 || e.ColumnIndex != colAction.Index)
                return;

            var row = dgvStockLevels.Rows[e.RowIndex];
            using (var dialog = new frmAdminAddProduct(
                (string)row.Cells[colProductCode.Index].Value,
                (string)row.Cells[colProductName.Index].Value,
                (string)row.Cells[colCategory.Index].Value,
                (int)row.Cells[colStockQuantity.Index].Value,
                (int)row.Cells[colCriticalStock.Index].Value))
            {
                ClerkMainForm.ShowDimmedDialog(FindForm(), dialog);
            }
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

            if (hasSelection && openStockInOnSelection && IsHandleCreated)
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
            ShowStockMovement((product, quantity) => new frmClerkStockIn(product, quantity));
        }

        private void ShowStockMovement(Func<string, int, Form> createDialog)
        {
            if (dgvStockLevels.SelectedRows.Count != 1 || dgvStockLevels.SelectedRows[0].IsNewRow)
                return;

            var row = dgvStockLevels.SelectedRows[0];
            string product = $"{row.Cells[colProductName.Index].Value} · {row.Cells[colProductCode.Index].Value}";
            int quantity = (int)row.Cells[colStockQuantity.Index].Value;

            using (var dialog = createDialog(product, quantity))
                ClerkMainForm.ShowDimmedDialog(FindForm(), dialog);
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !previewLoaded)
            {
                previewLoaded = true;
                InventoryInputHint.Set(txtSearchProduct, "Search by product name or code", true);
                LoadPreviewRows();
                headingHeight = pnlPageHeading.Height;
                actionsTop = flpStockActions.Top;
                pnlPageHeading.SizeChanged += QueueHeadingLayout;
                UpdateHeadingLayout();
            }

            base.OnLoad(e);
        }

        // These sample rows are display-only and require no database.
        private void LoadPreviewRows()
        {
            dgvStockLevels.Rows.Add("Iced Coffee", "DRK-101", "Beverages", 36, 10, "In stock");
            dgvStockLevels.Rows.Add("Sea Salt Chips", "SNK-204", "Snacks", 24, 8, "In stock");
            dgvStockLevels.Rows.Add("Butter Croissant", "BKY-301", "Bakery", 12, 6, "In stock");
            dgvStockLevels.Rows.Add("Fresh Milk", "ESS-412", "Essentials", 18, 6, "In stock");
            dgvStockLevels.Rows.Add("Sparkling Water", "DRK-115", "Beverages", 30, 10, "In stock");
            dgvStockLevels.Rows.Add("Oat Cookies", "SNK-426", "Snacks", 5, 5, "Low stock");

            dgvStockMovements.Rows.Add("1:40 PM", "Fresh Milk", "Stock out", -2, "Expired items", "Jamie Cruz");
            dgvStockMovements.Rows.Add("11:18 AM", "Sea Salt Chips", "Adjustment", 1, "Physical count correction", "Jamie Cruz");
            dgvStockMovements.Rows.Add("9:05 AM", "Iced Coffee", "Stock in", 12, "Northline Foods · DN-00818", "Maya Santos");
            dgvStockLevels.ClearSelection();
            dgvStockMovements.ClearSelection();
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
            int difference = height - (int)row.Height;
            if (difference == 0)
                return;

            tlpSections.SuspendLayout();
            row.Height = height;
            tlpSections.Height += difference;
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
