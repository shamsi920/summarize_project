using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using summarize_project.DB_conn;

namespace summarize_project.User
{
    public partial class WebForm12 : System.Web.UI.Page
    {
        db_connection cn=new db_connection();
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
            dt.Columns.Add("Comments");

            int count = 1;
            while (cn.dr.Read())
            {
                DataRow row = dt.NewRow();
                row["#"] = cn.dr["f_id"]; ;
                row["Username"] = cn.dr["u_id"];
                row["Comments"] = cn.dr["f_cmt"];

                dt.Rows.Add(row);
                count++;
            }
            Repeater1.DataSource = dt;
            Repeater1.DataBind();

        }


        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("../User/feedback.aspx");
        }
    }
}