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
    public class op_articles
    {
        db_connection cn= new db_connection();
        public void articles_insert(et_articles etn)
        {
            cn.cmd = new SqlCommand("sp_articles", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@sid", etn.s_id);
            cn.cmd.Parameters.AddWithValue("@title", etn.a_title);
            cn.cmd.Parameters.AddWithValue("@cntnt", etn.a_cntnt);
            cn.cmd.Parameters.AddWithValue("@author", etn.a_author);
            cn.cmd.Parameters.AddWithValue("@flag", 1);
            cn.cmd.Parameters.AddWithValue("@aid", 2);
            cn.cmd.ExecuteNonQuery();
        }
        public void articles_delete(int aid)
        {
            cn.cmd = new SqlCommand("sp_articles", cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@sid", 1);
            cn.cmd.Parameters.AddWithValue("@title", "");
            cn.cmd.Parameters.AddWithValue("@cntnt", "");
            cn.cmd.Parameters.AddWithValue("@author", "");
            cn.cmd.Parameters.AddWithValue("@flag", 3);
            cn.cmd.Parameters.AddWithValue("@aid", aid);
            cn.cmd.ExecuteNonQuery();
        }
        public void articles_update(et_articles etn, int aid)
        {
            cn.cmd = new SqlCommand("sp_articles",cn.connect());
            cn.cmd.CommandType = CommandType.StoredProcedure;
            cn.cmd.Parameters.AddWithValue("@sid",etn.s_id);
            cn.cmd.Parameters.AddWithValue("@title",etn.a_title);
            cn.cmd.Parameters.AddWithValue("@cntnt",etn.a_cntnt);
            cn.cmd.Parameters.AddWithValue("@author",etn.a_author);
            cn.cmd.Parameters.AddWithValue("@flag", 4);
            cn.cmd.Parameters.AddWithValue("@aid",aid);
            cn.cmd.ExecuteNonQuery();
        }
    }
}
