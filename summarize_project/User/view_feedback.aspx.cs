using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using summarize_project.DB_conn;
using BLL_sum.operation;

namespace summarize_project.User
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        db_connection cn=new db_connection();
        op_feedback opl=new op_feedback();
        protected void Page_Load(object sender, EventArgs e)
        {

            grid_data();


        }
        void grid_data()
        {
            //cn.da = new SqlDataAdapter("select * from feedback", cn.connect());
            //DataTable dt = new DataTable();
            //cn.da.Fill(dt);
            //GridView1.DataSource = dt;
            //GridView1.DataBind();
            cn.cmd = new SqlCommand("select * from feedback", cn.connect());
            cn.dr = cn.cmd.ExecuteReader();
            DataTable dt = new DataTable();

            

            dt.Columns.Add("#");
            dt.Columns.Add("Username");
            dt.Columns.Add("Comment");
        
            int count = 1;
            while (cn.dr.Read())
            {
                DataRow row = dt.NewRow();
                row["#"] = cn.dr["f_id"]; ;
                row["Username"] = cn.dr["u_id"];
                row["Comment"] = cn.dr["f_cmt"];
          
                dt.Rows.Add(row);
                count++;
            }
            GridView1.DataSource = dt;
            GridView1.DataBind();

        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int i = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "del")
            {
                opl.feedback_delete(Convert.ToInt32(GridView1.Rows[i].Cells[2].Text));
                grid_data();
            }
            if (e.CommandName == "upd")
            {
                Response.Redirect("upd_feedback.aspx?a=" + GridView1.Rows[i].Cells[2].Text);
            }
        }
    }
}