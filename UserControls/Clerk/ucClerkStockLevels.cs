using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Clerk
{
    public partial class ucClerkStockLevels : UserControl
    {
        private List<ClerkInventoryItem> products;
        private bool samplesLoaded;
        private int headingRowHeight;
        private int actionTop;

        public ucClerkStockLevels()
        {
            InitializeComponent();
            cmbCategoryFilter.SelectedIndex = 0;
            cmbStockLevelFilter.SelectedIndex = 0;
        }

        internal ucClerkStockLevels(List<ClerkInventoryItem> products) : this()
        {
            this.products = products;
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !samplesLoaded)
            {
                InventoryInputHint.Set(txtSearchProduct, "Search by product name or code", true);
                ApplyPageFonts();
                headingRowHeight = (int)tlpSections.RowStyles[0].Height;
                actionTop = flpStockActions.Top;
                pnlPageHeading.SizeChanged += QueueHeadingResize;
                ResizeHeading();
                LoadSampleStockLevels();
                LoadSampleStockMovements();
                samplesLoaded = true;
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
        private void LoadSampleStockLevels()
        {
            if (products == null)
                products = ucClerkInventory.CreateSampleItems();
            foreach (var item in products)
            {
                var product = item.Product;
                int rowIndex = dgvStockLevels.Rows.Add(product.ProductName, product.ProductCode, item.Category,
                    product.StockQuantity, product.CriticalStockLevel, item.StockStatus);
                dgvStockLevels.Rows[rowIndex].Tag = item;
            }

            lblActiveProductsValue.Text = products.Count(item => item.Product.IsActive).ToString();
            lblUnitsOnHandValue.Text = products.Sum(item => item.Product.StockQuantity).ToString();
            lblCriticalStockValue.Text = products.Count(item =>
                item.Product.StockQuantity <= item.Product.CriticalStockLevel).ToString();
            lblOutOfStockValue.Text = products.Count(item => item.Product.StockQuantity == 0).ToString();
            dgvStockLevels.ClearSelection();
        }

        // The history is display-only. These entries are never applied to stock quantities.
        private void LoadSampleStockMovements()
        {
            dgvStockMovements.Rows.Add("1:40 PM", "Fresh Milk", "Stock out", -2, "Expired items", "Jamie Cruz");
            dgvStockMovements.Rows.Add("11:18 AM", "Sea Salt Chips", "Adjustment", 1, "Physical count correction", "Jamie Cruz");
            dgvStockMovements.Rows.Add("9:05 AM", "Iced Coffee", "Stock in", 12, "Northline Foods · DN-00818", "Maya Santos");
            dgvStockMovements.ClearSelection();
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
                ClerkMainForm.ShowDimmedDialog(FindForm(), dialog);
        }

        private void btnStockOut_Click(object sender, EventArgs e)
        {
            using (var dialog = new frmClerkStockOut(products))
                ClerkMainForm.ShowDimmedDialog(FindForm(), dialog);
        }

        private void dgvStockLevels_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvStockLevels.Rows.Count || e.ColumnIndex != colAction.Index)
                return;

            if (!(dgvStockLevels.Rows[e.RowIndex].Tag is ClerkInventoryItem item))
                return;

            using (var dialog = new frmClerkAdjustStock(products, item))
                ClerkMainForm.ShowDimmedDialog(FindForm(), dialog);
        }

        private void dgvStockMovements_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
