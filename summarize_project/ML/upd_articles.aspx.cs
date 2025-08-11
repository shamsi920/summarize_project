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
    public partial class WebForm4 : System.Web.UI.Page
    {
        db_connection cn=new db_connection();
        int ab = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            ab = Convert.ToInt32(Request.QueryString[0]);
            if (!IsPostBack)
            {
                cn.cmd = new SqlCommand("select * from articles where a_id=@aid", cn.connect());
                cn.cmd.Parameters.AddWithValue("@aid", ab);
                cn.dr = cn.cmd.ExecuteReader();
                if (cn.dr.Read())
                {
                    txt_sid.Text = cn.dr.GetValue(1).ToString();
                    txt_title.Text = cn.dr.GetString(2);
                    txt_cntnt.Text = cn.dr.GetString(3);
                    txt_author.Text = cn.dr.GetString(4);
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            et_articles el = new et_articles();
            el.s_id = txt_sid.Text;
            el.a_title = txt_title.Text;
            el.a_cntnt = txt_cntnt.Text;
            el.a_author = txt_author.Text;
            op_articles op = new op_articles();
            op.articles_update(el, ab);
            Response.Redirect("view_articles.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }
    }
}