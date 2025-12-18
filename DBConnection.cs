using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace CRUD
{
    public class DBConnection
    {
        private MySqlConnection conn;

        public DBConnection()
        {

            string connStr = "server=localhost;uid=newuser;pwd=Villaluna1017;database=studentdb;SslMode=none;";     
        }

        public MySqlConnection GetConn()
        {
            return conn;
        }
    }
}
