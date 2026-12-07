using System;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class PosReceiptPanel : UserControl
    {
        public event EventHandler NextSaleRequested;

        public PosReceiptPanel()
        {
            InitializeComponent();
        }

        private void NextClick(object sender, EventArgs e) => NextSaleRequested?.Invoke(this, e);
    }
}
