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
    }
}
