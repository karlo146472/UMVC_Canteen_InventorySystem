using System.Windows.Forms;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class ActivityDetailsDialog : Form
    {
        public ActivityDetailsDialog()
        {
            InitializeComponent();
            roundedCorners.SetCornerRadius(this, 14);
            roundedCorners.SetCornerRadius(closeButton, 8);
        }

        internal ActivityDetailsDialog(string details) : this()
        {
            recordedDetails.Text = details;
            recordedDetails.SelectionStart = 0;
            closeButton.Focus();
        }
    }
}
