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
    public class op_summary
    {
        db_connection cn = new db_connection();
        public void summary_insert(et_summary etn)
        {
            cn.cmd = new SqlCommand("sp_summary", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@vid", etn.v_id);
            cn.cmd.Parameters.AddWithValue("@smry", etn.smry);
            cn.cmd.Parameters.AddWithValue("@date", etn.s_crtndte);
            cn.cmd.Parameters.AddWithValue("@frmt", etn.s_frmt);
            cn.cmd.Parameters.AddWithValue("@flag", 1);
            cn.cmd.Parameters.AddWithValue("@sid", 2);
            cn.cmd.ExecuteNonQuery();
        }
        public void summary_delete(int sid)
        {
            cn.cmd = new SqlCommand("sp_summary", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@vid", "");
            cn.cmd.Parameters.AddWithValue("@smry", "");
            cn.cmd.Parameters.AddWithValue("@date", "");
            cn.cmd.Parameters.AddWithValue("@frmt", "");
            cn.cmd.Parameters.AddWithValue("@flag", 3);
            cn.cmd.Parameters.AddWithValue("@sid", sid);
            cn.cmd.ExecuteNonQuery();
        }
        public void summary_update(et_summary etn, int sid)
        {
            cn.cmd = new SqlCommand("sp_summary", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@vid", etn.v_id);
            cn.cmd.Parameters.AddWithValue("@smry", etn.smry);
            cn.cmd.Parameters.AddWithValue("@date", etn.s_crtndte);
            cn.cmd.Parameters.AddWithValue("@frmt", etn.s_frmt);
            cn.cmd.Parameters.AddWithValue("@flag", 4);
            cn.cmd.Parameters.AddWithValue("@sid", sid);
            cn.cmd.ExecuteNonQuery();
        }
    }
}
