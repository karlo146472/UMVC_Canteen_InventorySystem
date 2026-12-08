using System;
using System.Collections.Generic;
using UMVC_Canteen_InventorySystem.Interfaces;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository products;
        private readonly ICategoryRepository categories;

        public ProductService(IProductRepository products, ICategoryRepository categories)
        {
            this.products = products ?? throw new ArgumentNullException(nameof(products));
            this.categories = categories ?? throw new ArgumentNullException(nameof(categories));
        }

        public IList<Product> GetProducts() => products.GetAll();

        public IList<ProductCategory> GetCategories() => categories.GetAll();

        public void SaveProduct(Product product)
        {
            if (product == null) throw new ArgumentNullException(nameof(product));
            product.ProductCode = (product.ProductCode ?? string.Empty).Trim();
            product.ProductName = (product.ProductName ?? string.Empty).Trim();
            product.Description = (product.Description ?? string.Empty).Trim();

            if (product.ProductCode.Length == 0) throw new ArgumentException("Enter a product code.");
            if (product.ProductName.Length == 0) throw new ArgumentException("Enter a product name.");
            if (product.ProductCode.Length > 30) throw new ArgumentException("Product code must be 30 characters or fewer.");
            if (product.ProductName.Length > 100) throw new ArgumentException("Product name must be 100 characters or fewer.");
            if (!string.IsNullOrEmpty(product.ProductImage) && product.ProductImage.Length > 255)
                throw new ArgumentException("The image path must be 255 characters or fewer.");
            if (product.CategoryID <= 0) throw new ArgumentException("Select a product category.");
            if (product.SellingPrice < 0 || product.CostPrice < 0) throw new ArgumentException("Prices cannot be negative.");
            if (product.StockQuantity < 0 || product.CriticalStockLevel < 0) throw new ArgumentException("Stock quantities cannot be negative.");

            if (product.ProductID == 0)
            {
                product.IsActive = true;
                product.ProductID = products.Add(product);
            }
            else
            {
                products.Update(product);
            }
        }

        public string GetStockStatus(Product product)
        {
            if (product.StockQuantity <= 0) return "Out of stock";
            if (product.StockQuantity <= product.CriticalStockLevel) return "Low stock";
            return "In stock";
        }
    }
}
