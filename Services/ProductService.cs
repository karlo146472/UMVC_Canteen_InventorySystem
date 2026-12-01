using System.Collections.Generic;
using UMVC_Canteen_InventorySystem.Models;
using UMVC_Canteen_InventorySystem.Interfaces;

namespace UMVC_Canteen_InventorySystem.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository repository;

        public ProductService(IProductRepository repository)
        {
            this.repository = repository;
        }

        public List<Product> GetProducts()
        {
            return repository.GetActiveProducts();
        }

        public string GetStockStatus(Product product)
        {
            if (product.StockQuantity <= 0)
            {
                return "Out of Stock";
            }

            if (product.StockQuantity <= product.CriticalStockLevel)
            {
                return "Low Stock";
            }

            return "In Stock";
        }
    }
}