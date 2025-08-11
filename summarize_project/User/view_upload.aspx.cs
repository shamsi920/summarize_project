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
    public partial class WebForm4 : System.Web.UI.Page
    {
        db_connection cn= new db_connection();
        op_upload opl=new op_upload();
        protected void Page_Load(object sender, EventArgs e)
        {

            grid_data();

        }
        void grid_data()
        {
            //cn.da = new SqlDataAdapter("select * from video where u_id='" + Session["uname"].ToString() + "'", cn.connect());
            //DataTable dt = new DataTable();
            //cn.da.Fill(dt);
            //GridView1.DataSource = dt;
            //GridView1.DataBind();
            cn.cmd = new SqlCommand("select * from upload where u_id='" + Session["uname"].ToString()+ "'", cn.connect());
            cn.dr = cn.cmd.ExecuteReader();

            DataTable dt = new DataTable();



            dt.Columns.Add("#");
            dt.Columns.Add("User_Id");
            dt.Columns.Add("Item Type");
            dt.Columns.Add("Item");
            dt.Columns.Add("Length");

            dt.Columns.Add("Date");
            int count = 1;
            while (cn.dr.Read())
            {
                DataRow row = dt.NewRow();
                row["#"] = cn.dr["up_id"]; ;
                row["User_Id"] = cn.dr["u_id"];
                row["Item Type"] = cn.dr["up_itmtype"];
                row["Item"] = cn.dr["up_item"];
                row["Length"] = cn.dr["up_length"];
                row["Date"] = cn.dr["up_dte"];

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
                opl.upload_delete(Convert.ToInt32(GridView1.Rows[i].Cells[1].Text));
                grid_data();
            }

        }
    }
}