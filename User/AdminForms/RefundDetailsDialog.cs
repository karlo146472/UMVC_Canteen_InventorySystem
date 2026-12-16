using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    internal sealed class RefundDetailsDialog : Form
    {
        private const string OtherReason = "Other";
        private readonly Container components = new Container();
        private readonly ComboBox reason;
        private readonly TextBox otherReason;
        private readonly Label otherLabel;
        private readonly Panel otherField;
        private readonly Label stockLabel;
        private readonly ComboBox stock;
        private readonly Button cancel;
        private readonly Button continueButton;

        internal string SelectedReason => Equals(reason.SelectedItem, OtherReason)
            ? otherReason.Text.Trim()
            : reason.SelectedIndex > 0 ? (string)reason.SelectedItem : string.Empty;

        internal bool Restock => stock.SelectedIndex == 1;

        internal RefundDetailsDialog(string receiptNumber, string amount)
        {
            Text = "Full refund";
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            BackColor = UiTheme.InputBackground;
            ForeColor = UiTheme.PrimaryDark;
            Font = new Font("Segoe UI", 10f);
            ClientSize = new Size(500, 363);

            var corners = new RoundedCorners(components);
            corners.SetCardBorder(this, 16);
            AddLabel(Text, 23, 39, 21f, FontStyle.Bold);
            var summary = new TextBox
            {
                AccessibleName = "Receipt number and refund amount", ReadOnly = true,
                Location = new Point(26, 81), Size = new Size(448, 28),
                Font = new Font(Font.FontFamily, 11f, FontStyle.Bold), BackColor = UiTheme.MainBackground,
                Text = receiptNumber + "  ·  " + amount
            };
            Controls.Add(summary);
            var note = AddLabel("Return the payment to the customer before approving the refund.", 126, 27, 9.5f);
            note.ForeColor = UiTheme.MutedBrown;

            AddLabel("Refund reason *", 165, 21, 10f, FontStyle.Bold);
            reason = AddChoice("Refund reason", 190, 0, "Select a reason",
                "Customer changed mind", "Wrong item sold", "Duplicate sale", "Pricing error",
                "Damaged or expired item", OtherReason);

            otherLabel = AddLabel("Specify the reason *", 232, 21, 10f, FontStyle.Bold);
            otherField = new Panel
            {
                Location = new Point(26, 256), Size = new Size(448, 36),
                BackColor = UiTheme.MainBackground, TabIndex = 1
            };
            otherReason = new TextBox
            {
                AccessibleName = "Specify the reason", Location = new Point(10, 8), Width = 428,
                MaxLength = 255, BorderStyle = BorderStyle.None, BackColor = UiTheme.MainBackground
            };
            otherField.Controls.Add(otherReason);
            Controls.Add(otherField);
            corners.SetCardBorder(otherField, 8);

            stockLabel = AddLabel("Returned items", 232, 21, 10f, FontStyle.Bold);
            stock = AddChoice("Returned items", 256, 2, "Choose how to handle stock",
                "Return items to sellable stock", "Do not return items to stock");

            cancel = AddButton(corners, "Cancel", 218, 90, 3);
            cancel.BackColor = UiTheme.InputBackground;
            cancel.DialogResult = DialogResult.Cancel;
            continueButton = AddButton(corners, "Continue to approval", 320, 154, 4);
            continueButton.DialogResult = DialogResult.OK;
            CancelButton = cancel;
            AcceptButton = continueButton;
            ActiveControl = reason;

            reason.SelectedIndexChanged += (sender, args) => UpdateReasonLayout();
            stock.SelectedIndexChanged += (sender, args) => UpdateContinueState();
            otherReason.TextChanged += (sender, args) => UpdateContinueState();
            UpdateReasonLayout();
        }

        private Label AddLabel(string text, int top, int height, float size, FontStyle style = FontStyle.Regular)
        {
            var label = new Label
            {
                Text = text, Location = new Point(26, top), Size = new Size(448, height),
                Font = new Font(Font.FontFamily, size, style), TextAlign = ContentAlignment.MiddleLeft
            };
            Controls.Add(label);
            return label;
        }

        private ComboBox AddChoice(string label, int top, int tabIndex, params string[] choices)
        {
            var input = new SearchableComboBox
            {
                AccessibleName = label, Location = new Point(26, top), Width = 448, TabIndex = tabIndex,
                DropDownStyle = ComboBoxStyle.DropDownList, BackColor = UiTheme.MainBackground,
                ForeColor = UiTheme.PrimaryDark, FlatStyle = FlatStyle.Flat
            };
            input.Items.AddRange(choices);
            input.SelectedIndex = 0;
            Controls.Add(input);
            return input;
        }

        private Button AddButton(RoundedCorners corners, string text, int left, int width, int tabIndex)
        {
            var button = new Button
            {
                Text = text, Location = new Point(left, 304), Size = new Size(width, 38), TabIndex = tabIndex,
                FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderColor = UiTheme.InputBorder;
            Controls.Add(button);
            corners.SetCornerRadius(button, 8);
            return button;
        }

        private void UpdateReasonLayout()
        {
            bool isOther = Equals(reason.SelectedItem, OtherReason);
            int extraHeight = isOther ? otherField.Bottom - otherLabel.Top : 0;
            stockLabel.Top = otherLabel.Top + extraHeight;
            stock.Top = otherField.Top + extraHeight;
            cancel.Top = continueButton.Top = stock.Bottom + otherField.Height / 2;
            ClientSize = new Size(ClientSize.Width, continueButton.Bottom + otherLabel.Height);
            otherLabel.Visible = otherField.Visible = isOther;
            UpdateContinueState();
        }

        private void UpdateContinueState()
        {
            continueButton.Enabled = SelectedReason.Length > 0 && stock.SelectedIndex > 0;
            continueButton.BackColor = continueButton.Enabled ? UiTheme.PrimaryYellow : UiTheme.MainBackground;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) components.Dispose();
            base.Dispose(disposing);
        }
    }
}
