using System.Data;
using MySql.Data.MySqlClient;
using UMVC_Canteen_InventorySystem.Interfaces;

namespace UMVC_Canteen_InventorySystem
{
    public class Database : IDatabaseConnection
    {
        private readonly string connectionString =
            "server=localhost;" +
            "port=3306;" +
            "database=umvc_canteen_inventory_system;" +
            "uid=root;" +
            "pwd=NewPassword123;";

        public IDbConnection GetConnection()
        {
            return new MySqlConnection(System.Environment.GetEnvironmentVariable("UMVC_DB_CONNECTION") ?? connectionString);
        }
    }
}
