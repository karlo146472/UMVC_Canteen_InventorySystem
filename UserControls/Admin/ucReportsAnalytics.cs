using System;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucReportsAnalytics : UserControl
    {
        private Button selectedPeriod;

        public ucReportsAnalytics()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            SelectPeriod(daily, EventArgs.Empty);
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

        private void SelectPeriod(object sender, EventArgs e)
        {
            var period = (Button)sender;
            if (selectedPeriod == period)
                return;

            if (selectedPeriod != null)
            {
                selectedPeriod.BackColor = Color.White;
                selectedPeriod.ForeColor = UiTheme.PrimaryDark;
                selectedPeriod.FlatAppearance.BorderColor = UiTheme.InputBorder;
                selectedPeriod.AccessibleDescription = null;
            }

            period.BackColor = UiTheme.PrimaryDark;
            period.ForeColor = Color.White;
            period.FlatAppearance.BorderColor = UiTheme.PrimaryDark;
            period.AccessibleDescription = "Selected period";
            selectedPeriod = period;
        }
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(inventory, 12);
            roundedCorners.SetCornerRadius(daily, 8);
            roundedCorners.SetCornerRadius(weekly, 8);
            roundedCorners.SetCornerRadius(monthly, 8);
            roundedCorners.SetCornerRadius(yearly, 8);
            roundedCorners.SetCornerRadius(dateBox, 8);
            roundedCorners.SetCornerRadius(netCard, 12);
            roundedCorners.SetCornerRadius(grossCard, 12);
            roundedCorners.SetCornerRadius(refundCard, 12);
            roundedCorners.SetCornerRadius(productSales, 10);
            roundedCorners.SetCornerRadius(productTotal, 10);
            roundedCorners.SetCornerRadius(topProducts, 12);
            roundedCorners.SetCornerRadius(firstRank, 12);
            roundedCorners.SetCornerRadius(firstTrack, 4);
            roundedCorners.SetCornerRadius(secondRank, 12);
            roundedCorners.SetCornerRadius(secondTrack, 4);
            roundedCorners.SetCornerRadius(thirdRank, 12);
            roundedCorners.SetCornerRadius(thirdTrack, 4);
            roundedCorners.SetCornerRadius(unitsCard, 12);
            roundedCorners.SetCornerRadius(stockLevels, 10);
            roundedCorners.SetCornerRadius(profit, 12);
            roundedCorners.SetCornerRadius(revenue, 12);
            roundedCorners.SetCornerRadius(cost, 12);
            roundedCorners.SetCornerRadius(exportPdf, 8);
            roundedCorners.SetCornerRadius(exportExcel, 8);
            roundedCorners.SetCornerRadius(printReport, 8);
        }
    }
}
