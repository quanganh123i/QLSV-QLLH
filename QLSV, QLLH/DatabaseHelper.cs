using System.Configuration;
using System.Data.SqlClient;

namespace QLSV__QLLH
{
    public static class DatabaseHelper
    {
        public static SqlConnection GetConnection()
        {
            var connStr = ConfigurationManager.ConnectionStrings["QLSVConnection"].ConnectionString;
            return new SqlConnection(connStr);
        }
    }
}

