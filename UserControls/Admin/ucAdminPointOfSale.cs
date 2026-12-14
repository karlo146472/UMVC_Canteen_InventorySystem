using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Interfaces;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class ucAdminPointOfSale : UserControl
    {
        private const int SetCueBanner = 0x1501;
        private const string RegisterPrompt = "Scan a barcode or find a product to start a sale.";
        private readonly bool cashierMode;
        private readonly IProductRepository productRepository;
        private readonly ICategoryRepository categoryRepository;
        private readonly List<PosCartLine> cart = new List<PosCartLine>();
        private readonly List<Product> catalogItems = new List<Product>();
        private readonly FlowLayoutPanel productRows = new FlowLayoutPanel();
        private readonly FlowLayoutPanel cartRows = new FlowLayoutPanel();
        private UserControl activeStep;
        private string saleReference = CanteenStore.NewReference("POS");

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr parameter, string text);

        public ucAdminPointOfSale() : this(false) { }

        public ucAdminPointOfSale(bool cashierMode)
            : this(cashierMode, new global::UMVC_Canteen_InventorySystem.Database()) { }

        private ucAdminPointOfSale(bool cashierMode, IDatabaseConnection database)
            : this(cashierMode, new ProductRepository(database), new CategoryRepository(database)) { }

        internal ucAdminPointOfSale(bool cashierMode, IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            this.productRepository = productRepository;
            this.categoryRepository = categoryRepository;
            InitializeComponent();
            ApplyCornerRadiusSettings();
            this.cashierMode = cashierMode;
            bool designTime = LicenseManager.UsageMode == LicenseUsageMode.Designtime || (Site != null && Site.DesignMode);

            productRows.Dock = DockStyle.Fill; productRows.AutoScroll = true; productRows.WrapContents = false;
            productRows.FlowDirection = FlowDirection.TopDown; productRows.BackColor = Color.White; productRows.Padding = new Padding(0, 0, 0, 3);
            productRows.SizeChanged += (s, e) => RenderProducts();
            columnHeadings.Padding = new Padding(0, 0, SystemInformation.VerticalScrollBarWidth + 2, 0);
            results.Controls.Add(productRows); productRows.BringToFront();

            cartRows.Location = new Point(14, 108); cartRows.Size = new Size(Math.Max(300, sale.Width - 28), 445);
            cartRows.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            cartRows.AutoScroll = true; cartRows.WrapContents = false; cartRows.FlowDirection = FlowDirection.TopDown; cartRows.BackColor = Color.White;
            sale.Controls.Add(cartRows); cartRows.BringToFront();
            // Keep the summary and action buttons above the scrolling cart.
            foreach (Control control in new Control[] { saleHeading, openBadge, saleDivider, subtotal, salesTax, totalDivider, totalDue, btnPayment, btnVoid, voidKey }) control.BringToFront();

            btnPayment.Click += OpenPayment; btnVoid.Click += OpenVoidDialog;
            searchInput.HandleCreated += SearchInput_HandleCreated;
            searchInput.TextChanged += (s, e) =>
            {
                SetRegisterFeedback();
                RenderProducts();
            };
            searchInput.KeyDown += SearchInput_KeyDown;
            categoryPicker.SelectedIndexChanged += (s, e) => RenderProducts();
            if (!designTime)
            {
                LoadCatalog();
                UpdateCart();
            }
        }

        private bool LoadCatalog()
        {
            IList<ProductCategory> categories;
            try
            {
                var products = productRepository.GetAll();
                categories = categoryRepository.GetAll();
                catalogItems.Clear();
                catalogItems.AddRange(products.Where(product => product.IsActive));
            }
            catch (System.Data.Common.DbException exception)
            {
                MessageBox.Show(this, exception.Message, "Catalog unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            saleHeading.Text = saleReference;
            RefreshCategoryPicker(categories);
            RenderProducts();
            return true;
        }

        private void SearchInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            if (activeStep != null || string.IsNullOrWhiteSpace(searchInput.Text))
                return;

            var matches = BarcodeHelper.FindMatches(catalogItems, searchInput.Text);
            if (matches.Count == 1)
            {
                Product product = matches[0];
                if (AddToCart(product))
                    searchInput.Clear();
                else
                {
                    if (categoryPicker.SelectedItem is ProductCategory filter && product.CategoryID != filter.CategoryID)
                        categoryPicker.SelectedIndex = 0;
                    searchInput.SelectAll();
                }
                return;
            }

            SetRegisterFeedback(matches.Count == 0
                ? "No product has that barcode or SKU."
                : "Several products match that barcode or SKU. Select the product from the list.");
            searchInput.SelectAll();
        }

        private void SetRegisterFeedback(string message = null)
        {
            instruction.Text = message ?? RegisterPrompt;
            instruction.ForeColor = message == null ? UiTheme.MutedBrown : UiTheme.AccentBrown;
        }

        private void RenderProducts()
        {
            if (productRows.IsDisposed) return;
            productRows.SuspendLayout();
            while (productRows.Controls.Count > 0)
                productRows.Controls[0].Dispose();
            int width = Math.Max(520, productRows.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2);
            string query = (searchInput.Text ?? string.Empty).Trim();
            var category = categoryPicker.SelectedItem as ProductCategory;
            var categoryProducts = catalogItems.Where(product => category == null || product.CategoryID == category.CategoryID)
                .ToList();
            var filtered = categoryProducts.Where(product => BarcodeHelper.MatchesSearch(product, query));
            foreach (Product product in filtered) productRows.Controls.Add(CreateProductRow(product, width));
            if (productRows.Controls.Count == 0)
                productRows.Controls.Add(new Label
                {
                    Text = category != null && categoryProducts.Count == 0
                        ? "No active products in this category." : "No products match this search.",
                    Width = width, Height = 58, Padding = new Padding(18),
                    ForeColor = UiTheme.MutedBrown, Font = new Font("Segoe UI", 10F)
                });
            productRows.ResumeLayout();
        }

        private Control CreateProductRow(Product product, int width)
        {
            var row = new TableLayoutPanel { Width = width, Height = ProductCatalogStyle.RowHeight, ColumnCount = columnHeadings.ColumnCount, RowCount = 1, BackColor = Color.White, Margin = new Padding(0), Padding = new Padding(0) };
            foreach (ColumnStyle column in columnHeadings.ColumnStyles)
                row.ColumnStyles.Add(new ColumnStyle(column.SizeType, column.Width));
            var name = new Label { Text = ProductCatalogStyle.ProductTitle(product.ProductName, product.CategoryName), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14, 0, 4, 0), Font = ProductCatalogStyle.ProductFont, ForeColor = ProductCatalogStyle.ProductColor, AutoEllipsis = true };
            var code = Cell(product.ProductCode); var price = Cell(product.SellingPrice.ToString("C2", Peso.Culture)); price.Font = ProductCatalogStyle.PriceFont;
            var stock = Cell(ProductUnits.FormatQuantity(product.StockQuantity, product.UnitOfMeasurement));
            var add = new Button { Text = product.StockQuantity > 0 ? "+" : "—", Width = 38, Height = 38, Anchor = AnchorStyles.None, FlatStyle = FlatStyle.Flat, BackColor = Color.White, Font = new Font("Segoe UI", 16F), Enabled = product.StockQuantity > 0, Cursor = Cursors.Hand };
            add.FlatAppearance.BorderColor = ProductCatalogStyle.DividerColor; add.Click += (s, e) => AddToCart(product);
            row.Controls.Add(name, 0, 0);
            row.Controls.Add(code, 1, 0);
            var barcode = Cell(product.Barcode);
            barcode.AutoEllipsis = false;
            barcode.UseMnemonic = false;
            ProductCatalogStyle.EnableBarcodeCopy(barcode, () => product.Barcode);
            row.Controls.Add(barcode, 2, 0);
            row.Controls.Add(price, 3, 0);
            row.Controls.Add(stock, 4, 0);
            row.Controls.Add(add, 5, 0);
            row.PerformLayout();
            row.Height = Math.Max(ProductCatalogStyle.RowHeight, ProductCatalogStyle.WrapBarcode(barcode, product.Barcode) + 12);
            row.Paint += (s, e) => { using (var pen = new Pen(ProductCatalogStyle.DividerColor)) e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1); };
            return row;
        }

        private static Label Cell(string text) => new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0), Font = ProductCatalogStyle.DetailFont, ForeColor = ProductCatalogStyle.DetailColor, AutoEllipsis = true };

        private void RefreshCategoryPicker(IEnumerable<ProductCategory> categories)
        {
            var selected = categoryPicker.SelectedItem as ProductCategory;
            categoryPicker.BeginUpdate();
            categoryPicker.Items.Clear();
            categoryPicker.Items.Add("All products");
            categoryPicker.Items.AddRange(categories.OrderBy(category => category.CategoryName, StringComparer.CurrentCultureIgnoreCase)
                .Cast<object>().ToArray());
            categoryPicker.SelectedItem = categoryPicker.Items.OfType<ProductCategory>()
                .FirstOrDefault(category => category.CategoryID == selected?.CategoryID);
            if (categoryPicker.SelectedIndex < 0) categoryPicker.SelectedIndex = 0;
            categoryPicker.EndUpdate();
        }

        private bool AddToCart(Product product)
        {
            PosCartLine line = cart.FirstOrDefault(i => i.Product.ProductID == product.ProductID);
            int qty = line == null ? 0 : line.Quantity;
            if (qty >= product.StockQuantity)
            {
                SetRegisterFeedback(product.StockQuantity <= 0
                    ? "Out of stock: " + product.ProductName + " (0 on hand)."
                    : "All " + product.StockQuantity + " available units of " + product.ProductName + " are already in the cart.");
                return false;
            }
            if (line == null) cart.Add(new PosCartLine { Product = product, Quantity = 1 }); else line.Quantity++;
            SetRegisterFeedback();
            UpdateCart();
            return true;
        }

        private void UpdateCart()
        {
            cartRows.SuspendLayout(); cartRows.Controls.Clear();
            int width = Math.Max(260, cartRows.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 2);
            foreach (PosCartLine item in cart.ToList())
            {
                var row = new Panel { Width = width, Height = 82, BackColor = Color.White, Margin = new Padding(0) };
                var title = new Label { Text = item.Product.ProductName, Location = new Point(5, 5), Size = new Size(Math.Max(120, width - 115), 28), Font = new Font("Segoe UI", 10F, FontStyle.Bold), AutoEllipsis = true };
                var unit = new Label { Text = item.Product.SellingPrice.ToString("C2", Peso.Culture) + " each", Location = new Point(5, 38), Size = new Size(width / 2, 27), Font = new Font("Segoe UI", 9F), ForeColor = Color.FromArgb(109, 100, 91) };
                var amount = new Label { Text = item.LineTotal.ToString("C2", Peso.Culture), Location = new Point(width - 95, 5), Size = new Size(88, 28), TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
                var less = CartButton("−", width - 120); less.Click += (s, e) => ChangeQuantity(item, -1);
                var count = new Label { Text = item.Quantity.ToString(), Location = new Point(width - 83, 39), Size = new Size(34, 28), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
                var more = CartButton("+", width - 47); more.Click += (s, e) => ChangeQuantity(item, 1);
                row.Controls.Add(title); row.Controls.Add(unit); row.Controls.Add(amount); row.Controls.Add(less); row.Controls.Add(count); row.Controls.Add(more);
                row.Paint += (s, e) => { using (var pen = new Pen(Color.FromArgb(230, 224, 214))) e.Graphics.DrawLine(pen, 4, row.Height - 1, row.Width - 4, row.Height - 1); };
                cartRows.Controls.Add(row);
            }
            cartRows.ResumeLayout();
            decimal sub = cart.Sum(i => i.LineTotal); decimal tax = CanteenStore.SaleTax(sub); decimal total = sub + tax;
            subtotal.Text = "Subtotal     " + sub.ToString("C2", Peso.Culture);
            salesTax.Text = "Sales tax (8%)     " + tax.ToString("C2", Peso.Culture);
            totalDue.Text = "Total due     " + total.ToString("C2", Peso.Culture);
            btnPayment.Enabled = cart.Count > 0;
            btnVoid.Enabled = cart.Count > 0;
            btnPayment.Text = cart.Count == 0 ? "  Add products to start" : "  Confirm payment  ·  " + total.ToString("C2", Peso.Culture);
            openBadge.Text = cart.Count == 0 ? "OPEN" : cart.Sum(i => i.Quantity) + " items";
        }

        private Button CartButton(string text, int x)
        {
            var button = new Button { Text = text, Location = new Point(x, 38), Size = new Size(34, 30), FlatStyle = FlatStyle.Flat, BackColor = Color.White, Font = new Font("Segoe UI", 12F), Cursor = Cursors.Hand };
            button.FlatAppearance.BorderColor = Color.FromArgb(230, 224, 214); return button;
        }

        private void ChangeQuantity(PosCartLine item, int delta)
        {
            if (delta > 0)
            {
                AddToCart(item.Product);
                return;
            }
            item.Quantity += delta; if (item.Quantity <= 0) cart.Remove(item); UpdateCart();
            SetRegisterFeedback();
        }

        private void OpenPayment(object sender, EventArgs e)
        {
            if (cart.Count == 0) return;
            var payment = new PosPaymentPanel(cart.Select(i => new PosCartLine { Product = i.Product, Quantity = i.Quantity }).ToList(),
                saleReference, cart.Sum(i => i.LineTotal));
            payment.BackRequested += ReturnToRegister; payment.ReceiptRequested += OpenReceipt; ShowStep(payment);
            payment.FocusCashInput();
        }

        private void OpenReceipt(object sender, EventArgs e)
        {
            var payment = sender as PosPaymentPanel;
            if (payment == null || payment.CompletedReceipt == null) return;
            var receipt = new PosReceiptPanel(payment.CompletedReceipt);
            receipt.NextSaleRequested += (s, args) => { cart.Clear(); saleReference = CanteenStore.NewReference("POS"); ReturnToRegister(s, args); };
            ShowStep(receipt);
        }

        private void ReturnToRegister(object sender, EventArgs e)
        {
            ShowStep(null);
            SetRegisterFeedback();
            if (!LoadCatalog())
            {
                UpdateCart();
                return;
            }
            foreach (var line in cart.ToList())
            {
                Product live = catalogItems.FirstOrDefault(p => p.ProductID == line.Product.ProductID);
                if (live == null || live.StockQuantity == 0)
                    cart.Remove(line);
                else
                {
                    line.Product = live;
                    line.Quantity = Math.Min(line.Quantity, live.StockQuantity);
                }
            }
            UpdateCart();
        }

        private void ShowStep(UserControl next)
        {
            SuspendLayout(); activeStep?.Dispose(); activeStep = next;
            header.Visible = workspace.Visible = next == null; AutoScrollPosition = Point.Empty;
            if (next != null) { next.Dock = DockStyle.Fill; Controls.Add(next); next.BringToFront(); }
            ResumeLayout(true); if (next == null) searchInput.Focus();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (activeStep == null && keyData == Keys.F9 && cart.Count > 0) { OpenVoidDialog(this, EventArgs.Empty); return true; }
            if (activeStep == null && (keyData == Keys.F2 || keyData == Keys.F4)) { searchInput.Focus(); searchInput.SelectAll(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OpenVoidDialog(object sender, EventArgs e)
        {
            if (cart.Count == 0) return;
            var owner = FindForm(); if (owner == null) return;
            DialogResult result;
            string reason;
            int itemCount = cart.Sum(item => item.Quantity);
            using (var shade = new Form()) using (var dialog = new Forms.AdminForms.PosVoidDialog(saleReference, itemCount))
            {
                shade.FormBorderStyle = FormBorderStyle.None; shade.ShowInTaskbar = false; shade.StartPosition = FormStartPosition.Manual;
                shade.Bounds = owner.RectangleToScreen(owner.ClientRectangle); shade.BackColor = Color.Black; shade.Opacity = 0.40; shade.Show(owner);

                dialog.Authorize = (selectedReason, username, pin) =>
                    CanteenStore.FinishSale(saleReference, cart, null, 0m, selectedReason, username, pin);
                result = dialog.ShowDialog(shade);
                reason = dialog.SelectedReason;
            }
            owner.Activate(); btnVoid.Focus();
            if (result != DialogResult.Yes) return;

            cart.Clear();
            saleReference = CanteenStore.NewReference("POS"); saleHeading.Text = saleReference;
            UpdateCart();
            MessageBox.Show("Sale voided with manager approval. The cart was cleared.\nReason: " + reason,
                "Sale voided", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SearchInput_HandleCreated(object sender, EventArgs e) => SendMessage(searchInput.Handle, SetCueBanner, new IntPtr(1), "Scan a barcode or search by name or SKU");
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(sale, 16);
            roundedCorners.SetCornerRadius(search, 10);
            roundedCorners.SetCornerRadius(searchKey, 8);
            roundedCorners.SetCornerRadius(categoryPickerBox, 8);
            roundedCorners.SetCornerRadius(results, 13);
            roundedCorners.SetCornerRadius(columnHeadings, 9);
            roundedCorners.SetCornerRadius(openBadge, 8);
            roundedCorners.SetCornerRadius(btnPayment, 9);
            roundedCorners.SetCornerRadius(btnVoid, 9);
            roundedCorners.SetCornerRadius(voidKey, 8);
        }
    }
}
