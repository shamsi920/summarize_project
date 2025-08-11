using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL_sum.operation;
using DAL_sum.entities;

namespace summarize_project.public_users
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            // common code

            string pname = txt_name.Text;
            string phno = txt_phno.Text;

            string uname = pname.Substring(0, 3) + phno.Substring(6, 3);
            Random random = new Random();
            string pass = random.Next(100000, 10000000).ToString();


            et_users el = new et_users();
            el.u_name = txt_name.Text;
            el.u_add = txt_add.Text;

            el.u_age = txt_age.Text;
            el.u_gndr = rdbn_gndr.SelectedItem.Text;
            el.u_phno = txt_phno.Text;
            el.u_email = txt_email.Text;
            op_users op = new op_users();
            op.users_insert(el);

            et_login etl = new et_login();
            etl.uname = uname;
            etl.pswd = pass;
            etl.roles = "user";
            op_login opl = new op_login();
            opl.login_insert(etl);



            //Mailing


            MailMessage msg = new MailMessage();
            msg.From = new MailAddress("cloudservicemail@gmail.com");
            msg.To.Add(txt_email.Text);
            msg.Subject = "Summerization Account Creation Mail";
            msg.Body = "You are successfully completed registration proccess.your login details are <br/>";
            msg.Body += "<h3>Username : " + uname + "<br/> Password :" + pass + "</h3>";



            SmtpClient smt = new SmtpClient();
            smt.Host = "smtp.gmail.com";
            System.Net.NetworkCredential ntwd = new NetworkCredential();
            ntwd.UserName = "cloudservicemail@gmail.com";
            ntwd.Password = "ffhaydgnffvbjplk";
            smt.UseDefaultCredentials = false;
            smt.Credentials = ntwd;
            smt.Port = 587;
            smt.EnableSsl = true;
            smt.Send(msg);

            Response.Write("<script>alert('inserted successfully');</script>");


        }
    }
}