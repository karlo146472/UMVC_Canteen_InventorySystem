using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UMVC_Canteen_InventorySystem.Models
{
    public class Product
    {
        public int ProductID { get; set; }

        public int? SupplierID { get; set; }

        public string SupplierName { get; set; }

        public int CategoryID { get; set; }

        public string CategoryName { get; set; }

        public string ProductCode { get; set; }

        public string Barcode { get; set; }

        public string ProductName { get; set; }

        public string Description { get; set; }

        public decimal SellingPrice { get; set; }

        public decimal CostPrice { get; set; }

        public string UnitOfMeasurement { get; set; }

        public int StockQuantity { get; set; }

        public int CriticalStockLevel { get; set; }

        public string ProductImage { get; set; }

        public bool IsActive { get; set; }
    }
}
    
