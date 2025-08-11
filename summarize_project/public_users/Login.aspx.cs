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

namespace summarize_project.public_users
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        db_connection cn = new db_connection();
        protected void Page_Load(object sender, EventArgs e)
        {
         
        }



        protected void Button1_Click1(object sender, EventArgs e)
        {
            //    et_login el = new et_login();
            //    el.uname = txt_uname.Text;
            //    el.pswd = txt_pswd.Text;
            //    el.roles = txt_role.Text;
            //    op_login op = new op_login();
            //    op.login_insert(el);
            //    Response.Write("<script>alert('clicked');</script>");
            string roles;
            cn.cmd = new SqlCommand("select * from login where uname=@uname and pswd=@pswd", cn.connect());
            cn.cmd.Parameters.AddWithValue("@uname", txt_uname.Text);
            cn.cmd.Parameters.AddWithValue("@pswd", txt_pswd.Text);
            SqlDataReader rdr = cn.cmd.ExecuteReader();
            if (rdr.Read())
            {


                Session["uname"] = txt_uname.Text;



                roles = rdr.GetString(3);

                if (roles == "admin")
                {
                    Response.Redirect("../ML/view_summary.aspx");
                }
                else if (roles == "user")
                {
                    //cn.cmd = new SqlCommand("select pat_name from patient where puname=@pname", cn.connect());
                    //cn.cmd.Parameters.AddWithValue("@pname", txt_uname.Text);
                    //string pname = cn.cmd.ExecuteScalar().ToString();
                    //Session["pname"] = pname;
                    Response.Redirect("../User/demo.aspx");

                }

                else
                {
                    //Response.Redirect("Login.aspx");
                    Response.Write("<script>alert('No user exist');</script>");
                }
            }
            else
            {
                // Response.Redirect("Login.aspx");
                Response.Write("<script>alert('Error in login details. please check it');</script>");
            }
        }


    }
}

      