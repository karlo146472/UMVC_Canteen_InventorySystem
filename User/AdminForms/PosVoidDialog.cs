using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class PosVoidDialog : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr parameter, string text);

        public PosVoidDialog()
        {
            InitializeComponent();
            pin.HandleCreated += (sender, e) => SendMessage(pin.Handle, 0x1501, new IntPtr(1), "Enter manager PIN");
            reason.DropDownStyle = ComboBoxStyle.DropDownList;
            reason.Items.AddRange(new object[]
            {
                "Select a reason",
                "Customer changed mind",
                "Wrong items added",
                "Duplicate sale",
                "Pricing error",
                "Other"
            });
            reason.SelectedIndex = 0;
            reason.SelectedIndexChanged += ApprovalFields_Changed;
            pin.TextChanged += ApprovalFields_Changed;
            keepSale.Click += (sender, e) => Close();
            approve.Click += Approve_Click;
            UpdateApprovalState();
        }

        public PosVoidDialog(string saleNumber, int itemCount) : this()
        {
            description.Text = saleNumber + " is still open. Voiding it removes all " + itemCount +
                (itemCount == 1 ? " item" : " items") +
                " and records the action in the audit trail. No payment has been taken.";
        }

        public string SelectedReason
        {
            get { return reason.SelectedIndex > 0 ? reason.SelectedItem.ToString() : null; }
        }

        public string ManagerPin
        {
            get { return pin.Text; }
        }

        private void ApprovalFields_Changed(object sender, EventArgs e)
        {
            UpdateApprovalState();
        }

        private void UpdateApprovalState()
        {
            bool ready = reason.SelectedIndex > 0 && !string.IsNullOrWhiteSpace(pin.Text);
            approve.Enabled = ready;
            approve.BackColor = ready
                ? System.Drawing.Color.FromArgb(255, 216, 95)
                : System.Drawing.Color.FromArgb(238, 234, 226);
            approve.ForeColor = ready
                ? System.Drawing.Color.FromArgb(41, 37, 34)
                : System.Drawing.Color.FromArgb(109, 100, 91);
        }

        private void Approve_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Yes;
            Close();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            int diameter = Math.Min(Math.Min(Width, Height), 32 * DeviceDpi / 96);
            if (diameter < 1) return;
            using (var path = new GraphicsPath())
            {
                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(Width - diameter, 0, diameter, diameter, 270, 90);
                path.AddArc(Width - diameter, Height - diameter, diameter, diameter, 0, 90);
                path.AddArc(0, Height - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                Region = new Region(path);
            }
        }
    }
}
