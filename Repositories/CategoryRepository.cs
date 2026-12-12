using System;
using System.Collections.Generic;
using System.Data;
using UMVC_Canteen_InventorySystem.Interfaces;
using UMVC_Canteen_InventorySystem.Models;

namespace UMVC_Canteen_InventorySystem.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IDatabaseConnection database;

        public CategoryRepository(IDatabaseConnection database)
        {
            this.database = database ?? throw new ArgumentNullException(nameof(database));
        }

        public IList<ProductCategory> GetAll()
        {
            var categories = new List<ProductCategory>();
            using (IDbConnection connection = database.GetConnection())
            using (IDbCommand command = connection.CreateCommand())
            {
                command.CommandText = "SELECT CategoryID, CategoryName, Description FROM categories WHERE IsActive=TRUE ORDER BY CategoryName;";
                connection.Open();
                using (IDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new ProductCategory
                        {
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            CategoryName = Convert.ToString(reader["CategoryName"]),
                            Description = reader["Description"] == DBNull.Value ? string.Empty : Convert.ToString(reader["Description"])
                        });
                    }
                }
            }
            return categories;
        }
    }
}
