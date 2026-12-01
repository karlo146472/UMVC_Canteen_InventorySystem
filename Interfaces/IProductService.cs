using System.Collections.Generic;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Interfaces
{
    public interface IProductService
    {
        List<Product> GetProducts();

        string GetStockStatus(Product product);
    }
}