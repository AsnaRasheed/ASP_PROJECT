using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASP_PROJECT
{
    public partial class Login : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string str = "select count(Reg_Id) from Login_Tab where Username='" + TextBox1.Text + "'and Password='" + TextBox2.Text + "'";
            string cid = obj.Fn_Scalar(str);
            int cid1 = Convert.ToInt32(cid);
            if (cid1 == 1)
            {
                string str1 = "select Reg_Id from Login_Tab where Username='" + TextBox1.Text + "'and Password='" + TextBox2.Text + "'";
                string regid = obj.Fn_Scalar(str1);
                Session["uid"] = regid;

                string str2 = "select Log_Type from Login_Tab where Username='" + TextBox1.Text + "'and Password='" + TextBox2.Text + "'";
                string type = obj.Fn_Scalar(str2);
                if (type == "admin")
                {
                    Response.Redirect("AdminHome.aspx");
                }
                else if (type == "user")
                {
                    Response.Redirect("UserHome.aspx");
                }
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserRegister.aspx");
        }
    }
}