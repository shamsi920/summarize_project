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
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            et_summary el = new et_summary();
            el.v_id = Convert.ToInt32(txt_vid.Text);
            el.smry = txt_smry.Text;
            el.s_crtndte = txt_crtndte.Text;
            el.s_frmt = txt_frmt.Text;
            op_summary op = new op_summary();
            op.summary_insert(el);
            Response.Write("<script>alert('clicked');</script>");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {

        }
    }
}