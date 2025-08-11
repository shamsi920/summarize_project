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
    public partial class WebForm5 : System.Web.UI.Page
    {
        db_connection cn=new db_connection();
        int ab = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            ab = Convert.ToInt32(Request.QueryString[0]);
            if (!IsPostBack)
            {
                cn.cmd = new SqlCommand("select * from summary where s_id=@sid", cn.connect());
                cn.cmd.Parameters.AddWithValue("@sid", ab);
                cn.dr = cn.cmd.ExecuteReader();
                if (cn.dr.Read())
                {
                    txt_vid.Text = cn.dr.GetValue(1).ToString();
                    txt_smry.Text = cn.dr.GetString(2);
                    txt_crtndte.Text = cn.dr.GetString(3);
                    txt_frmt.Text = cn.dr.GetString(4);
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            et_summary el = new et_summary();
            el.v_id = Convert.ToInt32(txt_vid.Text);
            el.smry = txt_smry.Text;
            el.s_crtndte = txt_crtndte.Text;
            el.s_frmt = txt_frmt.Text;
            op_summary op = new op_summary();
            op.summary_update(el, ab);
            Response.Redirect("view_summary.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }
    }
}