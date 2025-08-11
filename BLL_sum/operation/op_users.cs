using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL_sum.DB_conn;
using DAL_sum.entities;
using System.Data.SqlClient;
using System.Data;

namespace BLL_sum.operation
{
    public class op_users
    {
        db_connection cn=new db_connection();
        public void users_insert(et_users etn)
        {
            cn.cmd = new SqlCommand("sp_users", cn.connect());
            cn.cmd.CommandType=CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@name", etn.u_name);
            cn.cmd.Parameters.AddWithValue("@add", etn.u_add);
            cn.cmd.Parameters.AddWithValue("@age", etn.u_age);
            cn.cmd.Parameters.AddWithValue("@gndr", etn.u_gndr);
            cn.cmd.Parameters.AddWithValue("@phno", etn.u_phno);
            cn.cmd.Parameters.AddWithValue("@email", etn.u_email);
            cn.cmd.Parameters.AddWithValue("@flag", 1);
            cn.cmd.Parameters.AddWithValue("@uid", 2);
            cn.cmd.ExecuteNonQuery();
        }
       

    }
}
