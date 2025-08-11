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

namespace summarize_project.User
{
    public partial class WebForm5 : System.Web.UI.Page
    {
        db_connection cn = new db_connection();
        int ab = 0;
        protected void Page_Load(object sender, EventArgs e)
        {

            ab = Convert.ToInt32(Request.QueryString[0]);
            if (!IsPostBack)
            {
                cn.cmd = new SqlCommand("select * from feedback where f_id=@fid", cn.connect());

                cn.cmd.Parameters.AddWithValue("@fid", ab);

                cn.dr = cn.cmd.ExecuteReader();
                if (cn.dr.Read())
                {
                    txt_uid.Text = cn.dr.GetValue(1).ToString();
                    txt_cmt.Text = cn.dr.GetString(2);
                   
                }
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            et_feedback el = new et_feedback();
            el.u_id = txt_uid.Text;
            el.f_cmt = txt_cmt.Text;
           
            op_feedback op = new op_feedback();
            op.feedback_update(el, ab);
            Response.Redirect("view_feedback.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }
    }
}