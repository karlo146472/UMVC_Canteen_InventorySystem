using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class PosPaymentPanel : UserControl
    {
        public event EventHandler BackRequested;
        public event EventHandler ReceiptRequested;
        private readonly IList<PosCartLine> cartItems;
        private readonly string saleReference;
        private readonly decimal cartSubtotal;
        private readonly decimal taxAmount;
        private readonly decimal totalAmount;
        private readonly bool previewOnly;
        private bool isCash = true;
        private string presetCashText;
        public PosSaleReceipt CompletedReceipt { get; private set; }

        public PosPaymentPanel() : this(true) { }
        public PosPaymentPanel(bool allowCard) : this(allowCard, null, null, 0m) { }

        public PosPaymentPanel(bool allowCard, IList<PosCartLine> cartItems, string saleReference, decimal subtotal)
            : this(allowCard, cartItems, saleReference, subtotal, false, 0)
        {
        }

        internal PosPaymentPanel(decimal subtotal, int itemCount)
            : this(true, null, "Sale #0148", subtotal, true, itemCount)
        {
        }

        private PosPaymentPanel(bool allowCard, IList<PosCartLine> cartItems, string saleReference,
            decimal subtotal, bool previewOnly, int itemCount)
        {
            this.previewOnly = previewOnly;
            InitializeComponent();
            ApplyCornerRadiusSettings();
            this.cartItems = cartItems ?? new List<PosCartLine>(); this.saleReference = saleReference;
            cartSubtotal = subtotal; taxAmount = CanteenStore.SaleTax(subtotal); totalAmount = subtotal + taxAmount;
           

            if (previewOnly)
                ConfigurePreview(itemCount);

            decimal firstPreset = previewOnly ? 25m : Math.Ceiling(totalAmount / 5m) * 5m;
            decimal secondPreset = previewOnly ? 30m : Math.Ceiling(totalAmount / 10m) * 10m;
            decimal thirdPreset = previewOnly ? 50m : Math.Ceiling(totalAmount / 50m) * 50m;
            presetKey0.Text = "Exact · " + Money(totalAmount);
            presetKey1.Text = Money(firstPreset);
            presetKey2.Text = Money(secondPreset);
            presetKey3.Text = Money(thirdPreset);
            if (previewOnly)
                SelectPreset(firstPreset, presetKey1);
            else
                SelectPreset(totalAmount, presetKey0);
            amountInput.TextChanged += (sender, args) =>
            {
                if (amountInput.Text != presetCashText)
                {
                    presetCashText = null;
                    HighlightPreset(null);
                }
                UpdateCashSummary();
            };
            presetKey0.Click += (sender, args) => SelectPreset(totalAmount, presetKey0);
            presetKey1.Click += (sender, args) => SelectPreset(firstPreset, presetKey1);
            presetKey2.Click += (sender, args) => SelectPreset(secondPreset, presetKey2);
            presetKey3.Click += (sender, args) => SelectPreset(thirdPreset, presetKey3);
            foreach (Button key in new[] { firstKey0, firstKey1, firstKey2, secondKey0, secondKey1, secondKey2, thirdKey0, thirdKey1, thirdKey2, fourthKey0, fourthKey1, fourthKey2 })
                key.Click += (sender, args) => EnterCashKey(key == fourthKey2 ? '\b' : key.Text[0]);
            amountInput.KeyPress += AmountInput_KeyPress;
            UpdateCashSummary();
        }

        private void ConfigurePreview(int itemCount)
        {
            // Reposition the existing payment controls inside the modal frame.
            SuspendLayout();
            breadcrumb.Hide();
            header.Height = 102;
            header.Controls.Add(title);
            title.Location = new Point(28, 16);
            header.Controls.Add(subtitle);
            subtitle.SetBounds(28, 59, 710, 30);
            paymentHeaderRule.Show();
            closePayment.Show();

            columns.Top = 126;
            columns.Height = 490;
            entry.Top = 0;
            summary.Top = 0;
            change.Top = summary.Bottom + 16;
            card.Show();
            roundedCorners.SetCornerRadius(card, 9);

            paymentFooter.Controls.Add(back);
            back.Location = new Point(28, 16);
            paymentFooter.Controls.Add(complete);
            complete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            complete.SetBounds(846, 16, 340, 49);
            paymentFooter.Show();
            AutoScrollMinSize = new Size(850, 716);
            summaryMeta.Text = $"Sale #0148 · {itemCount} {(itemCount == 1 ? "item" : "items")}";

            foreach (Control control in new Control[] { title, subtitle, methodLabel, cash, amountLabel, amountInput,
                presetKey0, presetKey1, presetKey2, presetKey3, back, complete, summaryTitle, summaryMeta,
                subtotal, tax, due, subtotalValue, taxValue, dueValue, received, receivedValue, owed, owedValue,
                changeDue, changeValue })
            {
                var font = control.Font;
                control.Font = new Font("Poppins", font.SizeInPoints, font.Style);
            }
            ResumeLayout();
        }

        private void BackClick(object sender, EventArgs e) => BackRequested?.Invoke(this, e);
        private void CompleteClick(object sender, EventArgs e)
        {
            if (previewOnly)
            {
                ReceiptRequested?.Invoke(this, e);
                return;
            }

            try
            {
                decimal tendered = isCash ? ReadCashAmount() : totalAmount;

                CompletedReceipt = CanteenStore.FinishSale(saleReference, cartItems, isCash ? "Cash" : "Card", tendered);
                ReceiptRequested?.Invoke(this, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The sale could not be confirmed. Check sales history before repeating a payment.\n\n" + ex.Message, "Checkout failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SelectCash(object sender, EventArgs e) => SelectMethod(true);
        private void SelectCard(object sender, EventArgs e) => SelectMethod(false);

        private void SelectMethod(bool cashSelected)
        {
            isCash = cashSelected;
            cash.BackColor = cashSelected ? UiTheme.PrimaryYellow : Color.White;
            if (previewOnly)
            {
                cash.FlatAppearance.BorderSize = cashSelected ? 0 : 1;
                card.FlatAppearance.BorderSize = cashSelected ? 1 : 0;
                card.BackColor = cashSelected ? Color.White : UiTheme.PrimaryYellow;
                amountLabel.Text = cashSelected ? "Cash received" : "Card payment";
                amountInput.Visible = cashSelected;
                received.Text = cashSelected ? "Cash received" : "Card amount";
            }
           
            amountInput.Enabled = cashSelected;
            preset.Enabled = first.Enabled = second.Enabled = third.Enabled = fourth.Enabled = cashSelected;
            UpdateCashSummary();
        }

        private void SelectPreset(decimal amount, Button selected)
        {
            presetCashText = Money(amount);
            amountInput.Text = presetCashText;
            amountInput.SelectionStart = amountInput.TextLength;
            HighlightPreset(selected);
        }

        private void HighlightPreset(Button selected)
        {
            foreach (Button button in new[] { presetKey0, presetKey1, presetKey2, presetKey3 })
                button.BackColor = button == selected ? UiTheme.PrimaryYellow : Color.White;
        }

        internal void FocusCashInput()
        {
            amountInput.Focus();
            amountInput.SelectAll();
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (!isCash || (keyData & Keys.Modifiers) != Keys.None)
                return base.ProcessCmdKey(ref message, keyData);

            char key;
            if (keyData >= Keys.D0 && keyData <= Keys.D9)
                key = (char)('0' + (keyData - Keys.D0));
            else if (keyData >= Keys.NumPad0 && keyData <= Keys.NumPad9)
                key = (char)('0' + (keyData - Keys.NumPad0));
            else if (keyData == Keys.OemPeriod || keyData == Keys.Decimal)
                key = '.';
            else if (keyData == Keys.Back)
                key = '\b';
            else if (keyData == Keys.Delete)
                key = '\u007f';
            else
                return base.ProcessCmdKey(ref message, keyData);

            EnterCashKey(key);
            return true;
        }

        private void EnterCashKey(char key)
        {
            if (!isCash) return;

            string text = amountInput.Text;
            string entry = UnformatCash(text);
            int start = entry.Length;
            int end = start;
            if (text == presetCashText && (!previewOnly || (key != '\b' && key != '\u007f')))
            {
                // The first manual key starts the cash amount over from a preset.
                start = 0;
            }
            else if (amountInput.Focused)
            {
                int caret = amountInput.SelectionStart;
                start = UnformatCash(text.Substring(0, caret)).Length;
                end = UnformatCash(text.Substring(0, caret + amountInput.SelectionLength)).Length;
            }

            bool backspace = key == '\b';
            bool delete = key == '\u007f';
            if (start == end && backspace && start > 0) start--;
            if (start == end && delete && end < entry.Length) end++;
            string replacement = backspace || delete ? string.Empty : key.ToString();
            string updated = entry.Remove(start, end - start).Insert(start, replacement);
            int position = start + replacement.Length;
            if (updated.StartsWith(".", StringComparison.Ordinal))
            {
                updated = "0" + updated;
                position++;
            }
            if (!IsCashEntry(updated)) return;

            presetCashText = null;
            HighlightPreset(null);
            amountInput.Text = updated.Length == 0 ? string.Empty : Peso.Symbol + updated;
            amountInput.SelectionStart = updated.Length == 0 ? 0 : position + Peso.Symbol.Length;
        }

        private static string UnformatCash(string text) => text.Replace(Peso.Symbol, string.Empty).Replace(",", string.Empty).Trim();

        private static bool IsCashEntry(string text)
        {
            int wholeDigits = 0;
            int cents = 0;
            bool afterDecimal = false;
            foreach (char character in text)
            {
                if (character == '.' && !afterDecimal) afterDecimal = true;
                else if (character < '0' || character > '9') return false;
                else if (afterDecimal) cents++;
                else wholeDigits++;
            }
            return wholeDigits <= 12 && cents <= 2;
        }

        private void AmountInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\b' || e.KeyChar == '.' || (e.KeyChar >= '0' && e.KeyChar <= '9'))
            {
                EnterCashKey(e.KeyChar);
                e.Handled = true;
            }
            else if (!char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private decimal ReadCashAmount()
        {
            decimal.TryParse(amountInput.Text, NumberStyles.Currency, Peso.Culture, out decimal amount);
            return amount;
        }

        private void UpdateCashSummary()
        {
            decimal receivedAmount = isCash ? ReadCashAmount() : totalAmount;
            decimal delta = receivedAmount - totalAmount;
            subtotalValue.Text = Money(cartSubtotal); taxValue.Text = Money(taxAmount); dueValue.Text = Money(totalAmount);
            receivedValue.Text = Money(receivedAmount); owedValue.Text = "−" + Money(totalAmount);
            if (delta >= 0)
            {
                changeDue.Text = "Change due"; changeValue.Text = Money(delta);
                changeDue.ForeColor = changeValue.ForeColor = Color.FromArgb(36, 101, 72);
            }
            else
            {
                changeDue.Text = "Amount remaining"; changeValue.Text = Money(Math.Abs(delta));
                changeDue.ForeColor = changeValue.ForeColor = Color.FromArgb(156, 69, 28);
            }
            complete.Enabled = !isCash || receivedAmount >= totalAmount;
            if (previewOnly)
                complete.BackColor = complete.Enabled ? UiTheme.PrimaryYellow : Color.FromArgb(238, 234, 226);
        }

        private static string Money(decimal amount) => amount.ToString("C2", Peso.Culture);
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(entry, 16);
            roundedCorners.SetCornerRadius(cash, 9);
            roundedCorners.SetCornerRadius(amount, 10);
            roundedCorners.SetCornerRadius(presetKey0, 9);
            roundedCorners.SetCornerRadius(presetKey1, 9);
            roundedCorners.SetCornerRadius(presetKey2, 9);
            roundedCorners.SetCornerRadius(presetKey3, 9);
            roundedCorners.SetCornerRadius(firstKey0, 9);
            roundedCorners.SetCornerRadius(firstKey1, 9);
            roundedCorners.SetCornerRadius(firstKey2, 9);
            roundedCorners.SetCornerRadius(secondKey0, 9);
            roundedCorners.SetCornerRadius(secondKey1, 9);
            roundedCorners.SetCornerRadius(secondKey2, 9);
            roundedCorners.SetCornerRadius(thirdKey0, 9);
            roundedCorners.SetCornerRadius(thirdKey1, 9);
            roundedCorners.SetCornerRadius(thirdKey2, 9);
            roundedCorners.SetCornerRadius(fourthKey0, 9);
            roundedCorners.SetCornerRadius(fourthKey1, 9);
            roundedCorners.SetCornerRadius(fourthKey2, 9);
            roundedCorners.SetCornerRadius(back, 9);
            roundedCorners.SetCornerRadius(summary, 16);
            roundedCorners.SetCornerRadius(change, 16);
            roundedCorners.SetCornerRadius(complete, 9);
        }
    }
}
