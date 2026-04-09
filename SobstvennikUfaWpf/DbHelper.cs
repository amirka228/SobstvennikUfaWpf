using System.Configuration;
using System.Data.SqlClient;

namespace SobstvennikUfaWpf
{
    public class DbHelper
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString
            );
        }
    }
}