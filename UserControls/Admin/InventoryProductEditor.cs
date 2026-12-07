using System;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class InventoryProductEditor : UserControl
    {
        public InventoryProductEditor()
        {
            InitializeComponent();
            InventoryInputHint.Set(code, "Enter product code");
            InventoryInputHint.Set(productName, "Enter product name");
            InventoryInputHint.Set(category, "Select category");
            InventoryInputHint.Set(supplier, "Select supplier");
            InventoryInputHint.Set(description, "Describe the product");
            InventoryInputHint.Set(unitPrice, "0.00");
            InventoryInputHint.Set(costPrice, "0.00");
            InventoryInputHint.Set(threshold, "Enter threshold");
        }

        public void ShowEditMode()
        {
            heading.Text = "Edit product";
            subtitle.Text = "Manage catalog information and reorder settings.";
            save.Text = "Save changes";
            stockLabel.Text = "Stock on hand";
            managerBadge.Visible = true;
            afterCreation.Visible = false;
        }

        private void ReturnToInventory(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventory();
        private void OpenStock(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventoryStock();
    }
}
