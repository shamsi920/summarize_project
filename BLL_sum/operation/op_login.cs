using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL_sum.DB_conn;
using DAL_sum.entities;



namespace BLL_sum.operation
{
    public class op_login
    {
        db_connection cn = new db_connection();
        public void login_insert(et_login etn)
        {
            cn.cmd = new SqlCommand("sp_log", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@uname", etn.uname);
            cn.cmd.Parameters.AddWithValue("@pswd", etn.pswd);
            cn.cmd.Parameters.AddWithValue("@roles", etn.roles);
            cn.cmd.Parameters.AddWithValue("@flag", 1);
            cn.cmd.Parameters.AddWithValue("@lid", 2);
            cn.cmd.ExecuteNonQuery();
        }
    }
}
