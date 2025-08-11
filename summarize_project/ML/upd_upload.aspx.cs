using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL_sum.operation;
using DAL_sum.entities;
using summarize_project.DB_conn;

namespace summarize_project.ML
{
    public partial class WebForm6 : System.Web.UI.Page
    {
        db_connection cn = new db_connection();
        int ab = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            ab = Convert.ToInt32(Request.QueryString[0]);
            if (!IsPostBack)
            {
                cn.cmd = new SqlCommand("select * from upload where up_id=@upid", cn.connect());
                cn.cmd.Parameters.AddWithValue("@upid", ab);
                cn.dr = cn.cmd.ExecuteReader();
                if (cn.dr.Read())
                {
                    txt_uid.Text = cn.dr.GetValue(1).ToString();
                    txt_itmtype.Text = cn.dr.GetString(2);
                    txt_length.Text = cn.dr.GetString(4);
                    txt_dte.Text = cn.dr.GetString(5);
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            et_upload el = new et_upload();
            el.u_id = txt_uid.Text;
            el.up_itmtype = txt_itmtype.Text;
            //el.up_item=file.FileName.ToString();
            el.up_length = txt_length.Text;
            el.up_dte = txt_dte.Text;
            op_upload op = new op_upload();
            op.upload_update(el, ab);
            Response.Redirect("view_upload.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }
    }
}