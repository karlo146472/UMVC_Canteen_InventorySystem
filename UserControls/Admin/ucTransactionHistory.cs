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
    }
}
