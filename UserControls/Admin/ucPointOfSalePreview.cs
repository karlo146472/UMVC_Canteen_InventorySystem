using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucPointOfSalePreview : UserControl
    {
        private int demoItemCount;
        private readonly List<DemoCartItem> demoCart = new List<DemoCartItem>();
        private readonly int defaultCartTop;


        public ucPointOfSalePreview()
        {
            InitializeComponent();
            defaultCartTop = cartItems.Top;

            // The register-ready screen uses a fixed catalog for both roles.
            var products = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                BackColor = Color.FromArgb(224, 221, 214),
                Margin = Padding.Empty
            };
            products.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            for (int row = 0; row < products.RowCount; row++)
                products.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / products.RowCount));

            AddSampleRow(products, new DemoCartItem("Iced Coffee", "DRK-101", 4.50m, 36, 2,
                cartItem1, cartItem1Name, cartItem1Unit, cartItem1Total, cartItem1QuantityValue, cartItem1QuantityMinus, cartItem1QuantityPlus, cartItem1Remove),
                "Drinks", "36", Properties.Resources.PosCupIcon, true);
            AddSampleRow(products, new DemoCartItem("Sea Salt Chips", "SNK-204", 6.75m, 24, 1,
                cartItem2, cartItem2Name, cartItem2Unit, cartItem2Total, cartItem2QuantityValue, cartItem2QuantityMinus, cartItem2QuantityPlus, cartItem2Remove),
                "Snacks", "24", Properties.Resources.PosBagIcon, false);
            AddSampleRow(products, new DemoCartItem("Butter Croissant", "BKY-301", 3.25m, 12, 1,
                cartItem3, cartItem3Name, cartItem3Unit, cartItem3Total, cartItem3QuantityValue, cartItem3QuantityMinus, cartItem3QuantityPlus, cartItem3Remove),
                "Bakery", "12", Properties.Resources.PosBreadIcon, true);
            AddSampleRow(products, new DemoCartItem("Fresh Milk", "ESS-412", 3.80m, 18, 0,
                cartItem4, cartItem4Name, cartItem4Unit, cartItem4Total, cartItem4QuantityValue, cartItem4QuantityMinus, cartItem4QuantityPlus, cartItem4Remove),
                "Essentials", "18", Properties.Resources.PosMilkIcon, false);
            AddSampleRow(products, new DemoCartItem("Sparkling Water", "DRK-115", 2.40m, 30, 0,
                cartItem5, cartItem5Name, cartItem5Unit, cartItem5Total, cartItem5QuantityValue, cartItem5QuantityMinus, cartItem5QuantityPlus, cartItem5Remove),
                "Drinks", "30", Properties.Resources.PosCupIcon, true);
            AddSampleRow(products, new DemoCartItem("Oat Cookies", "SNK-426", 4.20m, 5, 0,
                cartItem6, cartItem6Name, cartItem6Unit, cartItem6Total, cartItem6QuantityValue, cartItem6QuantityMinus, cartItem6QuantityPlus, cartItem6Remove),
                "Snacks", "5 left", Properties.Resources.PosBagIcon, false);

            results.Controls.Add(products);
            products.BringToFront();

            search.Paint += PaintCardBorder;
            results.Paint += PaintCardBorder;
            sale.Paint += PaintCardBorder;
            refund.Click += OpenRefundReview;
            takePayment.Click += OpenPaymentPreview;
            voidSale.Click += OpenVoidSale;
            RefreshDemoCart();
        }

        private void OpenPaymentPreview(object sender, System.EventArgs e)
        {
            if (demoItemCount == 0)
                return;

            var owner = FindForm();
            var workArea = Screen.FromControl(this).WorkingArea;
            using (var dialog = new Form
            {
                Text = "Take payment",
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                ClientSize = new Size(System.Math.Min(1020, workArea.Width - 24),
                    System.Math.Min(716, workArea.Height - 24))
            })
            {
                var payment = new PosPaymentPanel(ParsePreviewAmount(subtotalAmount.Text), demoItemCount)
                {
                    Dock = DockStyle.Fill
                };
                dialog.Controls.Add(payment);
                payment.BackRequested += (source, args) => dialog.Close();
                payment.ReceiptRequested += (source, args) => dialog.DialogResult = DialogResult.OK;
                roundedCorners.SetCornerRadius(dialog, 16);
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, dialog) != DialogResult.OK)
                    return;
            }

            using (var dialog = new Form
            {
                Text = "Sale complete",
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterParent,
                ShowInTaskbar = false,
                ClientSize = new Size(System.Math.Min(1020, workArea.Width - 24),
                    System.Math.Min(821, workArea.Height - 24))
            })
            {
                var receipt = new PosReceiptPanel(previewOnly: true) { Dock = DockStyle.Fill };
                dialog.Controls.Add(receipt);
                receipt.NextSaleRequested += (source, args) => dialog.DialogResult = DialogResult.OK;
                roundedCorners.SetCornerRadius(dialog, 16);
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, dialog) == DialogResult.OK)
                {
                    voidNotice.Hide();
                    ClearDemoCart();
                }
            }
        }

        private void OpenRefundReview(object sender, System.EventArgs e)
        {
            var owner = FindForm();
            using (var review = new Forms.AdminForms.PosRefundPreviewDialog())
            {
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, review) != DialogResult.OK)
                    return;
            }

            using (var complete = new Forms.AdminForms.PosRefundCompleteDialog())
                Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(owner, complete);
        }

        private void OpenVoidSale(object sender, System.EventArgs e)
        {
            if (demoItemCount == 0)
                return;

            using (var dialog = new Forms.AdminForms.PosVoidDialog(previewOnly: true, previewItemCount: demoItemCount))
            {
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) != DialogResult.Yes)
                    return;
            }

            ShowVoidNotice("Sale #0148 voided", "No payment was taken.");
            ClearDemoCart();
        }

        private void ShowEmptySale()
        {
            cartItems.Hide();
            cartSummary.Hide();
            voidItemCount.Show();
            voidItemCount.Text = "0 items";
            voidEmptyState.Show();
        }

        private void ShowVoidNotice(string title, string description)
        {
            voidNoticeTitle.Text = title;
            voidNoticeDescription.Text = description;
            voidNotice.Show();
        }

        private void MoveCartTop(int top)
        {
            // Reserve space for the notice while keeping the summary in place.
            cartItems.SetBounds(cartItems.Left, top, cartItems.Width, cartItems.Bottom - top);
        }

        private void VoidPreviewProduct(DemoCartItem item)
        {
            string quantity = item.Quantity.ToString(System.Globalization.CultureInfo.InvariantCulture);
            using (var dialog = new Forms.AdminForms.PosVoidDialog(item.Name, item.Code, quantity,
                item.Price.ToString("C2", Peso.Culture), item.LineTotal.ToString("C2", Peso.Culture)))
            {
                if (Forms.ClerkForms.ClerkMainForm.ShowDimmedDialog(FindForm(), dialog) != DialogResult.Yes)
                    return;
            }

            item.Quantity = 0;
            ShowVoidNotice("Product voided", $"{item.Name} was removed from sale #0148.");
            RefreshDemoCart();
        }

        private void ClearDemoCart()
        {
            foreach (var item in demoCart)
                item.Quantity = 0;

            RefreshDemoCart();
        }

        private void ChangeQuantity(DemoCartItem item, int change)
        {
            int quantity = item.Quantity + change;
            if (quantity < 1 || quantity > item.Stock)
                return;

            if (demoItemCount == 0)
                voidNotice.Hide();

            item.Quantity = quantity;
            RefreshDemoCart();
        }

        private void RefreshDemoCart()
        {
            demoItemCount = demoCart.Sum(item => item.Quantity);
            UpdatePreviewTotals(demoCart.Sum(item => item.LineTotal));

            int scrollTop = -cartItems.AutoScrollPosition.Y;
            cartItems.AutoScrollPosition = Point.Empty;
            cartItems.SuspendLayout();
            int nextTop = 0;
            foreach (var item in demoCart)
            {
                item.RefreshRow();
                if (item.Quantity == 0)
                    continue;

                item.Row.Top = nextTop;
                nextTop += item.Row.Height;
            }
            cartEndDivider.Top = nextTop;
            cartItems.ResumeLayout();

            if (demoItemCount == 0)
            {
                ShowEmptySale();
                return;
            }

            voidEmptyState.Hide();
            voidItemCount.Text = demoItemCount == 1 ? "1 item" : $"{demoItemCount} items";
            voidItemCount.Show();
            voidItemCount.BringToFront();
            MoveCartTop(voidNotice.Visible ? voidEmptyState.Top : defaultCartTop + voidItemCount.Height);
            cartItems.Show();
            cartItems.AutoScrollPosition = new Point(0, scrollTop);
            cartSummary.Show();
        }

        private static decimal ParsePreviewAmount(string price) =>
            decimal.Parse(price, System.Globalization.NumberStyles.Currency, Peso.Culture);

        private void UpdatePreviewTotals(decimal subtotal)
        {
            decimal tax = System.Math.Round(subtotal * 0.08m, 2, System.MidpointRounding.AwayFromZero);
            subtotalAmount.Text = subtotal.ToString("C2", Peso.Culture);
            taxAmount.Text = tax.ToString("C2", Peso.Culture);
            totalAmount.Text = (subtotal + tax).ToString("C2", Peso.Culture);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.F9 || demoItemCount == 0)
                return base.ProcessCmdKey(ref msg, keyData);

            OpenVoidSale(this, System.EventArgs.Empty);
            return true;
        }

        private void AddSampleRow(TableLayoutPanel products, DemoCartItem item, string category,
            string stock, Image icon, bool yellowTile)
        {
            int index = demoCart.Count;
            demoCart.Add(item);
            item.Minus.Click += (sender, e) => ChangeQuantity(item, -1);
            item.Plus.Click += (sender, e) => ChangeQuantity(item, 1);
            item.Remove.Click += (sender, e) => VoidPreviewProduct(item);

            var row = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = columnHeadings.ColumnCount,
                RowCount = 1,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, index == products.RowCount - 1 ? 0 : 1)
            };
            foreach (ColumnStyle column in columnHeadings.ColumnStyles)
                row.ColumnStyles.Add(new ColumnStyle(column.SizeType, column.Width));
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var product = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            var tile = new Panel
            {
                Location = new Point(12, 10),
                Size = new Size(36, 36),
                BackColor = yellowTile ? Color.FromArgb(255, 242, 204) : Color.FromArgb(247, 237, 227)
            };
            tile.Controls.Add(new PictureBox
            {
                Image = icon,
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(7, 7),
                Size = new Size(22, 22)
            });
            roundedCorners.SetCornerRadius(tile, 8);

            var productName = CreateCell(item.Name, true);
            productName.Dock = DockStyle.Top;
            productName.Height = 29;
            productName.TextAlign = ContentAlignment.BottomLeft;
            var categoryName = CreateCell(category);
            categoryName.Font = new Font("Poppins", 8.5F);
            categoryName.TextAlign = ContentAlignment.TopLeft;
            var productText = new Panel { Dock = DockStyle.Fill, Padding = new Padding(46, 3, 0, 0) };
            productText.Controls.Add(categoryName);
            productText.Controls.Add(productName);
            product.Controls.Add(productText);
            product.Controls.Add(tile);

            var stockValue = CreateCell(stock);
            if (stock.EndsWith(" left", System.StringComparison.Ordinal))
                stockValue.ForeColor = UiTheme.AccentBrown;

            var add = new Button
            {
                AccessibleName = "Add " + item.Name,
                Text = "+",
                Size = new Size(33, 33),
                Anchor = AnchorStyles.None,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                UseVisualStyleBackColor = false,
                Font = new Font("Poppins", 15F)
            };
            add.FlatAppearance.BorderColor = Color.FromArgb(224, 221, 214);
            roundedCorners.SetCornerRadius(add, 7);
            row.Controls.Add(product, 0, 0);
            row.Controls.Add(CreateCell(item.Code), 1, 0);
            row.Controls.Add(CreateCell(item.Price.ToString("C2", Peso.Culture), true), 2, 0);
            row.Controls.Add(stockValue, 3, 0);
            add.Click += (sender, e) => ChangeQuantity(item, 1);
            item.CatalogAdd = add;
            row.Controls.Add(add, 4, 0);
            products.Controls.Add(row, 0, index);
        }

        private sealed class DemoCartItem
        {
            internal DemoCartItem(string name, string code, decimal price, int stock, int quantity,
                Panel row, Label nameLabel, Label unitLabel, Label totalLabel, Label quantityLabel,
                Button minus, Button plus, Button remove)
            {
                Name = name;
                Code = code;
                Price = price;
                Stock = stock;
                Quantity = quantity;
                Row = row;
                this.totalLabel = totalLabel;
                this.quantityLabel = quantityLabel;
                Minus = minus;
                Plus = plus;
                Remove = remove;

                nameLabel.Text = name;
                unitLabel.Text = price.ToString("C2", Peso.Culture) + " each";
                minus.AccessibleName = "Decrease " + name;
                plus.AccessibleName = "Increase " + name;
                remove.AccessibleName = "Remove " + name;
            }

            internal string Name { get; }
            internal string Code { get; }
            internal decimal Price { get; }
            internal int Stock { get; }
            internal int Quantity { get; set; }
            internal decimal LineTotal => Price * Quantity;
            internal Panel Row { get; }
            internal Button Minus { get; }
            internal Button Plus { get; }
            internal Button Remove { get; }
            internal Button CatalogAdd { get; set; }
            private readonly Label totalLabel;
            private readonly Label quantityLabel;

            internal void RefreshRow()
            {
                Row.Visible = Quantity > 0;
                quantityLabel.Text = Quantity.ToString(System.Globalization.CultureInfo.InvariantCulture);
                totalLabel.Text = LineTotal.ToString("C2", Peso.Culture);
                // Removing the last unit uses the existing product-void flow.
                Minus.Enabled = Quantity > 1;
                Plus.Enabled = CatalogAdd.Enabled = Quantity < Stock;
            }
        }

        private static Label CreateCell(string text, bool bold = false)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = new Padding(10, 0, 0, 0),
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Poppins", 10F, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = bold ? UiTheme.PrimaryDark : UiTheme.MutedBrown
            };
        }

        private void PaintCardBorder(object sender, PaintEventArgs e)
        {
            var card = (Control)sender;
            if (card.Width < 2 || card.Height < 2)
                return;

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var outline = RoundedCorners.Outline(new RectangleF(0.5f, 0.5f, card.Width - 1, card.Height - 1),
                roundedCorners.GetCornerRadius(card)))
            using (var pen = new Pen(Color.FromArgb(224, 221, 214)))
                e.Graphics.DrawPath(pen, outline);
        }
    }
}
