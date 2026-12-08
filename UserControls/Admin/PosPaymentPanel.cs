using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class PosPaymentPanel : UserControl
    {
        public event EventHandler BackRequested;
        public event EventHandler ReceiptRequested;
        private readonly IList<PosCartLine> cartItems;
        private readonly string username;
        private readonly decimal cartSubtotal;
        private readonly decimal taxAmount;
        private readonly decimal totalAmount;
        private bool isCash = true;
        public PosSaleReceipt CompletedReceipt { get; private set; }

        public PosPaymentPanel() : this(true) { }
        public PosPaymentPanel(bool allowCard) : this(allowCard, null, "Cashier", 19m) { }

        public PosPaymentPanel(bool allowCard, IList<PosCartLine> cartItems, string username, decimal subtotal)
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            this.cartItems = cartItems ?? new List<PosCartLine>(); this.username = username;
            cartSubtotal = subtotal; taxAmount = Math.Round(subtotal * 0.08m, 2, MidpointRounding.AwayFromZero); totalAmount = subtotal + taxAmount;
           

            presetKey0.Text = "Exact · " + Money(totalAmount);
            presetKey1.Text = Money(Math.Ceiling(totalAmount / 5m) * 5m);
            presetKey2.Text = Money(Math.Ceiling(totalAmount / 10m) * 10m);
            presetKey3.Text = Money(Math.Ceiling(totalAmount / 50m) * 50m);
            presetKey0.BackColor = UiTheme.PrimaryYellow;
            amountInput.Text = Money(totalAmount);
            amountInput.TextChanged += (sender, args) => UpdateCashSummary();
            presetKey0.Click += (sender, args) => SelectPreset(totalAmount, presetKey0);
            presetKey1.Click += (sender, args) => SelectPreset(Math.Ceiling(totalAmount / 5m) * 5m, presetKey1);
            presetKey2.Click += (sender, args) => SelectPreset(Math.Ceiling(totalAmount / 10m) * 10m, presetKey2);
            presetKey3.Click += (sender, args) => SelectPreset(Math.Ceiling(totalAmount / 50m) * 50m, presetKey3);
            foreach (Button key in new[] { firstKey0, firstKey1, firstKey2, secondKey0, secondKey1, secondKey2, thirdKey0, thirdKey1, thirdKey2, fourthKey0, fourthKey1, fourthKey2 })
                key.Click += (sender, args) => EnterCashKey(key);
            amountInput.KeyPress += AmountInput_KeyPress;
            UpdateCashSummary();
        }

        private void BackClick(object sender, EventArgs e) => BackRequested?.Invoke(this, e);
        private void CompleteClick(object sender, EventArgs e)
        {
            try
            {
                decimal tendered = isCash ? ReadCashAmount() : totalAmount;
                CompletedReceipt = new PosSaleReceipt
                {
                    ReceiptNumber = "DEMO-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
                    CashierName = string.IsNullOrWhiteSpace(username) ? "Cashier" : username,
                    PaymentMethod = isCash ? "Cash" : "Card", PaidAt = DateTime.Now,
                    Subtotal = cartSubtotal, Tax = taxAmount, Total = totalAmount,
                    AmountTendered = tendered, Change = Math.Max(0m, tendered - totalAmount),
                    Items = new List<PosCartLine>(cartItems)
                };
                ReceiptRequested?.Invoke(this, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The sale could not be saved. No payment was completed.\n\n" + ex.Message, "Checkout failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SelectCash(object sender, EventArgs e) => SelectMethod(true);
        private void SelectCard(object sender, EventArgs e) => SelectMethod(false);

        private void SelectMethod(bool cashSelected)
        {
            isCash = cashSelected;
            cash.BackColor = cashSelected ? UiTheme.PrimaryYellow : Color.White;
           
            amountInput.Enabled = cashSelected;
            preset.Enabled = first.Enabled = second.Enabled = third.Enabled = fourth.Enabled = cashSelected;
            UpdateCashSummary();
        }

        private void SelectPreset(decimal amount, Button selected)
        {
            foreach (Button button in new[] { presetKey0, presetKey1, presetKey2, presetKey3 }) button.BackColor = button == selected ? UiTheme.PrimaryYellow : Color.White;
            amountInput.Text = Money(amount); amountInput.SelectionStart = amountInput.TextLength;
        }

        private void EnterCashKey(Button key)
        {
            string amount = amountInput.Text.Replace("$", string.Empty).Trim();
            string keyText = key.Name == "fourthKey2" ? "Backspace" : key.Text;
            if (keyText == "Backspace") { if (amount.Length > 0) amount = amount.Substring(0, amount.Length - 1); }
            else if (keyText == ".") { if (!amount.Contains(".")) amount = amount.Length == 0 ? "0." : amount + "."; }
            else if (keyText.Length == 1 && char.IsDigit(keyText[0])) amount += keyText;
            else return;
            amountInput.Text = amount.Length == 0 ? string.Empty : "$" + amount;
            amountInput.SelectionStart = amountInput.TextLength;
            foreach (Button button in new[] { presetKey0, presetKey1, presetKey2, presetKey3 }) button.BackColor = Color.White;
        }

        private void AmountInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') e.Handled = true;
            if (e.KeyChar == '.' && amountInput.Text.Contains(".")) e.Handled = true;
        }

        private decimal ReadCashAmount()
        {
            decimal.TryParse(amountInput.Text, NumberStyles.Currency, CultureInfo.GetCultureInfo("en-US"), out decimal amount);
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
        }

        private static string Money(decimal amount) => amount.ToString("C2", CultureInfo.GetCultureInfo("en-US"));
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
