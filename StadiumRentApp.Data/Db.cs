using System.Configuration;
using System.Data.SqlClient;

namespace StadiumRentApp.Data
{
    public static class Db
    {
        public static SqlConnection CreateConnection()
        {
            string cs = ConfigurationManager.ConnectionStrings["StadiumDB"].ConnectionString;
            return new SqlConnection(cs);
        }
    }
}
