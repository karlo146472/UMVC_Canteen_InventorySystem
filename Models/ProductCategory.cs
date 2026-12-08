namespace UMVC_Canteen_InventorySystem.Models
{
    public class ProductCategory
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }

        public override string ToString()
        {
            return CategoryName;
        }
    }
}
