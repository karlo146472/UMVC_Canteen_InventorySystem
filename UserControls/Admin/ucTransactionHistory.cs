using System;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucTransactionHistory : UserControl
    {
        private EndOfDayReport report;

        public ucTransactionHistory()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            InventoryInputHint.Set(search, "Search by sale number or receipt");
            registerFilter.SelectedIndex = 0;
            statusFilter.SelectedIndex = 0;
            ResizeSurface(this, EventArgs.Empty);
        }

        private void ResizeSurface(object sender, EventArgs e)
        {
            int availableWidth = viewport.Width;
            if (surface.Height > viewport.Height)
                availableWidth -= SystemInformation.VerticalScrollBarWidth;

            surface.Width = Math.Max(1010, availableWidth);
            if (viewport.IsHandleCreated)
                viewport.BeginInvoke((MethodInvoker)viewport.PerformLayout);
        }

        private void OpenReport(object sender, EventArgs e)
        {
            report = new EndOfDayReport(businessDate.Value) { Dock = DockStyle.Fill };
            report.BackRequested += CloseReport;
            viewport.Hide();
            Controls.Add(report);
            report.Focus();
        }

        private void CloseReport(object sender, EventArgs e)
        {
            report.Dispose();
            report = null;
            viewport.Show();
            showReport.Focus();
        }
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(showReport, 8);
            roundedCorners.SetCornerRadius(netSalesCard, 14);
            roundedCorners.SetCornerRadius(completedSalesCard, 14);
            roundedCorners.SetCornerRadius(refundCountCard, 14);
            roundedCorners.SetCornerRadius(voidCountCard, 14);
            roundedCorners.SetCornerRadius(searchBox, 8);
            roundedCorners.SetCornerRadius(dateBox, 8);
            roundedCorners.SetCornerRadius(registerBox, 8);
            roundedCorners.SetCornerRadius(statusBox, 8);
            roundedCorners.SetCornerRadius(sales, 10);
            roundedCorners.SetCornerRadius(nextPage, 8);
            roundedCorners.SetCornerRadius(details, 14);
            roundedCorners.SetCornerRadius(saleItems, 10);
            roundedCorners.SetCornerRadius(viewReceipt, 8);
            roundedCorners.SetCornerRadius(requestRefund, 8);
            roundedCorners.SetCornerRadius(audit, 10);
        }
    }
}
