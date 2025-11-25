using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace ASP_PROJECT
{
    public partial class AdminReg : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            string sel = "select max(Reg_Id) from Login_Tab";
            string maxregid = obj.Fn_Scalar(sel);
            int reg_id = 0;
            if (maxregid == "")
            {
                reg_id = 1;
            }
            else
            {
                int newregid = Convert.ToInt32(maxregid);
                reg_id = newregid + 1;
            }
            string ins = "insert into Admin_Reg_tab values(" + reg_id + ",'" + TextBox1.Text + "','" + TextBox2.Text + "'," + TextBox3.Text + ")";
            int i = obj.Fn_Nonquery(ins);
            if (i == 1)
            {
                string inslog = "insert into Login_Tab values(" + reg_id + ",'" + TextBox4.Text + "','" + TextBox5.Text + "','admin')";
                int j = obj.Fn_Nonquery(inslog);
                if (i == 1 && j == 1)
                {
                    Label7.Text = "Successfully Registered";
                }
            }
            else
            {
                Label7.Text = "Invalid Entry";
            }

        }

        protected void TextBox4_TextChanged(object sender, EventArgs e)
        {
            string str = "select count(Log_Id) from Login_Tab  where Username='" + TextBox4.Text + "'";
            string cid = obj.Fn_Scalar(str);
            int id1 = Convert.ToInt32(cid);
            if (id1 >= 1)
            {
                Label8.Visible = true;
                Label8.Text = "Please choose another username";
            }
            else
            {
                Label8.Visible = false;
            }
        }
    }
}
        
    
