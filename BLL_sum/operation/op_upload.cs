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
    public class op_upload
    {
        db_connection cn=new db_connection();
        public void upload_insert(et_upload etn)
        {
            cn.cmd = new SqlCommand("sp_upload", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@uid", etn.u_id);
            cn.cmd.Parameters.AddWithValue("@type", etn.up_itmtype);
            cn.cmd.Parameters.AddWithValue("@item", etn.up_item);
            cn.cmd.Parameters.AddWithValue("@length", etn.up_length);
            cn.cmd.Parameters.AddWithValue("@date", etn.up_dte);
            cn.cmd.Parameters.AddWithValue("@flag", 1);
            cn.cmd.Parameters.AddWithValue("@upid", 2);
            cn.cmd.ExecuteNonQuery();
        }
        public void upload_delete(int upid)
        {
            cn.cmd = new SqlCommand("sp_upload", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@uid", "");
            cn.cmd.Parameters.AddWithValue("@type", "");
            cn.cmd.Parameters.AddWithValue("@item", "");
            cn.cmd.Parameters.AddWithValue("@length", "");
            cn.cmd.Parameters.AddWithValue("@date", "");

            cn.cmd.Parameters.AddWithValue("@flag", 3);
            cn.cmd.Parameters.AddWithValue("@upid", upid);
            cn.cmd.ExecuteNonQuery();
        }
        public void upload_update(et_upload etn, int upid)
        {
            cn.cmd = new SqlCommand("sp_upload", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@uid", etn.u_id);
            cn.cmd.Parameters.AddWithValue("@type", etn.up_itmtype);
            cn.cmd.Parameters.AddWithValue("@item", "");
            cn.cmd.Parameters.AddWithValue("@length", etn.up_length);
            cn.cmd.Parameters.AddWithValue("@date", etn.up_dte);
            cn.cmd.Parameters.AddWithValue("@flag", 4);
            cn.cmd.Parameters.AddWithValue("@upid", upid);
            cn.cmd.ExecuteNonQuery();
        }
    }
}
