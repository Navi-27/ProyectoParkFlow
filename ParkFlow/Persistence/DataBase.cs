using MySqlConnector;
using ParkFlow.Tools;

namespace ParkFlow.Persistence
{
    internal static class Database
    {
        public static MySqlConnection CreateConnection()
        {
            return new MySqlConnection(Config.ConnectionString);
        }
    }
}