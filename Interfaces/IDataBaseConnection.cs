using System.Data;

namespace UMVC_Canteen_InventorySystem.Interfaces
{
    public interface IDatabaseConnection
    {
        IDbConnection GetConnection();
    }
}
