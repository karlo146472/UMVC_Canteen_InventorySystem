using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;
using System;
using System.Data;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class AddSupplierDialog : Form
    {
        public AddSupplierDialog()
        {
            InitializeComponent();
            InventoryInputHint.Set(supplierName, "Enter supplier name");
            InventoryInputHint.Set(contactPerson, "Enter full name");
            InventoryInputHint.Set(email, "name@company.com");
            InventoryInputHint.Set(contactNumber, "Enter phone number");
            InventoryInputHint.Set(address, "Enter street address, city, and postal code");
            supplierStatus.SelectedIndex = 0;
            ActiveControl = supplierName;
            save.Click += SaveSupplier;
            cancel.Click += (sender, args) => { DialogResult = DialogResult.Cancel; Close(); };
            close.Click += (sender, args) => { DialogResult = DialogResult.Cancel; Close(); };
        }

        internal AddSupplierDialog(DataRow supplier) : this()
        {
            Text = heading.Text = "Supplier details";
            subtitle.Text = "Edit contact information or set this supplier inactive.";
            supplierName.Text = Convert.ToString(supplier["SupplierName"]);
            contactPerson.Text = Convert.ToString(supplier["ContactPerson"]);
            contactNumber.Text = Convert.ToString(supplier["Phone"]);
            email.Text = Convert.ToString(supplier["Email"]);
            address.Text = Convert.ToString(supplier["Address"]);
            supplierStatus.SelectedIndex = Convert.ToBoolean(supplier["IsActive"]) ? 0 : 1;
            save.Text = "Save changes";
        }

        internal bool SupplierActive => supplierStatus.SelectedIndex == 0;

        public string SupplierName => supplierName.Text.Trim();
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
