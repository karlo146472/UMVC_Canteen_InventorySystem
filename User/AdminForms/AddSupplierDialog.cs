using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Utilities;
using System;
using System.Data;
using UMVC_Canteen_InventorySystem.Repositories;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class AddSupplierDialog : Form
    {
        private readonly int? supplierId;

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
            supplierId = (int)supplier["SupplierID"];
            Text = heading.Text = "Supplier details";
            subtitle.Text = "Edit contact information or set this supplier inactive.";
            contactPersonLabel.Text = "Contact person";
            contactNumberLabel.Text = "Contact number";
            emailLabel.Text = "Email";
            addressLabel.Text = "Business address";
            supplierStatusLabel.Text = "Supplier status";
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

        private async void SaveSupplier(object sender, EventArgs e)
        {
            if (SupplierName.Length == 0)
            {
                MessageBox.Show(this, "Enter a supplier name.", "Supplier details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                supplierName.Focus();
                return;
            }
            if (!supplierId.HasValue)
            {
                var requiredFields = new[]
                {
                    (Field: contactPerson, Message: "Enter a contact person."),
                    (Field: contactNumber, Message: "Enter a contact number."),
                    (Field: email, Message: "Enter an email address."),
                    (Field: address, Message: "Enter the business address.")
                };
                foreach (var required in requiredFields)
                {
                    if (!string.IsNullOrWhiteSpace(required.Field.Text)) continue;
                    MessageBox.Show(this, required.Message, "Supplier details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    required.Field.Focus();
                    return;
                }

                if (supplierStatus.SelectedIndex < 0)
                {
                    MessageBox.Show(this, "Select a supplier status.", "Supplier details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    supplierStatus.Focus();
                    return;
                }
            }

            if (EmailAddress.Length > 0 && !EmailAddress.Contains("@"))
            {
                MessageBox.Show(this, "Enter a valid email address.", "Supplier details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                email.Focus();
                return;
            }
            string name = SupplierName;
            string contact = ContactPerson;
            string addressText = SupplierAddress;
            string emailAddress = EmailAddress;
            string phone = PhoneNumber;
            bool active = SupplierActive;
            try
            {
                await ButtonLoading.RunAsync(save, "Saving…", () =>
                {
                    if (supplierId is int id)
                        CanteenStore.UpdateSupplier(id, name, contact, addressText, emailAddress, phone, active);
                    else
                        CanteenStore.CreateSupplier(name, contact, addressText, emailAddress, phone, active);
                });
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, exception.Message, "Save supplier", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
