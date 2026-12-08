using System.Collections.Generic;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Interfaces
{
    public interface ICategoryRepository
    {
        IList<ProductCategory> GetAll();
    }
}
