using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;

namespace QLCGP.Data
{
    public class DBConnection
    {
        private string connStr = ConfigurationManager.ConnectionStrings["conn"].ConnectionString;

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }
    }
}
