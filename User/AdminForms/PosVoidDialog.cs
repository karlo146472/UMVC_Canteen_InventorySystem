using System;
using System.Data.Common;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class PosVoidDialog : Form
    {
        private readonly bool previewOnly;
        private readonly ManagerUsernameInput managerUsername;
        private readonly Label approvalError;
        internal Func<string, CanteenStore.ManagerIdentity, string, string> Authorize { get; set; }

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr parameter, string text);

        public PosVoidDialog() : this(false)
        {
        }

        internal PosVoidDialog(bool previewOnly, int previewItemCount = 4)
        {
            this.previewOnly = previewOnly;
            InitializeComponent();
            roundedCorners.SetCardBorder(this, 16);

            if (previewOnly)
            {
                ConfigurePreview(previewItemCount);
                return;
            }

            managerUsername = AddManagerUsername(out var usernameCaption);
            approvalError = new Label
            {
                Location = new Point(pinBox.Left, pinBox.Bottom + 5),
                Size = new Size(pinBox.Width, 34), Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(145, 52, 43), AccessibleName = "Validation message",
                UseCompatibleTextRendering = true
            };
            Controls.Add(approvalError);
            pin.MaxLength = 6;
            pin.KeyPress += (sender, args) =>
                args.Handled = !char.IsControl(args.KeyChar) && (args.KeyChar < '0' || args.KeyChar > '9');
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
            AcceptButton = approve;
            managerUsername.Connect(usernameCaption, approvalError, pin, UpdateApprovalState);
            ActiveControl = managerUsername;
            approve.Click += Approve_Click;
            UpdateApprovalState();
        }

        internal PosVoidDialog(string name, string code, string quantity, string unitPrice, string lineTotal)
            : this(previewOnly: true)
        {
            Text = title.Text = "Void this product?";
            description.Text = "Only the product below will be removed from sale #0148. All other items will remain in the sale.";
            productName.Text = name;
            productDetails.Text = $"{code} · {quantity} × {unitPrice}";
            productTotal.Text = lineTotal;
            productSummary.Show();

            const int summarySpace = 82;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height + summarySpace);
            foreach (Control field in new Control[] { reasonLabel, reasonBox, pinLabel, pinBox, keepSale, approve })
                field.Top += summarySpace;

            reason.Items.Clear();
            reason.Items.AddRange(new object[]
            {
                "Select a reason", "Incorrect item added", "Customer changed order",
                "Wrong quantity", "Duplicate item", "Other"
            });
            reason.SelectedIndex = 0;
            keepSale.Text = "Keep product";
            approve.Text = "Approve product void";
            keepSale.SetBounds(204, keepSale.Top, 116, 44);
            approve.SetBounds(328, approve.Top, 166, 44);
        }

        private void ConfigurePreview(int itemCount)
        {
            ClientSize = new Size(520, 398);
            description.Width = 468;
            string items = itemCount == 1 ? "1 item" : $"all {itemCount} items";
            description.Text = $"Sale #0148 is still open. Voiding it removes {items} and records the action in the audit trail. No payment has been taken.";

            foreach (Control control in new Control[] { eyebrow, title, description, reasonLabel, reason,
                pinLabel, pin, keepSale, approve })
            {
                var font = control.Font;
                control.Font = new Font("Poppins", font.SizeInPoints, font.Style);
            }

            reason.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            reason.Width = reasonBox.Width - 24;
            reason.DropDownStyle = ComboBoxStyle.DropDownList;
            reason.Items.AddRange(new object[]
            {
                "Select a reason", "Incorrect order", "Duplicate transaction",
                "Customer changed order", "Wrong items added", "Other"
            });
            reason.SelectedIndex = 0;
            reasonBox.TabIndex = 0;
            pinBox.TabIndex = 1;
            keepSale.TabIndex = 2;
            approve.TabIndex = 3;
            keepSale.SetBounds(280, 325, 96, 44);
            approve.SetBounds(384, 325, 110, 44);

            pin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pin.Width = pinBox.Width - 26;
            // A separate hint remains visible even when the native password field is masked.
            var pinHint = new Label
            {
                Text = "Enter manager PIN",
                Bounds = pin.Bounds,
                Anchor = pin.Anchor,
                Font = pin.Font,
                ForeColor = UiTheme.MutedBrown,
                BackColor = pin.BackColor
            };
            pinBox.Controls.Add(pinHint);
            pinHint.BringToFront();
            pinHint.Click += (sender, e) => pin.Focus();
            pin.Enter += (sender, e) => pinHint.Hide();
            pin.Leave += (sender, e) => pinHint.Visible = pin.TextLength == 0;
            reason.SelectedIndexChanged += (sender, e) => UpdateApprovalState();
            pin.TextChanged += (sender, e) => UpdateApprovalState();

            // Return only a UI result. The live confirmation keeps its own handler.
            approve.DialogResult = DialogResult.Yes;
            ActiveControl = reason;
            UpdateApprovalState();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                var parameters = base.CreateParams;
                if (previewOnly)
                    parameters.ClassStyle |= 0x00020000; // CS_DROPSHADOW
                return parameters;
            }
        }

        private ManagerUsernameInput AddManagerUsername(out LinkLabel caption)
        {
            const int fieldHeight = 70;
            const int errorHeight = 30;
            caption = new LinkLabel
            {
                Location = pinLabel.Location, Size = new Size(pinBox.Width, pinLabel.Height),
                ForeColor = pinLabel.ForeColor, LinkColor = UiTheme.AccentBrown, Font = pinLabel.Font,
                UseCompatibleTextRendering = true
            };
            var field = new Panel
            {
                Location = pinBox.Location, Size = pinBox.Size, BackColor = pinBox.BackColor, TabIndex = 1
            };
            var input = new ManagerUsernameInput
            {
                Location = pin.Location, Size = pin.Size,
                BackColor = pin.BackColor, Font = pin.Font
            };
            field.Controls.Add(input);
            ClientSize = new Size(ClientSize.Width, ClientSize.Height + fieldHeight + errorHeight);
            pinLabel.Top += fieldHeight;
            pinBox.Top += fieldHeight;
            keepSale.Top += fieldHeight + errorHeight;
            approve.Top += fieldHeight + errorHeight;
            reasonBox.TabIndex = 0;
            pinBox.TabIndex = 2;
            caption.TabIndex = 3;
            keepSale.TabIndex = 4;
            approve.TabIndex = 5;
            Controls.Add(caption);
            Controls.Add(field);
            roundedCorners.SetCardBorder(field, 8);
            return input;
        }

        public PosVoidDialog(string saleNumber, int itemCount) : this()
        {
            description.Text = saleNumber + " is still open. Voiding it removes all " + itemCount +
                (itemCount == 1 ? " item" : " items") +
                " and records the action in the audit trail. No payment has been taken.";
        }

        internal PosVoidDialog(string saleNumber, string itemName, int quantity) : this()
        {
            Text = title.Text = "Void this product?";
            description.Text = $"Remove {quantity} × {itemName} from {saleNumber}. Other items will remain in the sale.";
            keepSale.Text = "Keep product";
            approve.Text = "Approve product void";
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
            approvalError.Text = string.Empty;
            UpdateApprovalState();
        }

        private void UpdateApprovalState()
        {
            bool ready = reason.SelectedIndex > 0 && (previewOnly
                ? !string.IsNullOrWhiteSpace(pin.Text)
                : managerUsername.MatchedManager != null && PasswordHelper.IsManagerPin(pin.Text));
            approve.Enabled = ready;
            approve.BackColor = ready
                ? System.Drawing.Color.FromArgb(255, 216, 95)
                : System.Drawing.Color.FromArgb(238, 234, 226);
            approve.ForeColor = ready
                ? System.Drawing.Color.FromArgb(41, 37, 34)
                : System.Drawing.Color.FromArgb(109, 100, 91);
        }

        private async void Approve_Click(object sender, EventArgs e)
        {
            if (!approve.Enabled) return;
            try
            {
                var authorize = Authorize;
                if (authorize != null)
                {
                    string selectedReason = SelectedReason;
                    var manager = managerUsername.MatchedManager;
                    string managerPin = pin.Text;
                    string error = await ButtonLoading.RunAsync(approve, "Approving…", () => authorize(selectedReason, manager, managerPin));
                    if (error != null)
                    {
                        approvalError.Text = error;
                        pin.SelectAll();
                        pin.Focus();
                        return;
                    }
                }
                DialogResult = DialogResult.Yes;
            }
            catch (InvalidOperationException exception)
            {
                approvalError.Text = exception.Message;
                pin.SelectAll();
                pin.Focus();
            }
            catch (DbException)
            {
                approvalError.Text = "Could not save the void. Try again.";
            }
        }

    }
}
