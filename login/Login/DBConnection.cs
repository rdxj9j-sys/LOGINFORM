using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Configuration;

namespace Login
{
    public class DBConnection
    {
        private string ConnectionString;
        public DBConnection()
        {
            ConnectionString= ConfigurationManager.ConnectionStrings["MyDbConnection"].ToString();

        }
    }
}
