using System.Collections.Generic;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Interfaces
{
    public interface IProductRepository
    {
        System.Collections.Generic.IList<Product> GetAll();
        int Add(Product product);
        void Update(Product product);
    }
}
