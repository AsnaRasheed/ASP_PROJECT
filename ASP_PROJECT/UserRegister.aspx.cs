using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace ASP_PROJECT
{
    public partial class UserRegister : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)

            {

                string sel = "select State_Id,State_Name from State_Tab";

                DataSet ss = obj.Fn_Adapter(sel);
                DropDownList1.DataSource = ss;

                DropDownList1.DataTextField = "State_Name";
                DropDownList1.DataValueField = "State_Id";

                DropDownList1.DataBind();

                DropDownList1.Items.Insert(0, "--Select--");
            }
        }
        protected void TextBox8_TextChanged(object sender, EventArgs e)
        {
            string str = "select count(Log_Id) from Login_Tab  where Username='" + TextBox8.Text + "'";
            string cid = obj.Fn_Scalar(str);
            int id1 = Convert.ToInt32(cid);
            if (id1 >= 1)
            {
                Label12.Visible = true;
                Label12.Text = "Please choose another username";
            }
            else
            {
                Label12.Visible = false;
            }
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
            string ins = "insert into User_Reg_tab values(" + reg_id + ",'" + TextBox1.Text + "'," + TextBox2.Text + ",'" + 
                TextBox3.Text + "','" + TextBox4.Text + "'," + TextBox5.Text + ",'" + TextBox6.Text + "'," + TextBox7.Text + "," 
                + DropDownList1.SelectedValue + "," + DropDownList2.SelectedValue + ",'active')";
            int i = obj.Fn_Nonquery(ins);
            if (i == 1)
            {
                string inslog = "insert into Login_Tab values(" + reg_id + ",'" + TextBox8.Text + "','" + TextBox9.Text + "','user')";
                int j = obj.Fn_Nonquery(inslog);
                if (i == 1 && j == 1)
                {
                    Label14.Text = "Successfully Registered";
                }
            }
            else
            {
                Label14.Text = "Invalid Entry";
            }
        }
        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string dis = "select District_Id, District_Name from District_Tab where State_Id=" + DropDownList1.SelectedValue + "";

            DataSet ds = obj.Fn_Adapter(dis);

            DropDownList2.DataSource = ds;

            DropDownList2.DataTextField = "District_Name";

            DropDownList2.DataValueField = "District_Id";

            DropDownList2.DataBind();
            DropDownList2.Items.Insert(0, "--Select--");

        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }
    }
}
    
