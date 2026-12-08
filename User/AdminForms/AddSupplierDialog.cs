using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;
using System;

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
            save.Click += SaveSupplier;
            cancel.Click += (sender, args) => { DialogResult = DialogResult.Cancel; Close(); };
            close.Click += (sender, args) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        public string SupplierName => supplierName.Text.Trim();
        public string SupplierCode => supplierId.Text.Trim();
        public string ContactPerson => contactPerson.Text.Trim();
        public string EmailAddress => email.Text.Trim();
        public string PhoneNumber => contactNumber.Text.Trim();
        public string SupplierAddress => address.Text.Trim();

        private void SaveSupplier(object sender, EventArgs e)
        {
            if (SupplierName.Length == 0)
            {
                MessageBox.Show(this, "Enter a supplier name.", "Supplier details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                supplierName.Focus();
                return;
            }
            if (EmailAddress.Length > 0 && !EmailAddress.Contains("@"))
            {
                MessageBox.Show(this, "Enter a valid email address.", "Supplier details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                email.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
