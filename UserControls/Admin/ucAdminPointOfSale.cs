using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucAdminPointOfSale : UserControl
    {
        private const int SetCueBanner = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr parameter, string text);

        public ucAdminPointOfSale()
        {
            InitializeComponent();
            btnPayment.Click += OpenPayment;
            btnVoid.Click += OpenVoidDialog;
            searchInput.HandleCreated += SearchInput_HandleCreated;
        }

        private UserControl activeStep;

        private void OpenPayment(object sender, EventArgs e)
        {
            var payment = new PosPaymentPanel();
            payment.BackRequested += ReturnToRegister;
            payment.ReceiptRequested += OpenReceipt;
            ShowStep(payment);
        }

        private void OpenReceipt(object sender, EventArgs e)
        {
            var receipt = new PosReceiptPanel();
            receipt.NextSaleRequested += ReturnToRegister;
            ShowStep(receipt);
        }

        private void ReturnToRegister(object sender, EventArgs e) => ShowStep(null);

        private void ShowStep(UserControl next)
        {
            SuspendLayout();
            activeStep?.Dispose();
            activeStep = next;
            header.Visible = workspace.Visible = next == null;
            AutoScrollPosition = System.Drawing.Point.Empty;
            if (next != null)
            {
                next.Dock = DockStyle.Fill;
                Controls.Add(next);
                next.BringToFront();
            }
            ResumeLayout(true);
            if (next == null) searchInput.Focus();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (activeStep == null && keyData == Keys.F9)
            {
                OpenVoidDialog(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OpenVoidDialog(object sender, EventArgs e)
        {
            var owner = FindForm();
            if (owner == null) return;
            using (var shade = new Form())
            using (var dialog = new Forms.AdminForms.PosVoidDialog())
            {
                shade.FormBorderStyle = FormBorderStyle.None;
                shade.ShowInTaskbar = false;
                shade.StartPosition = FormStartPosition.Manual;
                shade.Bounds = owner.RectangleToScreen(owner.ClientRectangle);
                shade.BackColor = System.Drawing.Color.Black;
                shade.Opacity = 0.40;
                shade.Show(owner);
                dialog.ShowDialog(shade);
            }
            owner.Activate();
            btnVoid.Focus();
        }


        private void SearchInput_HandleCreated(object sender, EventArgs e)
        {
            SendMessage(searchInput.Handle, SetCueBanner, new IntPtr(1), "Search by product name or code");
        }
    }
}