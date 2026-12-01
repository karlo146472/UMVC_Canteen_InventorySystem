using System;
using System.Linq;
using System.Windows.Forms;
using UMVC_Canteen_InventorySystem.Interfaces;

namespace UMVC_Canteen_InventorySystem.UserControls
{
    public partial class ucInventory : UserControl
    {
        private readonly IProductService productService;

        // Required for Windows Forms Designer
        public ucInventory()
        {
            InitializeComponent();
        }

        // Used when running the application
        public ucInventory(IProductService productService)
            : this()
        {
            this.productService = productService;

            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var products = productService.GetProducts();

                // Temporary debugging
                MessageBox.Show("Products found: " + products.Count);

                var inventoryData = products.Select(p => new
                {
                    ProductName = p.ProductName,
                    SellingPrice = p.SellingPrice,
                    StockQuantity = p.StockQuantity,
                    StockStatus = productService.GetStockStatus(p)

                }).ToList();

                dgvProducts.AutoGenerateColumns = false;
                dgvProducts.DataSource = inventoryData;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }
    }
}