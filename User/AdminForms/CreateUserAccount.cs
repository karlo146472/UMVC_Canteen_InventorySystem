using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class CreateUserAccount : Form
    {
        public CreateUserAccount()
        {
            InitializeComponent();
            InventoryInputHint.Set(fullName, "Enter full name", showWhileFocused: true);
            InventoryInputHint.Set(workEmail, "name@umvc.example");
            InventoryInputHint.Set(password, "password");
            role.SelectedIndex = 0;
            ActiveControl = fullName;
        }
    }
}
