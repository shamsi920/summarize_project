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
    public partial class WebForm7 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            txt_uid.Text = Session["uname"].ToString();

        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            et_upload el = new et_upload();
            el.u_id = txt_uid.Text;
            el.up_itmtype = txt_itmtype.Text;
            el.up_item = txt_item.Text;
            el.up_length = txt_length.Text;
            el.up_dte = txt_dte.Text;
            op_upload op = new op_upload();
            op.upload_insert(el);
            Response.Write("<script>alert('clicked');</script>");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }
    }
}