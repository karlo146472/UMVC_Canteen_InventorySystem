using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    internal sealed class PurchaseOrderItemDialog : Form
    {
        private const decimal MaxUnitCost = 999999999999.99m;

        private readonly Container components = new Container();
        private readonly IList<Product> catalog;
        private readonly TextBox search;
        private readonly ListBox products;
        private readonly TextBox quantity;
        private readonly TextBox unitCost;
        private readonly Label stock;
        private readonly Label total;
        private readonly Label error;
        private Product lastSelected;

        internal PurchaseOrderItemDraft Item { get; private set; }

        internal PurchaseOrderItemDialog(IList<Product> catalog, PurchaseOrderItemDraft existing = null)
        {
            this.catalog = catalog;
            Text = existing == null ? "Add order item" : "Edit order item";
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            BackColor = UiTheme.InputBackground;
            ForeColor = UiTheme.PrimaryDark;
            Font = new Font("Segoe UI", 10f);
            ClientSize = new Size(548, 535);

            var corners = new RoundedCorners(components);
            corners.SetCardBorder(this, 16);
            Controls.Add(LabelAt("PURCHASE ORDER", 26, 23, 496, 21, 9f, FontStyle.Bold, UiTheme.AccentBrown));
            Controls.Add(LabelAt(Text, 26, 45, 496, 40, 21f, FontStyle.Bold, UiTheme.PrimaryDark));
            search = AddInput(corners, "Find product", 26, 96, 496, 0);
            InventoryInputHint.Set(search, "Search by name, SKU, or barcode", true);

            products = new ListBox
            {
                Location = new Point(26, 166), Size = new Size(496, 124), IntegralHeight = false,
                AccessibleName = "Matching products", BackColor = UiTheme.MainBackground,
                ForeColor = UiTheme.PrimaryDark, TabIndex = 1, FormattingEnabled = true
            };
            products.Format += (sender, args) =>
            {
                if (args.ListItem is Product product) args.Value = BarcodeHelper.ProductChoice(product);
            };
            Controls.Add(products);
            stock = LabelAt("Select a product to see its stock on hand.", 26, 296, 496, 26, 10f,
                FontStyle.Regular, UiTheme.MutedBrown);
            Controls.Add(stock);

            quantity = AddInput(corners, "Quantity to order *", 26, 333, 240, 2);
            unitCost = AddInput(corners, "Unit cost (₱) *", 282, 333, 240, 3);
            quantity.Text = "1";
            total = LabelAt("Line total   —", 26, 404, 496, 25, 12f, FontStyle.Bold, UiTheme.PrimaryDark);
            error = LabelAt(string.Empty, 26, 435, 496, 24, 9.5f, FontStyle.Regular, Color.FromArgb(145, 52, 43));
            error.AccessibleName = "Validation message";
            Controls.Add(total);
            Controls.Add(error);

            var cancel = AddButton(corners, "Cancel", 280, 100, 4, false);
            cancel.DialogResult = DialogResult.Cancel;
            var save = AddButton(corners, existing == null ? "Add item" : "Save item", 392, 130, 5, true);
            save.Click += SaveItem;
            AcceptButton = save;
            CancelButton = cancel;

            search.TextChanged += (sender, args) => FilterProducts();
            search.KeyDown += SelectSearchResult;
            products.SelectedIndexChanged += ProductChanged;
            products.DoubleClick += (sender, args) => FocusQuantity();
            quantity.TextChanged += (sender, args) => RefreshTotal();
            unitCost.TextChanged += (sender, args) => RefreshTotal();

            FilterProducts();
            if (existing != null)
            {
                products.SelectedItem = existing.Product;
                quantity.Text = existing.Quantity.ToString(Peso.Culture);
                unitCost.Text = existing.UnitCost.ToString("0.00", Peso.Culture);
            }
            ActiveControl = existing == null ? search : quantity;
        }

        private void FilterProducts()
        {
            var selected = products.SelectedItem;
            string query = search.Text.Trim();
            products.BeginUpdate();
            products.Items.Clear();
            foreach (var product in catalog)
                if (BarcodeHelper.MatchesSearch(product, query)) products.Items.Add(product);
            if (selected != null && products.Items.Contains(selected)) products.SelectedItem = selected;
            products.EndUpdate();
            ProductChanged(this, EventArgs.Empty);
        }

        private void SelectSearchResult(object sender, KeyEventArgs args)
        {
            if (args.KeyCode != Keys.Enter) return;
            args.SuppressKeyPress = true;
            var exact = BarcodeHelper.FindMatches(catalog, search.Text);
            if (exact.Count == 1 && products.Items.Contains(exact[0]))
                products.SelectedItem = exact[0];
            else if (products.Items.Count == 1)
                products.SelectedIndex = 0;
            else if (products.SelectedItem == null)
            {
                error.Text = products.Items.Count == 0 ? "No products match that search." : "Select a product from the list.";
                if (products.Items.Count > 0) products.Focus();
                return;
            }
            FocusQuantity();
        }

        private void FocusQuantity()
        {
            if (products.SelectedItem == null) return;
            quantity.Focus();
            quantity.SelectAll();
        }

        private void ProductChanged(object sender, EventArgs args)
        {
            var product = products.SelectedItem as Product;
            if (product != null && product != lastSelected)
            {
                lastSelected = product;
                unitCost.Text = product.CostPrice.ToString("0.00", Peso.Culture);
            }
            if (product != null)
                stock.Text = ProductUnits.FormatQuantity(product.StockQuantity, product.UnitOfMeasurement) + " on hand";
            else if (catalog.Count == 0)
                stock.Text = "Add a product in Inventory before creating an order.";
            else
                stock.Text = products.Items.Count == 0 ? "No products match that search." : "Select a product to see its stock on hand.";
            RefreshTotal();
        }

        private bool TryQuantity(out int value) =>
            int.TryParse(quantity.Text.Trim(), NumberStyles.None, Peso.Culture, out value) && value > 0;

        private bool TryUnitCost(out decimal value) =>
            decimal.TryParse(unitCost.Text.Trim(), NumberStyles.Currency, Peso.Culture, out value) &&
            value >= 0 && value <= MaxUnitCost && decimal.Round(value, 2) == value;

        private void RefreshTotal()
        {
            error.Text = string.Empty;
            total.Text = products.SelectedItem is Product && TryQuantity(out int units) && TryUnitCost(out decimal cost)
                ? "Line total   " + (units * cost).ToString("C2", Peso.Culture)
                : "Line total   —";
        }

        private void SaveItem(object sender, EventArgs args)
        {
            if (!(products.SelectedItem is Product product))
            {
                error.Text = "Select a product to order.";
                search.Focus();
                return;
            }
            if (!TryQuantity(out int units))
            {
                error.Text = "Enter a whole quantity greater than zero.";
                quantity.Focus();
                return;
            }
            if (!TryUnitCost(out decimal cost))
            {
                error.Text = "Enter a valid, nonnegative unit cost with up to two decimals.";
                unitCost.Focus();
                return;
            }

            Item = new PurchaseOrderItemDraft(product, units, cost);
            DialogResult = DialogResult.OK;
        }

        private TextBox AddInput(RoundedCorners corners, string name, int left, int top, int width, int tabIndex)
        {
            Controls.Add(LabelAt(name, left, top, width, 21, 10f, FontStyle.Bold, UiTheme.PrimaryDark));
            var panel = new Panel
            {
                Location = new Point(left, top + 24), Size = new Size(width, 40),
                BackColor = UiTheme.MainBackground, TabIndex = tabIndex
            };
            var input = new TextBox
            {
                AccessibleName = name, Location = new Point(12, 10), Size = new Size(width - 24, 23),
                BorderStyle = BorderStyle.None, BackColor = UiTheme.MainBackground, ForeColor = UiTheme.PrimaryDark
            };
            panel.Controls.Add(input);
            Controls.Add(panel);
            corners.SetCardBorder(panel, 8);
            return input;
        }

        private Button AddButton(RoundedCorners corners, string text, int left, int width, int tabIndex, bool primary)
        {
            var button = new Button
            {
                Text = text, Location = new Point(left, 469), Size = new Size(width, 42), TabIndex = tabIndex,
                BackColor = primary ? UiTheme.PrimaryYellow : UiTheme.InputBackground,
                ForeColor = UiTheme.PrimaryDark, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderColor = UiTheme.InputBorder;
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            Controls.Add(button);
            corners.SetCornerRadius(button, 8);
            return button;
        }

        private Label LabelAt(string text, int left, int top, int width, int height, float size, FontStyle style, Color color) =>
            new Label
            {
                Location = new Point(left, top), Size = new Size(width, height), Text = text,
                Font = new Font(Font.FontFamily, size, style), ForeColor = color, UseCompatibleTextRendering = true
            };

        protected override void Dispose(bool disposing)
        {
            if (disposing) components.Dispose();
            base.Dispose(disposing);
        }
    }

    internal sealed class PurchaseOrderItemDraft
    {
        internal Product Product { get; }
        internal int Quantity { get; }
        internal decimal UnitCost { get; }
        internal decimal LineTotal => Quantity * UnitCost;

        internal PurchaseOrderItemDraft(Product product, int quantity, decimal unitCost)
        {
            Product = product;
            Quantity = quantity;
            UnitCost = unitCost;
        }
    }
}
