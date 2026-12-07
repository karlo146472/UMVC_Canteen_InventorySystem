using System;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class EndOfDayReport : UserControl
    {
        public EndOfDayReport()
        {
            InitializeComponent();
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
    }
}
