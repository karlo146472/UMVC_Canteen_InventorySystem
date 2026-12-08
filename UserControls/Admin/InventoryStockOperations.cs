using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class InventoryStockOperations : UserControl
    {
        private enum Operation { StockIn, StockOut, Adjustment }
        private Operation selected;
        private readonly List<StockProduct> sampleProducts = CreateSampleProducts();
        private bool initializing;

        public InventoryStockOperations()
        {
            InitializeComponent();
            ApplyCornerRadiusSettings();
            InventoryInputHint.Set(product, "Select product");
            initializing = true;
            product.Items.Clear();
            product.Items.AddRange(sampleProducts.Cast<object>().ToArray());
            if (product.Items.Count > 0) product.SelectedIndex = 0;
            product.SelectedIndexChanged += ProductChanged;
            quantity.TextChanged += QuantityChanged;
            record.Click += RecordMovement;
            cancel.Click += ReturnToInventory;
            SelectOperation(Operation.StockIn);
            AddSampleHistory();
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
            reference.Clear();
            notes.Clear();

            switch (operation)
            {
                case Operation.StockOut:
                    entryTitle.Text = record.Text = "Record stock out";
                    quantityLabel.Text = "Quantity removed";
                    sourceLabel.Text = "Reason";
                    source.Items.AddRange(new object[] { "Damaged", "Expired" });
                    referenceLabel.Text = "Batch reference (optional)";
                    difference.Text = "Removed quantity";
                    guideTitle.Text = "Stock out guidance";
                    guideText.Text = "Choose Damaged or Expired so the removal can be reconciled.\r\nUse Adjustment instead when a physical count differs from the system.";
                    break;
                case Operation.Adjustment:
                    entryTitle.Text = "Record stock adjustment";
                    record.Text = "Save adjustment";
                    quantityLabel.Text = "Counted quantity";
                    sourceLabel.Text = "Reason";
                    source.Items.Add("Physical count correction");
                    referenceLabel.Text = "Count reference (optional)";
                    difference.Text = "Quantity variance";
                    guideTitle.Text = "Adjustment guidance";
                    guideText.Text = "Use a verified count, not a delivery or disposal quantity.\r\nRecord why the count changed. The variance is saved in movement history.";
                    break;
                default:
                    entryTitle.Text = record.Text = "Record stock in";
                    quantityLabel.Text = "Quantity received";
                    sourceLabel.Text = "Supplier";
                    referenceLabel.Text = "Supplier reference";
                    difference.Text = "Incoming quantity";
                    guideTitle.Text = "When to use each type";
                    guideText.Text = "Stock out: record damaged or expired items with a reason.\r\nAdjustment: enter the counted quantity and explain the variance.";
                    source.Items.AddRange(new object[] { "Northline Foods", "Daily Bakehouse" });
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

        private void UpdateImpact()
        {
            StockProduct selectedProduct = product.SelectedItem as StockProduct;
            int amount;
            int.TryParse(quantity.Text, out amount);
            int currentStock = selectedProduct == null ? 0 : selectedProduct.StockQuantity;
            int variance = selected == Operation.Adjustment ? amount - currentStock :
                selected == Operation.StockOut ? -amount : amount;
            current.Text = "Current quantity: " + currentStock;
            difference.Text = (selected == Operation.StockOut ? "Quantity removed: " :
                selected == Operation.Adjustment ? "Quantity variance: " : "Incoming quantity: ") +
                (selected == Operation.Adjustment && amount > 0 ? variance.ToString("+0;-0;0") : amount.ToString());
            result.Text = "New quantity after save: " + Math.Max(0, currentStock + variance);
        }

        private void RecordMovement(object sender, EventArgs e)
        {
            StockProduct selectedProduct = product.SelectedItem as StockProduct;
            int amount;
            if (selectedProduct == null)
            {
                MessageBox.Show(this, "Select a product first.", "Stock operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                product.Focus();
                return;
            }
            if (!int.TryParse(quantity.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out amount) || amount <= 0)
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

            int newStock = selected == Operation.Adjustment ? amount :
                selected == Operation.StockIn ? selectedProduct.StockQuantity + amount : selectedProduct.StockQuantity - amount;
            if (newStock < 0)
            {
                MessageBox.Show(this, "The quantity removed cannot exceed the current stock.", "Stock operation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                quantity.Focus();
                return;
            }

            int change = newStock - selectedProduct.StockQuantity;
            selectedProduct.StockQuantity = newStock;
            string movementType = selected == Operation.StockIn ? "Stock in" : selected == Operation.StockOut ? "Stock out" : "Adjustment";
            string details = Convert.ToString(source.SelectedItem);
            if (!string.IsNullOrWhiteSpace(reference.Text)) details += " · " + reference.Text.Trim();
            if (!string.IsNullOrWhiteSpace(notes.Text)) details += " · " + notes.Text.Trim();
            history.Rows.Insert(0, DateTime.Now.ToString("h:mm tt"), selectedProduct.Name, movementType,
                change > 0 ? "+" + change : change.ToString(), details, "Current cashier");
            quantity.Clear();
            reference.Clear();
            notes.Clear();
            UpdateImpact();
            MessageBox.Show(this, "Stock updated for " + selectedProduct.Name + ".", "Stock operation saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AddSampleHistory()
        {
            history.Rows.Add("2:18 PM", "Oat Cookies", "Stock in", "+10", "Northline Foods · PO-1048", "Maya Santos");
            history.Rows.Add("1:42 PM", "Iced Coffee", "Stock out", "-2", "Damaged · Batch 02", "Maya Santos");
            history.Rows.Add("12:56 PM", "Butter Croissant", "Adjustment", "+1", "Physical count correction", "Maya Santos");
        }

        private static List<StockProduct> CreateSampleProducts() => new List<StockProduct>
        {
            new StockProduct("Iced Coffee", "DRK-101", 36),
            new StockProduct("Sea Salt Chips", "SNK-204", 24),
            new StockProduct("Butter Croissant", "BKY-301", 12),
            new StockProduct("Fresh Milk", "ESS-412", 18),
            new StockProduct("Sparkling Water", "DRK-115", 30),
            new StockProduct("Oat Cookies", "SNK-426", 5)
        };

        private sealed class StockProduct
        {
            public StockProduct(string name, string code, int stockQuantity)
            { Name = name; Code = code; StockQuantity = stockQuantity; }
            public string Name { get; private set; }
            public string Code { get; private set; }
            public int StockQuantity { get; set; }
            public override string ToString() => Name + "  ·  " + Code;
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
            roundedCorners.SetCornerRadius(entry, 15);
            roundedCorners.SetCornerRadius(productBox, 8);
            roundedCorners.SetCornerRadius(quantityBox, 8);
            roundedCorners.SetCornerRadius(sourceBox, 8);
            roundedCorners.SetCornerRadius(referenceBox, 8);
            roundedCorners.SetCornerRadius(notesBox, 8);
            roundedCorners.SetCornerRadius(cancel, 9);
            roundedCorners.SetCornerRadius(record, 9);
            roundedCorners.SetCornerRadius(impact, 15);
            roundedCorners.SetCornerRadius(guidance, 15);
            roundedCorners.SetCornerRadius(historyFrame, 13);
        }
    }
}
