using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASP_PROJECT
{
    public partial class AddCategory : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string p = "~/photos/" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(p));
            string s = "Insert into Category_Tab values('" + TextBox1.Text + "','" + p + "','" + TextBox2.Text + "','" + DropDownList1.SelectedItem.Value+ "')";
            int i = obj.Fn_Nonquery(s);
            if(i==1)
            {
                Label5.Visible = true;
                Label5.Text = "Successfully Inserted";
            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdminHome.aspx");
        }
    }
}