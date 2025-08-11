using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_sum.DB_conn
{
    public class db_connection
    {
        public SqlConnection conn;
        public SqlCommand cmd;
        public SqlDataReader dr;
        public SqlDataAdapter da;

        public SqlConnection connect()
        {
            conn = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\SHAMSI\OneDrive\Documents\summarize_db.mdf;Integrated Security=True;Connect Timeout=30;");
            conn.Open();
            return conn;
        }

    }
}
