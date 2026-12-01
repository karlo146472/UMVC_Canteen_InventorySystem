using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Forms;

namespace UMVC_Canteen_InventorySystem.UserControls
{
    public partial class ucHistory : UserControl
    {
        public ucHistory()
        {
            InitializeComponent();

        }

        private void ucHistory_Load(object sender, EventArgs e)
        {

        }

        private void btnRequestRefund_Click(object sender, EventArgs e)
        {
            using (RequestRefund requestRefundModal = new RequestRefund())
            {
                requestRefundModal.StartPosition = FormStartPosition.CenterParent;
                requestRefundModal.ShowDialog(this.FindForm());
                requestRefundModal.ShowDialog(this);
            }
        }
    }
}
