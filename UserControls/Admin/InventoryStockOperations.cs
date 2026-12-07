using System;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class InventoryStockOperations : UserControl
    {
        private enum Operation { StockIn, StockOut, Adjustment }
        private Operation selected;

        public InventoryStockOperations()
        {
            InitializeComponent();
            InventoryInputHint.Set(product, "Select product");
        }

        private void SelectIn(object sender, EventArgs e) => SelectOperation(Operation.StockIn);
        private void SelectOut(object sender, EventArgs e) => SelectOperation(Operation.StockOut);
        private void SelectAdjustment(object sender, EventArgs e) => SelectOperation(Operation.Adjustment);
        private void ReturnToInventory(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventory();

        private void SelectOperation(Operation operation)
        {
            if (selected == operation) return;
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
                    break;
            }
            source.AccessibleName = sourceLabel.Text;
            quantity.AccessibleName = quantityLabel.Text;
            reference.AccessibleName = referenceLabel.Text;
        }

        private static void SetTab(Button button, bool selected)
        {
            button.BackColor = selected ? UiTheme.PrimaryDark : System.Drawing.Color.White;
            button.ForeColor = selected ? System.Drawing.Color.White : UiTheme.PrimaryDark;
            button.FlatAppearance.BorderSize = selected ? 0 : 1;
        }
    }
}
