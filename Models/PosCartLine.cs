namespace UMVC_Canteen_InventorySystem.Models
{
    public class PosCartLine
    {
        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => Product == null ? 0m : Product.SellingPrice * Quantity;
    }
}
