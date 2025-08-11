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

namespace summarize_project.ML
{
    public partial class WebForm7 : System.Web.UI.Page
    {
        db_connection cn=new db_connection();
        op_articles opl=new op_articles();
        protected void Page_Load(object sender, EventArgs e)
        {
            grid_data();
        }
        void grid_data()
        {
            //cn.da = new SqlDataAdapter("select * from articles", cn.connect());
            //DataTable dt = new DataTable();
            //cn.da.Fill(dt);
            //GridView1.DataSource = dt;
            //GridView1.DataBind();
            cn.cmd = new SqlCommand("select * from articles", cn.connect());
            DataTable dt = new DataTable();

            cn.dr = cn.cmd.ExecuteReader();

            dt.Columns.Add("#");
            dt.Columns.Add("Summary_Id");
            dt.Columns.Add("Title");
            dt.Columns.Add("Content");
            dt.Columns.Add("Author");
            int count = 1;
            while (cn.dr.Read())
            {
                DataRow row = dt.NewRow();
                row["#"] = cn.dr["a_id"]; ;
                row["Summary_Id"] = cn.dr["s_id"];
                row["Title"] = cn.dr["a_title"];
                row["Content"] = cn.dr["a_cntnt"];
                row["Author"] = cn.dr["a_author"];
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
                opl.articles_delete(Convert.ToInt32(GridView1.Rows[i].Cells[2].Text));
                grid_data();
            }
            if (e.CommandName == "upd")
            {
                Response.Redirect("upd_articles.aspx?a=" + GridView1.Rows[i].Cells[2].Text);
            }
        }
    }
}