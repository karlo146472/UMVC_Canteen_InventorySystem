using System;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.UserControls.Admin
{
    public partial class InventoryOverview : UserControl
    {
        public InventoryOverview()
        {
            InitializeComponent();
            InventoryInputHint.Set(search, "Search by product name or code");
            categoryFilter.Items.Add("All categories");
            categoryFilter.SelectedIndex = 0;
            stockFilter.Items.AddRange(new object[] { "All stock levels", "In stock", "Low stock", "Out of stock" });
            stockFilter.SelectedIndex = 0;
        }

        private void OpenAdd(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventoryEditor(false);
        private void OpenEdit(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventoryEditor(true);
        private void OpenStock(object sender, EventArgs e) => (FindForm() as AdminMainForm)?.OpenInventoryStock();
    }
}
