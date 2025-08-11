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
    public class op_feedback
    {
        db_connection cn = new db_connection();
        public void feedback_insert(et_feedback etn)
        {
            cn.cmd = new SqlCommand("sp_feedback", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@uid", etn.u_id);
            cn.cmd.Parameters.AddWithValue("@cmt", etn.f_cmt);
            
            cn.cmd.Parameters.AddWithValue("@flag", 1);
            cn.cmd.Parameters.AddWithValue("@fid", 6);
            cn.cmd.ExecuteNonQuery();
        }
        public void feedback_delete(int fid)
        {
            cn.cmd = new SqlCommand("sp_feedback", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@uid", "");
            cn.cmd.Parameters.AddWithValue("@cmt","");
           
            cn.cmd.Parameters.AddWithValue("@flag", 3);
            cn.cmd.Parameters.AddWithValue("@fid", fid);
            cn.cmd.ExecuteNonQuery();
        }
        public void feedback_update(et_feedback etn, int fid)
        {
            cn.cmd = new SqlCommand("sp_feedback", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@uid", etn.u_id);
            cn.cmd.Parameters.AddWithValue("@cmt", etn.f_cmt);
            
            cn.cmd.Parameters.AddWithValue("@flag", 4);
            cn.cmd.Parameters.AddWithValue("@fid", fid);
            cn.cmd.ExecuteNonQuery();
        }
    }
}
