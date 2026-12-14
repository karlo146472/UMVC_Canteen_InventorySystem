using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Utilities;

namespace UMVC_Canteen_InventorySystem.Forms.AdminForms
{
    public partial class PosRefundCompleteDialog : Form
    {
        public PosRefundCompleteDialog()
        {
            InitializeComponent();
        }

        internal PosRefundCompleteDialog(PosSaleReceipt receipt) : this()
        {
            subtitle.Text = $"Receipt {receipt.ReceiptNumber} has been refunded.";
            refundMethod.Text = receipt.PaymentMethod == "Cash" ? "Cash to return" : "Card refund recorded";
            cashAmount.Text = receipt.Total.ToString("C2", Peso.Culture);
        }
    }
}
