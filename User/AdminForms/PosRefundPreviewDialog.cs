using System;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class PosRefundPreviewDialog : Form
    {
        public PosRefundPreviewDialog()
        {
            InitializeComponent();

            InventoryInputHint.Set(receiptNumber, "Receipt #0147", true);
            receiptBox.TabIndex = 0;
            reasonBox.TabIndex = 1;
            pinBox.TabIndex = 2;
            reason.SelectedIndex = 0;
            ActiveControl = receiptNumber;

            receiptNumber.TextChanged += RefundFieldsChanged;
            reason.SelectedIndexChanged += RefundFieldsChanged;
            managerPin.TextChanged += RefundFieldsChanged;

            // Keep the hint separate so the native password field can stay masked.
            pinHint.Click += (sender, e) => managerPin.Focus();
            managerPin.Enter += (sender, e) => pinHint.Hide();
            managerPin.Leave += (sender, e) => pinHint.Visible = managerPin.TextLength == 0;
        }

        private void RefundFieldsChanged(object sender, EventArgs e)
        {
            bool ready = !string.IsNullOrWhiteSpace(receiptNumber.Text) &&
                reason.SelectedIndex > 0 && !string.IsNullOrWhiteSpace(managerPin.Text);
            confirmRefund.Enabled = ready;
            confirmRefund.BackColor = ready ? UiTheme.PrimaryYellow : Color.FromArgb(238, 234, 226);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.F2)
                return base.ProcessCmdKey(ref msg, keyData);

            receiptNumber.Focus();
            receiptNumber.SelectAll();
            return true;
        }
    }
}
