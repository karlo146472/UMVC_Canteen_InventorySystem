using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.ClerkForms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Clerk
{
    public partial class ucClerkReports : UserControl
    {
        private bool previewLoaded;
        private int headingHeight;
        private int generateButtonTop;
        private int descriptionTop;

        public ucClerkReports()
        {
            InitializeComponent();
            cmbReportType.SelectedIndex = 0;
            cmbCategory.SelectedIndex = 0;
            dtpSnapshotDate.Enabled = false;
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && !previewLoaded)
            {
                dtpSnapshotDate.MaxDate = DateTime.Today;
                dtpSnapshotDate.Value = DateTime.Today;
                ApplyPageFonts();
                cmbCategory.Items.Clear();
                cmbCategory.Items.Add("All categories");
                cmbCategory.Items.AddRange(Repositories.CanteenStore.Catalog.GetCategories()
                    .Select(c => c.CategoryName).Cast<object>().ToArray());
                cmbCategory.SelectedIndex = 0;
                LoadReport();
                headingHeight = (int)tlpSections.RowStyles[0].Height;
                generateButtonTop = btnGenerateReport.Top;
                descriptionTop = lblPageDescription.Top;
                pnlPageHeading.SizeChanged += QueueHeadingResize;
                ResizeHeading();
                previewLoaded = true;
            }

            base.OnLoad(e);
        }

        // Read current stock when the report is generated.
        private void LoadReport()
        {

            dgvInventoryReport.Rows.Clear();
            var items = ucClerkInventory.LoadItems().Where(item => cmbCategory.SelectedIndex <= 0 || item.Category == cmbCategory.Text)
                .Where(item => cmbReportType.SelectedIndex == 1 ? item.StockStatus == "Low stock" :
                    cmbReportType.SelectedIndex != 2 || item.Product.StockQuantity == 0).ToList();
            foreach (var item in items)
            {
                Product product = item.Product;
                dgvInventoryReport.Rows.Add(product.ProductName, product.ProductCode, product.Barcode, item.Category,
                    ProductUnits.FormatQuantity(product.StockQuantity, product.UnitOfMeasurement), product.CriticalStockLevel, product.CostPrice,
                    CalculateStockValue(product), item.StockStatus);
            }

            UpdateReportSummary(items);
            dgvInventoryReport.ClearSelection();
        }

        private void UpdateReportSummary(IReadOnlyList<ClerkInventoryItem> items)
        {
            lblActiveProductsValue.Text = items.Count(item => item.Product.IsActive).ToString();
            lblUnitsOnHandValue.Text = items.Sum(item => (long)item.Product.StockQuantity).ToString();
            lblCriticalStockValue.Text = items.Count(item =>
                item.StockStatus == "Low stock").ToString();
            lblTotalStockValue.Text = items.Sum(item => CalculateStockValue(item.Product))
                .ToString("C2", Peso.Culture);
        }

        private static decimal CalculateStockValue(Product product)
        {
            return product.StockQuantity * product.CostPrice;
        }

        private void QueueHeadingResize(object sender, EventArgs e)
        {
            // Wait until the table has finished applying the current resize.
            if (IsHandleCreated && !IsDisposed && !Disposing)
                BeginInvoke((MethodInvoker)ResizeHeading);
        }

        private void ResizeHeading()
        {
            int width = pnlPageHeading.ClientSize.Width;
            if (IsDisposed || Disposing || width <= 0)
                return;

            int gap = (int)Math.Round(8 * DeviceDpi / 96f);
            lblPageTitle.MaximumSize = Size.Empty;
            lblPageDescription.MaximumSize = Size.Empty;
            int textWidth = Math.Max(lblPageTitle.PreferredWidth, lblPageDescription.PreferredWidth);
            bool stackButton = textWidth + gap + btnGenerateReport.Width > width;
            lblPageTitle.MaximumSize = new Size(width, 0);
            lblPageDescription.Top = Math.Max(descriptionTop, lblPageTitle.Bottom);
            lblPageDescription.MaximumSize = new Size(width, 0);
            btnGenerateReport.Top = stackButton ? lblPageDescription.Bottom + gap : generateButtonTop;

            var row = tlpSections.RowStyles[0];
            int height = Math.Max(headingHeight, Math.Max(lblPageDescription.Bottom, btnGenerateReport.Bottom));
            int difference = height - (int)row.Height;
            if (difference == 0)
                return;

            tlpSections.SuspendLayout();
            row.Height = height;
            tlpSections.Height += difference;
            tlpSections.ResumeLayout(true);
        }

        private void ApplyPageFonts()
        {
            if (!(FindForm() is ClerkMainForm clerk))
                return;

            foreach (Control control in new Control[] { lblBreadcrumbHome, lblBreadcrumbSeparator, lblPageDescription })
                clerk.ApplyPoppins(control, "Poppins", FontStyle.Regular);

            foreach (Control control in new Control[]
            {
                lblBreadcrumbCurrent, lblReportSettings, lblReportPreview, btnGenerateReport, btnDownloadCSV
            })
                clerk.ApplyPoppins(control, "Poppins SemiBold", FontStyle.Bold);

            foreach (Control control in new Control[]
            {
                lblReportType, lblSnapshotDate, lblCategory, lblActiveProductsTitle,
                lblUnitsOnHandTitle, lblCriticalStockTitle, lblTotalStockValueTitle
            })
                clerk.ApplyPoppins(control, "Poppins Medium", FontStyle.Regular);

            foreach (Control control in new Control[]
            {
                lblPageTitle, lblActiveProductsValue, lblUnitsOnHandValue, lblCriticalStockValue, lblTotalStockValue
            })
                clerk.ApplyPoppins(control, "Poppins", FontStyle.Bold);
        }

        private void dgvInventoryReport_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colStatus.Index)
                ClerkGridBadges.Format(e);
        }

        private void dgvInventoryReport_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == colStatus.Index)
                ClerkGridBadges.Paint(dgvInventoryReport, e);
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void btnDownloadCSV_Click(object sender, EventArgs e)
        {
            Utilities.ReceiptPrinter.ExportGrid(this, "inventory-report", dgvInventoryReport);
        }
    }
}
