using System;
using System.Drawing;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.UserControls.Clerk;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.ClerkForms
{
    public partial class frmClerkAddProduct : Form
    {
        private readonly Func<string, bool> isDuplicateCode;

        internal ClerkInventoryItem CreatedProduct { get; private set; }

        public frmClerkAddProduct()
        {
            InitializeComponent();
            cmbCategory.SelectedIndex = 0;
            cmbPrimarySupplier.SelectedIndex = 0;
        }

        internal frmClerkAddProduct(string[] categories, string[] suppliers, Func<string, bool> isDuplicateCode) : this()
        {
            this.isDuplicateCode = isDuplicateCode;

            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Select category");
            cmbCategory.Items.AddRange(categories);
            cmbCategory.SelectedIndex = 0;

            if (suppliers.Length > 0)
            {
                cmbPrimarySupplier.Items.Clear();
                cmbPrimarySupplier.Items.Add("Select supplier");
                cmbPrimarySupplier.Items.AddRange(suppliers);
                cmbPrimarySupplier.SelectedIndex = 0;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode)
            {
                InventoryInputHint.Set(txtProductCode, "Enter product code", true);
                InventoryInputHint.Set(txtProductName, "Enter product name", true);
                if (Owner is ClerkMainForm clerk)
                    ApplyClerkFonts(clerk);
            }

            base.OnLoad(e);
        }

        private void btnCreateProduct_Click(object sender, EventArgs e)
        {
            string code = txtProductCode.Text.Trim();
            string name = txtProductName.Text.Trim();

            if (code.Length == 0)
            {
                ShowValidation(txtProductCode, "Enter a product code.");
                return;
            }

            if (isDuplicateCode?.Invoke(code) == true)
            {
                ShowValidation(txtProductCode, "That product code is already in use.");
                return;
            }

            if (name.Length == 0)
            {
                ShowValidation(txtProductName, "Enter a product name.");
                return;
            }

            if (cmbCategory.SelectedIndex <= 0)
            {
                ShowValidation(cmbCategory, "Select a category.");
                return;
            }

            // Opening stock and prices start at zero. Clerks cannot set them in this dialog.
            CreatedProduct = new ClerkInventoryItem(name, code, (string)cmbCategory.SelectedItem,
                0m, 0m, 0, (int)nudCriticalStockLevel.Value)
            {
                Supplier = cmbPrimarySupplier.SelectedIndex > 0 ? (string)cmbPrimarySupplier.SelectedItem : null,
                Product = { Description = txtDescription.Text.Trim() }
            };
            DialogResult = DialogResult.OK;
        }

        private void ShowValidation(Control input, string message)
        {
            lblValidation.Text = message;
            input.Focus();
        }

        // Reuse the Clerk window's bundled Poppins faces for GDI+ labels and buttons.
        private void ApplyClerkFonts(ClerkMainForm clerk)
        {
            clerk.ApplyPoppins(lblModalTitle, "Poppins", FontStyle.Bold);
            clerk.ApplyPoppins(lblModalDescription, "Poppins", FontStyle.Regular);
            clerk.ApplyPoppins(lblOpeningStock, "Poppins", FontStyle.Regular);
            clerk.ApplyPoppins(lblImageStatus, "Poppins", FontStyle.Regular);

            foreach (Control control in new Control[]
            {
                lblProductInformation, lblPricing, lblStockSettings, lblProductImage,
                lblOpeningStockValue, btnUploadImage, btnCancel, btnCreateProduct
            })
                clerk.ApplyPoppins(control, "Poppins SemiBold", FontStyle.Bold);

            foreach (Control control in new Control[]
            {
                lblProductCode, lblProductName, lblCategory, lblPrimarySupplier, lblDescription,
                lblUnitPrice, lblCostPrice, lblCriticalStockLevel
            })
                clerk.ApplyPoppins(control, "Poppins Medium", FontStyle.Regular);
        }
    }
}
