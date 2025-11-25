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
    public partial class ViewOnePdt : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            string s = "select * from Product_Tab where Product_Id=" + Session["Pid"] + "";
            SqlDataReader dr = obj.Fn_Reader(s);

            while (dr.Read())
            {
                Image1.ImageUrl = dr["Product_Image"].ToString();
                Label2.Text = dr["Product_Name"].ToString();
                Label3.Text = dr["Product_Price"].ToString();
                Label4.Text = dr["Product_Desc"].ToString();
                Label5.Text = dr["Product_Status"].ToString();

            }

        }
        public void Stock()
        {
            string p = "select Product_Stock from Product_Tab where Product_Id=" + Session["Pid"] + "";
            string j = obj.Fn_Scalar(p);
            int i = Convert.ToInt32(j);
            if (i < Convert.ToInt32(TextBox1.Text))
            {
                Label6.Visible = true;
                Label6.Text = "Stock not available";
            }
            else
            {
                Label6.Visible = false;
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            int r = Convert.ToInt32(TextBox1.Text);
            string a = "select Product_Price from Product_Tab where Product_Id=" + Session["Pid"] + "";
            string p = obj.Fn_Scalar(a);
            int q = Convert.ToInt32(p);
            int subtotal = q * r;
            string g = "insert into Cart_Tab values(" + Session["Pid"] + "," + Session["uid"] + "," + TextBox1.Text + "," + subtotal + ",1)";
            int ex = obj.Fn_Nonquery(g);
            if (ex == 1)
            {
                Label6.Visible = true;
                Label6.Text = "inserted";
            }
            else
            {
                Label6.Visible = true;
                Label6.Text = "Error";
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            int qty = int.TryParse(TextBox1.Text, out qty) ? qty : 0;
            TextBox1.Text = (qty - 1).ToString();
            Stock();
        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {
            Stock();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            int qty = int.TryParse(TextBox1.Text, out qty) ? qty : 0;
            TextBox1.Text = (qty + 1).ToString();
            Stock();
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewCart.aspx");
        }
    }
}