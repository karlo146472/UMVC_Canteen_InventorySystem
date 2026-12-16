using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms
{
    public partial class RequestRefund : Form
    {
        public RequestRefund()
        {
            InitializeComponent();
            if (components == null) components = new Container();
            var corners = new RoundedCorners(components);
            corners.SetCardBorder(panel3, 12);
            StyleField(txtTransactionNumber, corners);
            StyleField(txtAmount, corners);
            StyleField(txtRequestReason, corners);
            Text = "Request full refund";
            rdRefund.Checked = true;
            rdVoid.Enabled = false;
            txtAmount.ReadOnly = true;
            txtTransactionNumber.Mask = string.Empty;
        }

        private void StyleField(TextBoxBase input, RoundedCorners corners)
        {
            var frame = new Panel { Bounds = input.Bounds, BackColor = UiTheme.InputBackground, TabIndex = input.TabIndex };
            input.BorderStyle = BorderStyle.None;
            input.BackColor = frame.BackColor;
            frame.Controls.Add(input);
            int inset = LogicalToDeviceUnits(6);
            int top = input.Multiline ? LogicalToDeviceUnits(4) : (frame.ClientSize.Height - input.Height) / 2;
            input.SetBounds(inset, top, frame.ClientSize.Width - inset * 2, frame.ClientSize.Height - top * 2);
            Controls.Add(frame);
            corners.SetCardBorder(frame, 8);
        }

        internal RequestRefund(string number, decimal amount) : this()
        {
            txtTransactionNumber.Text = number;
            txtTransactionNumber.ReadOnly = true;
            txtAmount.Text = amount.ToString("C2", Peso.Culture);
        }

        private void RequestRefund_Load(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtTransactionNumber_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string number = txtTransactionNumber.Text.Trim();
                string reason = txtRequestReason.Text.Trim();
                string error = await ButtonLoading.RunAsync(button1, "Submitting…", () => CanteenStore.RequestRefund(number, reason));
                if (error != null)
                {
                    MessageBox.Show(this, error, "Request refund", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Request refund", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtRequestReason_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void rdVoid_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdRefund_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtAmount_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
