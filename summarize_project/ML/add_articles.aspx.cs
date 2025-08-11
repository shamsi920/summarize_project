using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL_sum.operation;
using DAL_sum.entities;

namespace summarize_project.ML
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            et_articles el = new et_articles();
            el.s_id = txt_sid.Text;
            el.a_title = txt_title.Text;
            el.a_cntnt = txt_cntnt.Text;
            el.a_author = txt_author.Text;
            op_articles op = new op_articles();
            op.articles_insert(el);
            Response.Write("<script>alert('clicked');</script>");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }
    }
}