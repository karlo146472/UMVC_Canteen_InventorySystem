using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.UserControls.Admin;

namespace UMVC_Canteen_InventorySystem.UserControls
{
    public partial class ucPOS : UserControl
    {
        public ucPOS()
        {
            Controls.Add(new ucAdminPointOfSale(true) { Dock = DockStyle.Fill });
        }
    }
}
