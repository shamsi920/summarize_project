using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL_sum.operation;
using DAL_sum.entities;

namespace summarize_project.User
{
    public partial class WebForm11 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txt_uid.Text = Session["uname"].ToString();

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            et_feedback el = new et_feedback();
            el.u_id = txt_uid.Text;
            el.f_cmt = txt_cmt.Text;

            op_feedback op = new op_feedback();
            op.feedback_insert(el);
            Response.Write("<script>alert('clicked');</script>");

            Response.Redirect("../User/viewfeedback.aspx");

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("../User/viewfeedback.aspx");
        }
    }
}