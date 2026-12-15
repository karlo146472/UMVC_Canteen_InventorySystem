using System;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class PosRefundPreviewDialog : Form
    {
        private readonly bool liveLookup;

        public PosRefundPreviewDialog() : this(false) { }

        internal PosRefundPreviewDialog(bool liveLookup)
        {
            InitializeComponent();

            this.liveLookup = liveLookup;
            InventoryInputHint.Set(receiptNumber, liveLookup ? "Enter receipt number" : "Receipt #0147", true);
            if (liveLookup)
            {
                pinLabel.Hide();
                pinBoxBorder.Hide();
                refundInfoBorder.Top = pinLabel.Top;
                refundMethod.Text = "Manager approval required";
                refundAmount.Text = "Continue to review the sale and approve the refund.";
                confirmRefund.Text = "Find receipt";
                confirmRefund.DialogResult = DialogResult.None;
                confirmRefund.Click += FindReceipt;
            }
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

        internal string ReceiptNumber => receiptNumber.Text.Trim();
        internal string SelectedReason => Convert.ToString(reason.SelectedItem);
        internal PosSaleReceipt RefundableReceipt { get; private set; }

        private async void FindReceipt(object sender, EventArgs e)
        {
            string number = ReceiptNumber;
            try
            {
                var result = await ButtonLoading.RunAsync(confirmRefund, "Finding receipt…",
                    () => CanteenStore.FindRefundableReceipt(number));
                if (result.Error != null)
                {
                    MessageBox.Show(this, result.Error, "Refund", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    receiptNumber.SelectAll();
                    receiptNumber.Focus();
                    return;
                }
                RefundableReceipt = result.Receipt;
                DialogResult = DialogResult.OK;
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Refund", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                receiptNumber.Focus();
            }
        }

        private void RefundFieldsChanged(object sender, EventArgs e)
        {
            bool ready = !string.IsNullOrWhiteSpace(receiptNumber.Text) &&
                reason.SelectedIndex > 0 && (liveLookup || !string.IsNullOrWhiteSpace(managerPin.Text));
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
