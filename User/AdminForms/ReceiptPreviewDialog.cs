using System;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    internal sealed class ReceiptPreviewDialog : Form
    {
        private static readonly Font StoreFont = new Font("Segoe UI", 18f, FontStyle.Bold);
        private static readonly Font TotalFont = new Font("Segoe UI", 10f, FontStyle.Bold);
        private readonly TableLayoutPanel paper;

        internal ReceiptPreviewDialog(PosSaleReceipt receipt)
        {
            Text = "Receipt · " + receipt.ReceiptNumber;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(450, 570);
            BackColor = UiTheme.InputBackground;
            ForeColor = UiTheme.PrimaryDark;
            Font = new Font("Segoe UI", 10f);

            var viewport = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
            paper = new TableLayoutPanel
            {
                Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(24, 16, 24, 20), ColumnCount = 2, GrowStyle = TableLayoutPanelGrowStyle.AddRows
            };
            paper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60f));
            paper.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
            viewport.Controls.Add(paper);
            Controls.Add(viewport);

            paper.SuspendLayout();
            AddFullWidth(new PictureBox
            {
                Image = Properties.Resources.ReceiptBrand, Height = 48,
                SizeMode = PictureBoxSizeMode.Zoom, TabStop = false
            });
            var store = CreateLabel("UMVC Canteen", ContentAlignment.MiddleCenter);
            store.Font = StoreFont;
            AddFullWidth(store);
            var title = CreateLabel("SALES RECEIPT  ·  " + receipt.PaidAt.ToString("dd MMM yyyy  ·  h:mm tt", Peso.Culture),
                ContentAlignment.MiddleCenter);
            title.ForeColor = UiTheme.AccentBrown;
            AddFullWidth(title);
            AddDivider();

            AddLine("Receipt", receipt.ReceiptNumber, copyable: true);
            AddLine("Cashier", receipt.CashierName, copyable: true);
            AddDivider();
            foreach (var item in receipt.Items)
                AddLine(ProductUnits.FormatQuantity(item.Quantity, item.Product.UnitOfMeasurement) + " × " + item.Product.ProductName, Money(item.LineTotal));
            AddDivider();

            AddLine("Subtotal", Money(receipt.Subtotal));
            AddLine("Sales tax", Money(receipt.Tax));
            AddLine("Total", Money(receipt.Total), TotalFont);
            AddLine(receipt.PaymentMethod == "Cash" ? "Cash received" : "Card payment", Money(receipt.AmountTendered));
            AddLine("Change", Money(receipt.Change));
            AddDivider();
            var footer = CreateLabel("Thank you for purchasing", ContentAlignment.MiddleCenter);
            footer.ForeColor = UiTheme.MutedBrown;
            AddFullWidth(footer);
            paper.ResumeLayout(false);
            ContentOverflow.EnableFor(this);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            int frameHeight = Height - ClientSize.Height;
            int availableHeight = Screen.FromControl(Owner ?? this).WorkingArea.Height - frameHeight - LogicalToDeviceUnits(32);
            int paperHeight = paper.GetPreferredSize(new Size(ClientSize.Width, 0)).Height;
            ClientSize = new Size(ClientSize.Width, Math.Min(paperHeight, availableHeight));
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData != Keys.Escape) return base.ProcessDialogKey(keyData);
            Close();
            return true;
        }

        private static string Money(decimal value) => value.ToString("C2", Peso.Culture);

        private static Label CreateLabel(string text, ContentAlignment alignment) => new Label
        {
            Text = text, TextAlign = alignment, AutoSize = true, Dock = DockStyle.Fill,
            UseMnemonic = false, Margin = new Padding(0, 5, 0, 5)
        };

        private void AddLine(string label, string value, Font font = null, bool copyable = false)
        {
            int row = paper.RowCount++;
            paper.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var labelCell = CreateLabel(label, ContentAlignment.MiddleLeft);
            Control valueCell = copyable
                ? (Control)new TextBox
                {
                    Name = label == "Receipt" ? "receiptNumber" : "cashierName",
                    AccessibleName = label == "Receipt" ? "Receipt number" : label,
                    Text = value, ReadOnly = true, BorderStyle = BorderStyle.None,
                    BackColor = UiTheme.InputBackground, Dock = DockStyle.Fill, Margin = new Padding(0, 5, 0, 5)
                }
                : CreateLabel(value, ContentAlignment.MiddleRight);
            labelCell.Margin = new Padding(0, 5, 12, 5);
            if (font != null)
                labelCell.Font = valueCell.Font = font;
            paper.Controls.Add(labelCell, 0, row);
            paper.Controls.Add(valueCell, 1, row);
        }

        private void AddDivider() => AddFullWidth(new Panel
        {
            Height = 1, Margin = new Padding(0, 8, 0, 8), BackColor = UiTheme.InputBorder
        });

        private void AddFullWidth(Control control)
        {
            int row = paper.RowCount++;
            paper.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            control.Dock = DockStyle.Fill;
            paper.Controls.Add(control, 0, row);
            paper.SetColumnSpan(control, 2);
        }
    }
}
