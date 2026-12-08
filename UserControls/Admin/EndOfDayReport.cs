using System;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class EndOfDayReport : UserControl
    {
        public EndOfDayReport()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            registerFilter.SelectedIndex = 0;
            ResizeSurface(this, EventArgs.Empty);
        }

        internal EndOfDayReport(DateTime date) : this()
        {
            businessDate.Value = date;
        }

        internal event EventHandler BackRequested;

        private void ResizeSurface(object sender, EventArgs e)
        {
            int availableWidth = viewport.Width;
            if (surface.Height > viewport.Height)
                availableWidth -= SystemInformation.VerticalScrollBarWidth;

            surface.Width = Math.Max(1010, availableWidth);
            if (viewport.IsHandleCreated)
                viewport.BeginInvoke((MethodInvoker)viewport.PerformLayout);
        }

        private void GoBack(object sender, EventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(back, 8);
            roundedCorners.SetCornerRadius(exportCsv, 8);
            roundedCorners.SetCornerRadius(dateBox, 8);
            roundedCorners.SetCornerRadius(registerBox, 8);
            roundedCorners.SetCornerRadius(netSalesCard, 14);
            roundedCorners.SetCornerRadius(completedSalesCard, 14);
            roundedCorners.SetCornerRadius(refundCountCard, 14);
            roundedCorners.SetCornerRadius(voidCountCard, 14);
            roundedCorners.SetCornerRadius(salesBreakdown, 14);
            roundedCorners.SetCornerRadius(payments, 14);
            roundedCorners.SetCornerRadius(netBreakdownBand, 6);
            roundedCorners.SetCornerRadius(paymentsTrack, 5);
            roundedCorners.SetCornerRadius(cardSwatch, 5);
            roundedCorners.SetCornerRadius(cashSwatch, 5);
            roundedCorners.SetCornerRadius(totalPaymentsBand, 6);
            roundedCorners.SetCornerRadius(closeout, 14);
            roundedCorners.SetCornerRadius(registers, 10);
        }
    }
}
