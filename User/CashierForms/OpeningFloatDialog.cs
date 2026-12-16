using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.CashierForms
{
    internal sealed class OpeningFloatDialog : Form
    {
        private readonly Container components = new Container();
        private readonly TextBox amount;
        private readonly Button submit;
        private readonly Label error;

        internal OpeningFloatDialog(DateTime date)
        {
            Text = "Enter opening float";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ShowInTaskbar = false;
            MinimizeBox = MaximizeBox = false;
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(470, 252);
            BackColor = UiTheme.InputBackground;
            ForeColor = UiTheme.PrimaryDark;
            Font = new Font("Segoe UI", 10f);

            var detail = new Label
            {
                Text = $"Enter the cash in the register before taking payments for {date:dd MMM yyyy}. If the drawer is empty, enter 0.",
                Bounds = new Rectangle(24, 22, 422, 54)
            };
            var caption = new Label
            {
                Text = "Opening float (₱) *",
                Bounds = new Rectangle(24, 84, 422, 23)
            };
            var field = new Panel
            {
                BackColor = UiTheme.MainBackground,
                Bounds = new Rectangle(24, 109, 422, 40)
            };
            amount = new TextBox
            {
                AccessibleName = caption.Text,
                Bounds = new Rectangle(11, 9, 400, 23),
                BorderStyle = BorderStyle.None,
                BackColor = field.BackColor,
                MaxLength = 24
            };
            field.Controls.Add(amount);
            error = new Label
            {
                AccessibleRole = AccessibleRole.Alert,
                ForeColor = Color.FromArgb(145, 52, 43),
                Bounds = new Rectangle(24, 157, 422, 36)
            };
            var cancel = new Button
            {
                Text = "Cancel",
                Bounds = new Rectangle(190, 196, 86, 40),
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            submit = new Button
            {
                Text = "Open register",
                Bounds = new Rectangle(286, 196, 160, 40),
                FlatStyle = FlatStyle.Flat,
                BackColor = UiTheme.PrimaryYellow
            };
            submit.FlatAppearance.BorderSize = 0;
            submit.Click += async (sender, args) =>
            {
                if (!Peso.TryParseProductPrice(amount.Text, out decimal openingFloat))
                {
                    error.Text = "Enter a nonnegative amount with up to two decimal places.";
                    amount.Focus();
                    return;
                }
                try
                {
                    await ButtonLoading.RunAsync(submit, "Saving…", () => CanteenStore.RecordOpeningFloat(date, openingFloat));
                    DialogResult = DialogResult.OK;
                }
                catch (Exception exception)
                {
                    MessageBox.Show(this, exception.Message, "Opening float could not be saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            amount.TextChanged += (sender, args) => error.Text = string.Empty;

            Controls.AddRange(new Control[] { detail, caption, field, error, cancel, submit });
            var corners = new RoundedCorners(components);
            corners.SetCardBorder(field, 8);
            corners.SetCornerRadius(cancel, 8);
            corners.SetCornerRadius(submit, 8);
            AcceptButton = submit;
            CancelButton = cancel;
            ActiveControl = amount;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) components.Dispose();
            base.Dispose(disposing);
        }
    }
}
