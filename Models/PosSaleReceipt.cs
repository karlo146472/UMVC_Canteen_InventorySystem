using System;
using System.Collections.Generic;

namespace UMVC_Canteen_InventorySystem.Models
{
    public class PosSaleReceipt
    {
        public int SaleID { get; set; }
        public string ReceiptNumber { get; set; }
        public string CashierName { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime PaidAt { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }
        public decimal AmountTendered { get; set; }
        public decimal Change { get; set; }
        public IList<PosCartLine> Items { get; set; } = new List<PosCartLine>();
    }
}
