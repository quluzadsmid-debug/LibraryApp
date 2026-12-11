using System.Configuration;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public static class DbHelper
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["LibraryConn"].ConnectionString);
        }
    }
}