using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class AdminConfirmationDialog : Form
    {
        public AdminConfirmationDialog()
        {
            InitializeComponent();
            roundedCorners.SetCornerRadius(this, 16);
            roundedCorners.SetCornerRadius(detail, 8);
            roundedCorners.SetCornerRadius(backButton, 8);
        }

        internal AdminConfirmationDialog(string title, string message, string detailText, string returnButtonText)
            : this()
        {
            Text = title;
            heading.Text = title;
            description.Text = message;
            detail.Text = detailText;
            backButton.Text = returnButtonText;
        }
    }
}
