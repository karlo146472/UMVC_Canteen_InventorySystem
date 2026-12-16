using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Repositories;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class InventoryStockOperations : UserControl
    {
        private enum Operation { StockIn, StockOut, Adjustment }
        private Operation selected;
        private readonly List<StockProduct> catalog = new List<StockProduct>();
        private bool initializing;

        public InventoryStockOperations()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            InventoryInputHint.Set(product, "Select product");
            initializing = true;
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            catalog.AddRange(CanteenStore.Catalog.GetProducts().Select(p => new StockProduct(p)));
            product.Items.Clear();
            product.Items.AddRange(catalog.Cast<object>().ToArray());
            if (product.Items.Count > 0) product.SelectedIndex = 0;
            product.SelectedIndexChanged += ProductChanged;
            quantity.TextChanged += QuantityChanged;
            record.Click += RecordMovement;
            cancel.Click += ReturnToInventory;
            SelectOperation(Operation.StockIn);
            LoadHistory();
            initializing = false;
            UpdateImpact();
        }

        private void SelectIn(object sender, EventArgs e) => SelectOperation(Operation.StockIn);
        private void SelectOut(object sender, EventArgs e) => SelectOperation(Operation.StockOut);
        private void SelectAdjustment(object sender, EventArgs e) => SelectOperation(Operation.Adjustment);
        private void ReturnToInventory(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventory();

        private void SelectOperation(Operation operation)
        {
            selected = operation;
            SetTab(stockIn, operation == Operation.StockIn);
            SetTab(stockOut, operation == Operation.StockOut);
            SetTab(adjust, operation == Operation.Adjustment);
            source.Items.Clear();
            quantity.Clear();
            ResetReference();
            notes.Clear();

            switch (operation)
            {
                case Operation.StockOut:
                    entryTitle.Text = record.Text = "Record stock out";
                    quantityLabel.Text = "Quantity removed *";
                    sourceLabel.Text = "Reason *";
                    source.Items.AddRange(new object[] { "Damaged", "Expired" });
                    referenceLabel.Text = "Batch reference";
                    difference.Text = "Removed quantity";
                    guideTitle.Text = "Stock out guidance";
                    guideText.Text = "Choose Damaged or Expired so the removal can be reconciled.\r\nUse Adjustment instead when a physical count differs from the system.";
                    break;
                case Operation.Adjustment:
                    entryTitle.Text = "Record stock adjustment";
                    record.Text = "Save adjustment";
                    quantityLabel.Text = "Counted quantity *";
                    sourceLabel.Text = "Reason *";
                    source.Items.Add("Physical count correction");
                    referenceLabel.Text = "Count reference";
                    difference.Text = "Quantity variance";
                    guideTitle.Text = "Adjustment guidance";
                    guideText.Text = "Use a verified count, not a delivery or disposal quantity.\r\nRecord why the count changed. The variance is saved in movement history.";
                    break;
                default:
                    entryTitle.Text = record.Text = "Record stock in";
                    quantityLabel.Text = "Quantity received *";
                    sourceLabel.Text = "Supplier *";
                    referenceLabel.Text = "Supplier reference";
                    difference.Text = "Incoming quantity";
                    guideTitle.Text = "When to use each type";
                    guideText.Text = "Stock out: record damaged or expired items with a reason.\r\nAdjustment: enter the counted quantity and explain the variance.";

                    foreach (System.Data.DataRow supplier in CanteenStore.Suppliers().Rows)
                        source.Items.Add(new SupplierChoice((int)supplier["SupplierID"], (string)supplier["SupplierName"]));
                    break;
            }
            if (source.Items.Count > 0) source.SelectedIndex = 0;
            source.Enabled = source.Items.Count > 0;
            record.Enabled = true;
            source.AccessibleName = sourceLabel.Text;
            quantity.AccessibleName = quantityLabel.Text;
            reference.AccessibleName = referenceLabel.Text;
            UpdateImpact();
        }

        private void ProductChanged(object sender, EventArgs e)
        {
            if (!initializing) UpdateImpact();
        }

        private void QuantityChanged(object sender, EventArgs e)
        {
            if (!initializing) UpdateImpact();
        }

        private void ResetReference()
        {
            reference.ReadOnly = selected != Operation.StockIn;
            reference.Text = reference.ReadOnly
                ? CanteenStore.NewReference(selected == Operation.StockOut ? "BATCH" : "COUNT")
                : string.Empty;
        }

        private void UpdateImpact()
        {
            StockProduct selectedProduct = product.SelectedItem as StockProduct;
            string unit = selectedProduct?.UnitOfMeasurement;
            quantityUnit.Text = ProductUnits.IsValid(unit) ? unit : selectedProduct != null ? "units" : string.Empty;
            quantity.AccessibleName = quantityLabel.Text +
                (quantityUnit.Text.Length == 0 ? string.Empty : " (" + quantityUnit.Text + ")");
            int amount;
            int.TryParse(quantity.Text, out amount);
            int currentStock = selectedProduct == null ? 0 : selectedProduct.StockQuantity;
            int variance = selected == Operation.Adjustment ? amount - currentStock :
                selected == Operation.StockOut ? -amount : amount;
            current.Text = "Current quantity: " + ProductUnits.FormatStockQuantity(currentStock, unit);
            difference.Text = (selected == Operation.StockOut ? "Quantity removed: " :
                selected == Operation.Adjustment ? "Quantity variance: " : "Incoming quantity: ") +
                (selected == Operation.Adjustment && amount > 0
                    ? (variance > 0 ? "+" : string.Empty) + ProductUnits.FormatStockQuantity(variance, unit)
                    : ProductUnits.FormatStockQuantity(amount, unit));
            result.Text = "New quantity after save: " + ProductUnits.FormatStockQuantity(Math.Max(0, currentStock + variance), unit);
        }

        private async void RecordMovement(object sender, EventArgs e)
        {
            StockProduct selectedProduct = product.SelectedItem as StockProduct;
            int amount;
            if (selectedProduct == null)
            {
                MessageBox.Show(this, "Select a product first.", "Stock operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                product.Focus();
                return;
            }
            if (!int.TryParse(quantity.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out amount) || (selected != Operation.Adjustment && amount == 0))
            {
                MessageBox.Show(this, "Enter a quantity greater than zero.", "Stock operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                quantity.Focus();
                return;
            }
            if (selected == Operation.StockIn && source.SelectedItem == null)
            {
                MessageBox.Show(this, "Select a supplier.", "Stock operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                source.Focus();
                return;
            }
            if (selected != Operation.StockIn && source.SelectedItem == null)
            {
                MessageBox.Show(this, "Select a reason.", "Stock operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                source.Focus();
                return;
            }

            try
            {
                var supplier = source.SelectedItem as SupplierChoice;
                string movement = selected.ToString();
                string referenceText = reference.Text.Trim();
                string note = selected == Operation.StockIn ? notes.Text.Trim() : Convert.ToString(source.SelectedItem) + " · " + notes.Text.Trim();
                selectedProduct.StockQuantity = await ButtonLoading.RunAsync(record, "Recording…",
                    () => CanteenStore.PostStock(selectedProduct.Id, movement, amount, supplier?.Id, referenceText, note));
                quantity.Clear();
                ResetReference();
                notes.Clear();
                UpdateImpact();
                LoadHistory();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Stock operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadHistory()
        {
            history.Rows.Clear();
            foreach (System.Data.DataRow row in CanteenStore.Movements().Rows)
                history.Rows.Add(CanteenStore.LocalDate(row[0]).ToString("g"), row[1], row[2], ProductUnits.FormatStockQuantity(Convert.ToInt64(row[3]), row["UnitOfMeasurement"] as string), row[4], row[5]);
        }

        private sealed class SupplierChoice
        {
            public int Id { get; }
            private string Name { get; }
            internal SupplierChoice(int id, string name) { Id = id; Name = name; }
            public override string ToString() => Name;
        }

        private sealed class StockProduct
        {
            private readonly Product product;

            internal StockProduct(Product product) { this.product = product; }
            public int Id => product.ProductID;
            public string Name => product.ProductName;
            public string UnitOfMeasurement => product.UnitOfMeasurement;
            public int StockQuantity { get => product.StockQuantity; set => product.StockQuantity = value; }
            public override string ToString() => BarcodeHelper.ProductChoice(product);
        }

        private static void SetTab(Button button, bool selected)
        {
            button.BackColor = selected ? UiTheme.PrimaryDark : System.Drawing.Color.White;
            button.ForeColor = selected ? System.Drawing.Color.White : UiTheme.PrimaryDark;
            button.FlatAppearance.BorderSize = selected ? 0 : 1;
        }
        private void ApplyCornerRadiusSettings()
        {
            roundedCorners.SetCornerRadius(stockIn, 9);
            roundedCorners.SetCornerRadius(stockOut, 9);
            roundedCorners.SetCornerRadius(adjust, 9);
            roundedCorners.SetCardBorder(entry, 15);
            roundedCorners.SetCardBorder(productBox, 8);
            roundedCorners.SetCardBorder(quantityBox, 8);
            roundedCorners.SetCardBorder(sourceBox, 8);
            roundedCorners.SetCardBorder(referenceBox, 8);
            roundedCorners.SetCardBorder(notesBox, 8);
            roundedCorners.SetCornerRadius(cancel, 9);
            roundedCorners.SetCornerRadius(record, 9);
            roundedCorners.SetCardBorder(impact, 15);
            roundedCorners.SetCardBorder(guidance, 15);
            roundedCorners.SetCardBorder(historyFrame, 13);
        }
    }
}
