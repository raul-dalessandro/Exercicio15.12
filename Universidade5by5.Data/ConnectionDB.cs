using Microsoft.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;

namespace Universidade5by5.Data
{
    public static class ConnectionDB
    {
        private static string _connectionString = null; //lembrei de tirar ;)

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
