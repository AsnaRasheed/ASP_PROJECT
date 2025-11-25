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
    public partial class AddProduct : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string s = "select Category_Id,Category_Name from Category_Tab";
                DataSet ds = obj.Fn_Adapter(s);
                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "Category_Name";
                DropDownList1.DataValueField = "Category_Id";
                DropDownList1.DataBind();
                DropDownList1.Items.Insert(0, "--select--");

            }
        }

            protected void Button1_Click(object sender, EventArgs e)
        {
            string s = "~/Photos/" + FileUpload1.FileName;

            FileUpload1.SaveAs(MapPath(s));

            string ins = "insert into Product_Tab values('" + DropDownList1.SelectedItem.Value + "','" + TextBox1.Text + "','" + s + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "','" + DropDownList2.SelectedItem.Value + "')";

            int i = obj.Fn_Nonquery(ins);

            if (i == 1)
            {
                Label8.Visible = true;
                Label8.Text = "Inserted";

            }

            else
            {
                Label8.Visible = true;
                Label8.Text = "failed";
            }

        }
    }
}