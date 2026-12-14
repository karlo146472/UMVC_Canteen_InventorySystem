using System;
using System.ComponentModel;
using System.Data.Common;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    internal sealed class ManagerPinDialog : Form
    {
        private readonly Container components = new Container();
        private readonly TextBox account;
        private readonly TextBox pin;
        private readonly TextBox confirmation;
        private readonly Button submitButton;
        private readonly Label error;
        private readonly Action<string, string> submit;
        private readonly bool setup;

        internal ManagerPinDialog(Action<string, string> save)
            : this("Set manager PIN", "Choose a six-digit PIN to authorize sale voids and refunds.",
                "Save PIN", save, true) { }

        internal ManagerPinDialog(string title, string detail, string buttonText, Action<string, string> approve)
            : this(title, detail, buttonText, approve, false) { }

        private ManagerPinDialog(string title, string detail, string buttonText, Action<string, string> submit, bool setup)
        {
            this.submit = submit ?? throw new ArgumentNullException(nameof(submit));
            this.setup = setup;
            Text = title;
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            BackColor = UiTheme.InputBackground;
            ForeColor = UiTheme.PrimaryDark;
            Font = new Font("Segoe UI", 10f);
            ClientSize = new Size(500, setup ? 460 : 390);

            var corners = new RoundedCorners(components);
            corners.SetCornerRadius(this, 16);
            Controls.Add(NewLabel(setup ? "ACCOUNT SETTINGS" : "MANAGER AUTHORIZATION", 24, 20, 9f,
                FontStyle.Bold, UiTheme.AccentBrown));
            Controls.Add(NewLabel(title, 44, 42, 21f, FontStyle.Bold, UiTheme.PrimaryDark));
            Controls.Add(new TextBox
            {
                Location = new Point(26, 89), Size = new Size(448, 49), AccessibleName = "Approval details",
                Text = detail, Font = new Font(Font.FontFamily, 10.5f), ForeColor = UiTheme.MutedBrown,
                BackColor = UiTheme.InputBackground, BorderStyle = BorderStyle.None,
                ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Vertical
            });

            account = AddInput(corners, setup ? "Current password" : "Manager username", 146, 0, setup, false);
            pin = AddInput(corners, setup ? "New manager PIN" : "Manager PIN", 216, 1, true, true);
            if (setup) confirmation = AddInput(corners, "Confirm manager PIN", 286, 2, true, true);

            error = NewLabel(string.Empty, ClientSize.Height - 98, 31, 9.5f, FontStyle.Regular, Color.FromArgb(145, 52, 43));
            error.AccessibleName = "Validation message";
            Controls.Add(error);

            var cancel = NewButton("Cancel", 252, 86, false);
            cancel.DialogResult = DialogResult.Cancel;
            cancel.TabIndex = 3;
            submitButton = NewButton(buttonText, 348, 126, true);
            submitButton.TabIndex = 4;
            submitButton.Click += Submit;
            foreach (var button in new[] { cancel, submitButton })
            {
                Controls.Add(button);
                corners.SetCornerRadius(button, 8);
            }
            CancelButton = cancel;
            AcceptButton = submitButton;
            ActiveControl = account;
            UpdateSubmitState();
        }

        private Label NewLabel(string text, int top, int height, float size, FontStyle style, Color color) =>
            new Label
            {
                Location = new Point(26, top), Size = new Size(448, height), Text = text,
                Font = new Font(Font.FontFamily, size, style), ForeColor = color, UseCompatibleTextRendering = true
            };

        private TextBox AddInput(RoundedCorners corners, string label, int top, int tabIndex, bool masked, bool numeric)
        {
            Controls.Add(NewLabel(label, top, 23, 10f, FontStyle.Bold, UiTheme.PrimaryDark));
            var field = new Panel
            {
                Location = new Point(26, top + 24), Size = new Size(448, 42),
                BackColor = UiTheme.MainBackground, TabIndex = tabIndex
            };
            var input = new TextBox
            {
                AccessibleName = label, BorderStyle = BorderStyle.None, Location = new Point(12, 11),
                Size = new Size(424, 24), ForeColor = UiTheme.PrimaryDark, BackColor = UiTheme.MainBackground,
                UseSystemPasswordChar = masked, MaxLength = numeric ? 6 : 256
            };
            if (numeric)
                input.KeyPress += (sender, args) =>
                    args.Handled = !char.IsControl(args.KeyChar) && (args.KeyChar < '0' || args.KeyChar > '9');
            input.TextChanged += (sender, args) =>
            {
                error.Text = string.Empty;
                UpdateSubmitState();
            };
            field.Controls.Add(input);
            Controls.Add(field);
            corners.SetCornerRadius(field, 8);
            return input;
        }

        private Button NewButton(string text, int left, int width, bool primary)
        {
            var button = new Button
            {
                Text = text, Location = new Point(left, ClientSize.Height - 66), Size = new Size(width, 42),
                BackColor = primary ? UiTheme.PrimaryYellow : UiTheme.InputBackground,
                ForeColor = UiTheme.PrimaryDark, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderColor = UiTheme.InputBorder;
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            return button;
        }

        private void UpdateSubmitState()
        {
            bool ready = (setup ? account.Text.Length > 0 : !string.IsNullOrWhiteSpace(account.Text)) &&
                PasswordHelper.IsManagerPin(pin.Text) && (!setup || PasswordHelper.IsManagerPin(confirmation.Text));
            submitButton.Enabled = ready;
            submitButton.BackColor = ready ? UiTheme.PrimaryYellow : Color.FromArgb(238, 234, 226);
        }

        private void Submit(object sender, EventArgs args)
        {
            if (!submitButton.Enabled) return;
            if (setup && !string.Equals(pin.Text, confirmation.Text, StringComparison.Ordinal))
            {
                error.Text = "The PINs do not match.";
                confirmation.SelectAll();
                confirmation.Focus();
                return;
            }

            try
            {
                submit(setup ? account.Text : account.Text.Trim(), pin.Text);
                DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException exception)
            {
                error.Text = exception.Message;
                var input = setup ? account : pin;
                input.SelectAll();
                input.Focus();
            }
            catch (DbException)
            {
                error.Text = "Could not reach the database or save the change. Try again.";
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) components.Dispose();
            base.Dispose(disposing);
        }
    }
}
