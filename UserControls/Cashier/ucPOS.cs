using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms.AdminForms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls
{
    public partial class ucPOS : UserControl
    {
        private const decimal SalesTaxRate = 0.08m;
        private const int SetCueBanner = 0x1501;
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr parameter, string text);

        private readonly List<RegisterProduct> products;
        private readonly Dictionary<string, int> cart = new Dictionary<string, int>();
        private readonly List<Button> cashPresets = new List<Button>();
        private RoundedCorners roundedCorners;
        private Control registerPage;
        private Control paymentPage;
        private ucPOSReceipt receiptPage;
        private TextBox cashInput;
        private Label paymentSubtotal;
        private Label paymentTax;
        private Label paymentTotal;
        private Label receivedSummary;
        private Label dueSummary;
        private Label changeDueValue;
        private Label changeCaption;
        private Panel changeCard;
        private Button completeSaleButton;
        private string selectedCategory = "All products";
        private int saleSequence = 148;

        public ucPOS()
        {
            products = CreateSampleProducts();
            InitializeComponent();
            // The WinForms designer may omit the container initialization when regenerating this file.
            if (components == null) components = new System.ComponentModel.Container();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            InstallProductGridHeader();
            registerPage = pnlRegister;
            roundedCorners = new RoundedCorners(components);
            ApplyRoundedCorners();
            btnCategoryAll.Tag = "All products";
            btnCategoryDrinks.Tag = "Drinks";
            btnCategorySnacks.Tag = "Snacks";
            btnCategoryBakery.Tag = "Bakery";
            btnCategoryEssentials.Tag = "Essentials";
            txtProductSearch.TextChanged += (s, e) => RefreshProducts();
            txtProductSearch.KeyDown += SearchInput_KeyDown;
            txtProductSearch.HandleCreated += (s, e) => SendMessage(txtProductSearch.Handle, SetCueBanner, new IntPtr(1), "Search by product name or code");
            foreach (Button button in new[] { btnCategoryAll, btnCategoryDrinks, btnCategorySnacks, btnCategoryBakery, btnCategoryEssentials }) button.Click += Category_Click;
            dgvProducts.CellContentClick += DgvProducts_CellContentClick;
            cartRows.SizeChanged += CartRows_SizeChanged;
            saleNumber.Text = "Sale #" + saleSequence.ToString("D4");
            btnConfirmPayment.Click += ConfirmPayment_Click;
            btnVoidSale.Click += VoidSale_Click;
            RefreshProducts();
            RefreshCart();
        }

        private void InstallProductGridHeader()
        {
            var gridLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                BackColor = Color.White
            };
            gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                Margin = Padding.Empty,
                BackColor = Color.FromArgb(241, 238, 231)
            };
            foreach (float weight in new[] { 42F, 18F, 15F, 13F, 12F })
                header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, weight));
            header.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            string[] titles = { "Product", "Code", "Price", "Stock", "Add" };
            foreach (string title in titles)
            {
                header.Controls.Add(new Label
                {
                    Text = title,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(8, 0, 0, 0),
                    Margin = Padding.Empty,
                    BackColor = Color.FromArgb(241, 238, 231),
                    ForeColor = Color.FromArgb(109, 100, 91),
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                });
            }

            pnlProductList.Controls.Remove(dgvProducts);
            dgvProducts.ColumnHeadersVisible = false;
            dgvProducts.Dock = DockStyle.Fill;
            gridLayout.Controls.Add(header, 0, 0);
            gridLayout.Controls.Add(dgvProducts, 0, 1);
            pnlProductList.Controls.Add(gridLayout);
        }

        private void ApplyRoundedCorners()
        {
            roundedCorners.SetCornerRadius(pnlSearch, 10);
            roundedCorners.SetCornerRadius(pnlProductList, 13);
            roundedCorners.SetCornerRadius(pnlSaleCard, 16);
            roundedCorners.SetCornerRadius(btnConfirmPayment, 9);
            roundedCorners.SetCornerRadius(btnCategoryAll, 8);
            roundedCorners.SetCornerRadius(btnCategoryDrinks, 8);
            roundedCorners.SetCornerRadius(btnCategorySnacks, 8);
            roundedCorners.SetCornerRadius(btnCategoryBakery, 8);
            roundedCorners.SetCornerRadius(btnCategoryEssentials, 8);
        }

        private void RefreshProducts()
        {
            if (dgvProducts.IsDisposed) return;
            dgvProducts.Rows.Clear();
            string query = txtProductSearch.Text.Trim();
            var filtered = products.Where(p =>
                (selectedCategory == "All products" || p.Category == selectedCategory) &&
                (query.Length == 0 || p.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 p.Code.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
            foreach (var product in filtered)
            {
                int rowIndex = dgvProducts.Rows.Add(product.Name + "\r\n" + product.Category, product.Code,
                    product.Price.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-US")),
                    product.Stock <= product.LowStockAt ? product.Stock + " left" : product.Stock.ToString(), "+");
                dgvProducts.Rows[rowIndex].Tag = product;
                dgvProducts.Rows[rowIndex].Cells[4].ReadOnly = product.Stock <= 0;
                if (product.Stock <= product.LowStockAt) dgvProducts.Rows[rowIndex].Cells[3].Style.ForeColor = UiTheme.AccentBrown;
                dgvProducts.Rows[rowIndex].Cells[0].Style.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            }
            lblProductCount.Text = filtered.Count + (filtered.Count == 1 ? " product shown" : " products shown");
            foreach (Button button in new[] { btnCategoryAll, btnCategoryDrinks, btnCategorySnacks, btnCategoryBakery, btnCategoryEssentials }) SetCategoryState(button);
        }

        private void DgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colAdd.Index) return;
            var product = dgvProducts.Rows[e.RowIndex].Tag as RegisterProduct;
            if (product != null) AddToCart(product);
        }

        private void CartRows_SizeChanged(object sender, EventArgs e)
        {
            int width = Math.Max(250, cartRows.ClientSize.Width - 18);
            foreach (Control row in cartRows.Controls) row.Width = width;
        }

        private static Label MakeCell(string text, ContentAlignment alignment, bool bold, Color? color = null)
        {
            return new Label { Text = text, Dock = DockStyle.Fill, TextAlign = alignment,
                Font = new Font("Segoe UI", 10.5F, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color ?? (bold ? UiTheme.PrimaryDark : UiTheme.MutedBrown), AutoEllipsis = true };
        }

        private Button MakeActionButton(string text, Color background, Color foreground)
        {
            var button = new Button { Text = text, BackColor = background, ForeColor = foreground,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand, Margin = new Padding(0, 5, 0, 5) };
            button.FlatAppearance.BorderSize = 0;
            roundedCorners.SetCornerRadius(button, 9);
            return button;
        }

        private void RefreshCart()
        {
            if (cartRows.IsDisposed) return;
            cartRows.SuspendLayout();
            ClearAndDispose(cartRows);
            if (cart.Count == 0)
            {
                cartRows.Controls.Add(new Label
                {
                    Text = "Your sale is empty.\r\nAdd a product to get started.",
                    Width = Math.Max(250, cartRows.ClientSize.Width - 18),
                    Height = 88,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 10F),
                    ForeColor = UiTheme.MutedBrown,
                    BackColor = Color.White
                });
            }
            foreach (var product in products.Where(p => cart.ContainsKey(p.Code)))
                cartRows.Controls.Add(BuildCartRow(product, cart[product.Code]));

            int itemCount = cart.Values.Sum();
            decimal subtotal = products.Where(p => cart.ContainsKey(p.Code)).Sum(p => p.Price * cart[p.Code]);
            decimal tax = Math.Round(subtotal * SalesTaxRate, 2, MidpointRounding.AwayFromZero);
            lblSaleItemCount.Text = itemCount + (itemCount == 1 ? " item" : " items");
            lblSubtotalValue.Text = subtotal.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-US"));
            lblTaxValue.Text = tax.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-US"));
            lblTotalValue.Text = (subtotal + tax).ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-US"));
            cartRows.ResumeLayout(true);
        }

        private Control BuildCartRow(RegisterProduct product, int quantity)
        {
            var row = new TableLayoutPanel
            {
                Width = Math.Max(250, cartRows.ClientSize.Width - 18),
                Height = 92,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Color.White,
                Padding = new Padding(0, 7, 0, 7),
                Margin = Padding.Empty
            };
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            row.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
            var title = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White };
            title.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            title.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            title.Controls.Add(MakeCell(product.Name, ContentAlignment.MiddleLeft, true), 0, 0);
            title.Controls.Add(MakeCell((product.Price * quantity).ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-US")), ContentAlignment.MiddleRight, true), 1, 0);
            row.Controls.Add(title, 0, 0);

            var details = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White };
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            details.Controls.Add(MakeCell(product.Price.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-US")) + " each", ContentAlignment.MiddleLeft, false), 0, 0);
            var qtyControls = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.White,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            var remove = MiniButton("×", 26);
            remove.Click += (s, e) => RemoveFromCart(product);
            var plus = MiniButton("+", 34);
            plus.Click += (s, e) => AddToCart(product);
            var amount = new Label
            {
                Text = quantity.ToString(),
                AutoSize = false,
                Width = 30,
                Height = 32,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryDark
            };
            var minus = MiniButton("−", 34);
            minus.Click += (s, e) => DecreaseCart(product);
            qtyControls.Controls.Add(remove);
            qtyControls.Controls.Add(plus);
            qtyControls.Controls.Add(amount);
            qtyControls.Controls.Add(minus);
            details.Controls.Add(qtyControls, 1, 0);
            row.Controls.Add(details, 0, 1);
            row.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(230, 224, 214) }, 0, 2);
            return row;
        }

        private Button MiniButton(string text, int width)
        {
            var button = new Button
            {
                Text = text,
                Width = width,
                Height = 30,
                Margin = new Padding(2, 0, 2, 0),
                Padding = Padding.Empty,
                BackColor = Color.White,
                ForeColor = UiTheme.MutedBrown,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11F),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(230, 224, 214);
            button.FlatAppearance.BorderSize = 1;
            roundedCorners.SetCornerRadius(button, 6);
            return button;
        }

        private void AddToCart(RegisterProduct product)
        {
            int count = cart.ContainsKey(product.Code) ? cart[product.Code] : 0;
            if (count >= product.Stock)
            {
                MessageBox.Show("There is not enough stock for " + product.Name + ".", "Stock limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            cart[product.Code] = count + 1;
            RefreshCart();
        }

        private void DecreaseCart(RegisterProduct product)
        {
            if (!cart.ContainsKey(product.Code)) return;
            if (cart[product.Code] <= 1) cart.Remove(product.Code);
            else cart[product.Code]--;
            RefreshCart();
        }

        private void RemoveFromCart(RegisterProduct product)
        {
            cart.Remove(product.Code);
            RefreshCart();
        }

        private static void ClearAndDispose(Control parent)
        {
            while (parent.Controls.Count > 0)
            {
                Control child = parent.Controls[0];
                parent.Controls.RemoveAt(0);
                child.Dispose();
            }
        }

        private void SetCategoryState(Button button)
        {
            bool active = string.Equals((string)button.Tag, selectedCategory, StringComparison.Ordinal);
            button.BackColor = active ? UiTheme.PrimaryDark : Color.White;
            button.ForeColor = active ? Color.White : UiTheme.MutedBrown;
        }
        private void Category_Click(object sender, EventArgs e)
        {
            selectedCategory = (string)((Control)sender).Tag;
            RefreshProducts();
        }

        private void SearchInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            var product = products.FirstOrDefault(p => string.Equals(p.Code, txtProductSearch.Text.Trim(), StringComparison.OrdinalIgnoreCase));
            if (product != null) AddToCart(product);
        }

        private void ConfirmPayment_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Add at least one product before confirming payment.", "Current sale", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ShowPaymentScreen();
        }

        private void ShowPaymentScreen()
        {
            paymentPage = BuildPaymentScreen();
            Controls.Remove(registerPage);
            Controls.Remove(pnlBreadcrumb);
            paymentPage.Dock = DockStyle.Fill;
            Controls.Add(paymentPage);
            paymentPage.BringToFront();
            UpdatePaymentSummary();
        }

        private Control BuildPaymentScreen()
        {
            var page = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = BackColor,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            var breadcrumb = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(30, 0, 30, 0)
            };
            breadcrumb.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "UMVC Canteen   /   Point of Sale",
                Font = new Font("Segoe UI", 12F),
                ForeColor = UiTheme.MutedBrown,
                Location = new Point(30, 25)
            });
            breadcrumb.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(230, 224, 214) });
            page.Controls.Add(breadcrumb, 0, 0);

            var content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = BackColor,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(28, 20, 28, 20)
            };
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            page.Controls.Add(content, 0, 1);

            var title = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            title.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "Take payment",
                Font = new Font("Segoe UI", 27F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryDark,
                Location = new Point(0, 0)
            });
            title.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "Enter the cash received from the customer.",
                Font = new Font("Segoe UI", 12F),
                ForeColor = UiTheme.MutedBrown,
                Location = new Point(2, 54)
            });
            content.Controls.Add(title, 0, 0);

            var columns = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
            columns.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            content.Controls.Add(columns, 0, 1);

            var paymentCard = BuildCashEntryCard();
            paymentCard.Margin = new Padding(0, 0, 22, 0);
            columns.Controls.Add(paymentCard, 0, 0);
            columns.Controls.Add(BuildPaymentSummary(), 1, 0);

            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            var backButton = MakeActionButton("←   Back to sale", Color.White, UiTheme.PrimaryDark);
            backButton.FlatAppearance.BorderSize = 1;
            backButton.FlatAppearance.BorderColor = Color.FromArgb(230, 224, 214);
            backButton.Dock = DockStyle.Left;
            backButton.Width = 190;
            backButton.Click += (s, e) => ReturnToRegister();
            footer.Controls.Add(backButton, 0, 0);

            completeSaleButton = MakeActionButton("Complete sale", UiTheme.PrimaryYellow, UiTheme.PrimaryDark);
            completeSaleButton.Dock = DockStyle.Fill;
            completeSaleButton.Click += CompleteSale_Click;
            footer.Controls.Add(completeSaleButton, 1, 0);
            content.Controls.Add(footer, 0, 2);
            return page;
        }

        private Control BuildCashEntryCard()
        {
            var card = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(22, 18, 22, 18),
                Margin = Padding.Empty
            };
            roundedCorners.SetCornerRadius(card, 14);
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            card.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            card.Controls.Add(new Label
            {
                Text = "Payment method",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryDark
            }, 0, 0);

            var method = MakeActionButton("$   Cash", UiTheme.PrimaryYellow, UiTheme.PrimaryDark);
            method.Dock = DockStyle.Left;
            method.Width = 150;
            method.Margin = new Padding(0, 4, 0, 6);
            card.Controls.Add(method, 0, 1);

            var amountBox = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(247, 245, 240),
                Padding = new Padding(18, 9, 18, 8),
                Margin = new Padding(0, 5, 0, 7),
                ColumnCount = 1,
                RowCount = 2
            };
            amountBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            amountBox.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            roundedCorners.SetCornerRadius(amountBox, 9);
            amountBox.Controls.Add(new Label
            {
                Text = "Cash received",
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = UiTheme.MutedBrown,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = Padding.Empty
            }, 0, 0);
            var amountLine = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty
            };
            amountLine.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30));
            amountLine.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            amountLine.Controls.Add(new Label
            {
                Text = "$",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryDark
            }, 0, 0);
            cashInput = new TextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(247, 245, 240),
                ForeColor = UiTheme.PrimaryDark,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                AutoSize = false,
                Height = 40,
                TextAlign = HorizontalAlignment.Left,
                Margin = new Padding(0, 2, 0, 0),
                Text = Math.Max(25m, CurrentTotal()).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
            };
            cashInput.TextChanged += (s, e) => UpdatePaymentSummary();
            cashInput.KeyPress += CashInput_KeyPress;
            amountLine.Controls.Add(cashInput, 1, 0);
            amountBox.Controls.Add(amountLine, 0, 1);
            card.Controls.Add(amountBox, 0, 2);

            var presets = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.White,
                Margin = new Padding(0, 4, 0, 8)
            };
            for (int i = 0; i < 4; i++) presets.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            AddCashPreset(presets, "Exact · " + Money(CurrentTotal()), CurrentTotal(), 0);
            AddCashPreset(presets, Money(25m), 25m, 1);
            AddCashPreset(presets, Money(30m), 30m, 2);
            AddCashPreset(presets, Money(50m), 50m, 3);
            card.Controls.Add(presets, 0, 3);

            var keypad = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 4,
                BackColor = Color.White,
                Margin = Padding.Empty
            };
            for (int i = 0; i < 3; i++) keypad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            for (int i = 0; i < 4; i++) keypad.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            string[] keys = { "1", "2", "3", "4", "5", "6", "7", "8", "9", ".", "0", "⌫" };
            for (int i = 0; i < keys.Length; i++)
            {
                var key = new Button
                {
                    Text = keys[i],
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    ForeColor = UiTheme.PrimaryDark,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    Margin = new Padding(3),
                    Cursor = Cursors.Hand
                };
                key.FlatAppearance.BorderColor = Color.FromArgb(230, 224, 214);
                key.FlatAppearance.BorderSize = 1;
                roundedCorners.SetCornerRadius(key, 7);
                key.Click += Keypad_Click;
                keypad.Controls.Add(key, i % 3, i / 3);
            }
            card.Controls.Add(keypad, 0, 4);
            return card;
        }

        private void AddCashPreset(TableLayoutPanel presets, string text, decimal amount, int column)
        {
            var button = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ForeColor = UiTheme.PrimaryDark,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Margin = new Padding(column == 0 ? 0 : 4, 0, column == 3 ? 0 : 4, 0),
                Tag = amount,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(230, 224, 214);
            button.FlatAppearance.BorderSize = 1;
            roundedCorners.SetCornerRadius(button, 8);
            button.Click += (s, e) => SetCashAmount((decimal)((Button)s).Tag);
            cashPresets.Add(button);
            presets.Controls.Add(button, column, 0);
        }

        private Control BuildPaymentSummary()
        {
            var stack = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            stack.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));

            var summary = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(20, 17, 20, 14),
                Margin = new Padding(0, 0, 0, 14)
            };
            roundedCorners.SetCornerRadius(summary, 14);
            summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
            summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            summary.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            summary.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            summary.Controls.Add(new Label
            {
                Text = "Sale summary",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryDark
            }, 0, 0);
            var saleInfo = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 1, BackColor = Color.White };
            saleInfo.Controls.Add(MakePaymentInfo(saleNumber.Text + " · " + cart.Values.Sum() + (cart.Values.Sum() == 1 ? " item" : " items"), false), 0, 0);
            summary.Controls.Add(saleInfo, 0, 1);
            summary.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(230, 224, 214) }, 0, 2);
            summary.Controls.Add(BuildPaymentTotalRow("Subtotal", out paymentSubtotal), 0, 3);
            summary.Controls.Add(BuildPaymentTotalRow("Sales tax (8%)", out paymentTax), 0, 4);
            summary.Controls.Add(BuildPaymentTotalRow("Total due", out paymentTotal, true), 0, 5);
            stack.Controls.Add(summary, 0, 0);

            changeCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(231, 243, 234),
                Padding = new Padding(20, 16, 20, 16),
                Margin = Padding.Empty
            };
            roundedCorners.SetCornerRadius(changeCard, 14);
            var changeLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, BackColor = Color.Transparent };
            changeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            changeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            changeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1));
            changeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            changeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
            receivedSummary = MakePaymentInfo("Cash received", false);
            changeLayout.Controls.Add(receivedSummary, 0, 0);
            dueSummary = MakePaymentInfo("Total due", false);
            changeLayout.Controls.Add(dueSummary, 0, 1);
            changeLayout.Controls.Add(new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(210, 226, 214) }, 0, 2);
            changeCaption = new Label
            {
                Text = "Change due",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(47, 111, 83)
            };
            changeLayout.Controls.Add(changeCaption, 0, 3);
            changeDueValue = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(47, 111, 83)
            };
            changeLayout.Controls.Add(changeDueValue, 0, 4);
            changeCard.Controls.Add(changeLayout);
            stack.Controls.Add(changeCard, 0, 1);
            return stack;
        }

        private static Control BuildPaymentTotalRow(string caption, out Label value, bool emphasize = false)
        {
            var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            row.Controls.Add(new Label
            {
                Text = caption,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", emphasize ? 11F : 9.5F, emphasize ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = emphasize ? UiTheme.PrimaryDark : UiTheme.MutedBrown
            }, 0, 0);
            value = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", emphasize ? 18F : 10F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryDark
            };
            row.Controls.Add(value, 1, 0);
            return row;
        }

        private static Label MakePaymentInfo(string caption, bool bold)
        {
            return new Label
            {
                Text = caption,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", bold ? 11F : 10F, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = UiTheme.MutedBrown
            };
        }

        private void SetCashAmount(decimal amount)
        {
            cashInput.Text = amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
            cashInput.SelectionStart = cashInput.Text.Length;
            cashInput.Focus();
            UpdatePaymentSummary();
        }

        private void Keypad_Click(object sender, EventArgs e)
        {
            string key = ((Button)sender).Text;
            if (key == "⌫")
            {
                if (cashInput.Text.Length > 0) cashInput.Text = cashInput.Text.Substring(0, cashInput.Text.Length - 1);
            }
            else if (key == ".")
            {
                if (!cashInput.Text.Contains(".")) cashInput.Text += cashInput.Text.Length == 0 ? "0." : ".";
            }
            else
            {
                cashInput.Text += key;
            }
            cashInput.SelectionStart = cashInput.Text.Length;
            cashInput.Focus();
        }

        private void CashInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') e.Handled = true;
            if (e.KeyChar == '.' && cashInput.Text.Contains('.')) e.Handled = true;
        }

        private void UpdatePaymentSummary()
        {
            if (cashInput == null || paymentTotal == null) return;
            decimal received;
            bool validAmount = decimal.TryParse(cashInput.Text, System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture, out received);
            if (!validAmount) received = 0m;

            decimal subtotal = CurrentSubtotal();
            decimal tax = CurrentTax();
            decimal due = subtotal + tax;
            decimal change = Math.Max(0m, received - due);

            paymentSubtotal.Text = Money(subtotal);
            paymentTax.Text = Money(tax);
            paymentTotal.Text = Money(due);
            receivedSummary.Text = "Cash received     " + Money(received);
            dueSummary.Text = "Total due              −" + Money(due);
            changeDueValue.Text = Money(change);
            bool paid = validAmount && received >= due;
            changeCaption.Text = paid ? "Change due" : "Remaining due";
            changeCard.BackColor = paid ? Color.FromArgb(231, 243, 234) : Color.FromArgb(247, 245, 240);
            changeDueValue.ForeColor = paid ? Color.FromArgb(47, 111, 83) : UiTheme.AccentBrown;
            changeCaption.ForeColor = paid ? Color.FromArgb(47, 111, 83) : UiTheme.MutedBrown;
            if (!paid) changeDueValue.Text = Money(Math.Max(0m, due - received));
            completeSaleButton.Enabled = paid;

            foreach (Button preset in cashPresets)
            {
                decimal presetAmount = (decimal)preset.Tag;
                bool selected = validAmount && received == presetAmount;
                preset.BackColor = selected ? UiTheme.PrimaryYellow : Color.White;
                preset.FlatAppearance.BorderSize = selected ? 0 : 1;
            }
        }

        private void CompleteSale_Click(object sender, EventArgs e)
        {
            decimal received;
            if (!decimal.TryParse(cashInput.Text, System.Globalization.NumberStyles.AllowDecimalPoint,
                System.Globalization.CultureInfo.InvariantCulture, out received) || received < CurrentTotal())
                return;

            decimal subtotal = CurrentSubtotal();
            decimal tax = CurrentTax();
            decimal total = subtotal + tax;
            decimal change = received - total;
            var completedAt = DateTime.Now;
            CashierTransactionStore.AddOrReplace(saleNumber.Text, completedAt, "Cash", "Paid", total);
            var items = products.Where(p => cart.ContainsKey(p.Code))
                .Select(p => new ucPOSReceipt.ReceiptItem(p.Name, cart[p.Code], p.Price)).ToList();

            receiptPage = new ucPOSReceipt();
            receiptPage.SetReceipt(saleNumber.Text, "Maya Santos", completedAt, subtotal, tax, total, received, change, items);
            receiptPage.StartNextSaleRequested += StartNextSale;
            if (paymentPage != null)
            {
                Controls.Remove(paymentPage);
                paymentPage.Dispose();
                paymentPage = null;
            }
            Controls.Remove(registerPage);
            receiptPage.Dock = DockStyle.Fill;
            Controls.Add(receiptPage);
            receiptPage.BringToFront();
        }

        private void StartNextSale(object sender, EventArgs e)
        {
            if (receiptPage != null)
            {
                Controls.Remove(receiptPage);
                receiptPage.Dispose();
                receiptPage = null;
            }
            cart.Clear();
            saleSequence++;
            saleNumber.Text = "Sale #" + saleSequence.ToString("D4");
            cashPresets.Clear();
            cashInput = null;
            RefreshProducts();
            RefreshCart();
            Controls.Add(registerPage);
            Controls.Add(pnlBreadcrumb);
            pnlBreadcrumb.BringToFront();
        }

        private void ReturnToRegister()
        {
            if (paymentPage == null) return;
            Controls.Remove(paymentPage);
            paymentPage.Dispose();
            paymentPage = null;
            cashInput = null;
            cashPresets.Clear();
            Controls.Add(registerPage);
            Controls.Add(pnlBreadcrumb);
            pnlBreadcrumb.BringToFront();
        }

        private decimal CurrentSubtotal()
        {
            return products.Where(p => cart.ContainsKey(p.Code)).Sum(p => p.Price * cart[p.Code]);
        }

        private decimal CurrentTax()
        {
            return Math.Round(CurrentSubtotal() * SalesTaxRate, 2, MidpointRounding.AwayFromZero);
        }

        private decimal CurrentTotal()
        {
            return CurrentSubtotal() + CurrentTax();
        }

        private static string Money(decimal amount)
        {
            return amount.ToString("C2", System.Globalization.CultureInfo.GetCultureInfo("en-US"));
        }

        private void VoidSale_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0) return;

            var owner = FindForm();
            using (var dialog = new PosVoidDialog(saleNumber.Text, cart.Values.Sum()))
            {
                DialogResult result;
                if (owner == null)
                {
                    result = dialog.ShowDialog();
                }
                else
                {
                    using (var shade = new Form())
                    {
                        shade.FormBorderStyle = FormBorderStyle.None;
                        shade.ShowInTaskbar = false;
                        shade.StartPosition = FormStartPosition.Manual;
                        shade.Bounds = owner.RectangleToScreen(owner.ClientRectangle);
                        shade.BackColor = Color.Black;
                        shade.Opacity = 0.40;
                        shade.Show(owner);
                        result = dialog.ShowDialog(shade);
                    }
                    owner.Activate();
                }

                if (result == DialogResult.Yes)
                {
                    CashierTransactionStore.AddOrReplace(saleNumber.Text, DateTime.Now, "—", "Voided", null);
                    cart.Clear();
                    saleSequence++;
                    saleNumber.Text = "Sale #" + saleSequence.ToString("D4");
                    RefreshCart();
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F2)
            {
                txtProductSearch.Focus();
                return true;
            }
            if (keyData == Keys.F4)
            {
                txtProductSearch.Focus();
                return true;
            }
            if (keyData == Keys.F9)
            {
                VoidSale_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private static List<RegisterProduct> CreateSampleProducts()
        {
            return new List<RegisterProduct>
            {
                new RegisterProduct("DRK-101", "Iced Coffee", "Drinks", 4.50m, 36, 5),
                new RegisterProduct("SNK-204", "Sea Salt Chips", "Snacks", 6.75m, 24, 5),
                new RegisterProduct("BKY-301", "Butter Croissant", "Bakery", 3.25m, 12, 3),
                new RegisterProduct("ESS-412", "Fresh Milk", "Essentials", 3.80m, 18, 4),
                new RegisterProduct("DRK-115", "Sparkling Water", "Drinks", 2.40m, 30, 5),
                new RegisterProduct("SNK-426", "Oat Cookies", "Snacks", 4.20m, 5, 5)
            };
        }

        private sealed class RegisterProduct
        {
            public RegisterProduct(string code, string name, string category, decimal price, int stock, int lowStockAt)
            {
                Code = code;
                Name = name;
                Category = category;
                Price = price;
                Stock = stock;
                LowStockAt = lowStockAt;
            }

            public string Code { get; private set; }
            public string Name { get; private set; }
            public string Category { get; private set; }
            public decimal Price { get; private set; }
            public int Stock { get; private set; }
            public int LowStockAt { get; private set; }
        }
    }
}
