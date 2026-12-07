using System;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class PosPaymentPanel : UserControl
    {
        public event EventHandler BackRequested;
        public event EventHandler ReceiptRequested;

        public PosPaymentPanel()
        {
            InitializeComponent();
        }

        private void BackClick(object sender, EventArgs e) => BackRequested?.Invoke(this, e);
        private void CompleteClick(object sender, EventArgs e) => ReceiptRequested?.Invoke(this, e);
        private void SelectCash(object sender, EventArgs e) => SelectMethod(true);
        private void SelectCard(object sender, EventArgs e) => SelectMethod(false);

        private void SelectMethod(bool isCash)
        {
            cash.BackColor = isCash ? UiTheme.PrimaryYellow : Color.White;
            card.BackColor = isCash ? Color.White : UiTheme.PrimaryYellow;
            amountInput.Enabled = isCash;
            preset.Enabled = first.Enabled = second.Enabled = third.Enabled = fourth.Enabled = isCash;
        }
    }
}
