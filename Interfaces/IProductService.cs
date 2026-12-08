using System.Collections.Generic;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Interfaces
{
    public interface IProductService
    {
        System.Collections.Generic.IList<Product> GetProducts();
        System.Collections.Generic.IList<ProductCategory> GetCategories();
        void SaveProduct(Product product);
        string GetStockStatus(Product product);
    }
}
