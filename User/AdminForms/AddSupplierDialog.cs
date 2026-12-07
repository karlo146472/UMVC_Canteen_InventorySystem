using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class AddSupplierDialog : Form
    {
        public AddSupplierDialog()
        {
            InitializeComponent();
            InventoryInputHint.Set(supplierName, "Enter supplier name");
            InventoryInputHint.Set(supplierId, "Enter supplier ID");
            InventoryInputHint.Set(contactPerson, "Enter full name");
            InventoryInputHint.Set(email, "name@company.com");
            InventoryInputHint.Set(contactNumber, "Enter phone number");
            InventoryInputHint.Set(address, "Enter street address, city, and postal code");
            ActiveControl = supplierName;
        }
    }
}
