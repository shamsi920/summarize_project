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
    public partial class WebForm3 : System.Web.UI.Page
    {
        db_connection cn=new db_connection();
        protected void Page_Load(object sender, EventArgs e)
        {

            grid_data();

        }
        void grid_data()
        {
            //cn.da = new SqlDataAdapter("select * from summary", cn.connect());
            //DataTable dt = new DataTable();
            //cn.da.Fill(dt);
            //GridView1.DataSource = dt;
            //GridView1.DataBind();
            cn.cmd = new SqlCommand("select * from summary", cn.connect());
            DataTable dt = new DataTable();

            cn.dr = cn.cmd.ExecuteReader();

            dt.Columns.Add("#");
            dt.Columns.Add("Video_Id");
            dt.Columns.Add("Summary");
            dt.Columns.Add("Date");
            dt.Columns.Add("Format");
            int count = 1;
            while (cn.dr.Read())
            {
                DataRow row = dt.NewRow();
                row["#"] = cn.dr["s_id"]; ;
                row["Video_Id"] = cn.dr["v_id"];
                row["Summary"] = cn.dr["smry"];
                row["Date"] = cn.dr["s_crtndte"];
                row["Format"] = cn.dr["s_frmt"];
                dt.Rows.Add(row);
                count++;
            }
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }
    }
}