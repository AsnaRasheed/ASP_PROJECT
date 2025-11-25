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
    public partial class Cart : System.Web.UI.Page

    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                Grid_view();
                Grand_total();
            }
        }

        public void Grid_view()
        {
            string p = "SELECT dbo.Product_Tab.Product_Name, dbo.Product_Tab.Product_Image, dbo.Product_Tab.Product_Price, dbo.Cart_Tab.Cart_Id, dbo.Cart_Tab.Quantity, dbo.Cart_Tab.SubTotal FROM dbo.Product_Tab JOIN dbo.Cart_Tab ON dbo.Product_Tab.Product_Id = dbo.Cart_Tab.Product_Id where User_Id=" + Session["uid"] + " and Cart_Status=1";
            DataSet ds = obj.Fn_Adapter(p);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }
        public void Grand_total()
        {
            string p = "select sum(SubTotal) from Cart_Tab where User_Id=" + Session["uid"] + " and Cart_Status=1";
            string f = obj.Fn_Scalar(p);
            Label5.Text = f;
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            string f = "Delete from Cart_Tab where Cart_Id=" + getid + "";
            int w = obj.Fn_Nonquery(f);
            Grid_view();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            string f = "SELECT dbo.Product_Tab.Product_Price FROM dbo.Cart_Tab INNER JOIN dbo.Product_Tab ON dbo.Cart_Tab.Product_Id = dbo.Product_Tab.Product_Id where Cart_Tab.Cart_Id="+getid+"";
            string a = obj.Fn_Scalar(f);
            int k = Convert.ToInt32(a);
            TextBox textqty = (TextBox)GridView1.Rows[i].Cells[5].Controls[0];

            string d = "update Cart_Tab set Quantity=" + textqty.Text + " where Cart_Id=" + getid + "";


            int v = obj.Fn_Nonquery(d);

            string c = "select Quantity from Cart_Tab where Cart_Id=" + getid + "";
            string jj = obj.Fn_Scalar(c);
            int getsub = Convert.ToInt32(jj);
            string fg = "update Cart_Tab set SubTotal=" + getsub * k + "where Cart_Id=" + getid + "";
            int l = obj.Fn_Nonquery(fg);
            GridView1.EditIndex = -1;
            Grid_view();
            Grand_total();

        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            Grid_view();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            Grid_view();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string f = "select Product_Id from Cart_Tab where User_Id=" + Session["uid"] + "and Cart_Status=1";
            SqlDataReader dr = obj.Fn_Reader(f);
            List<string> pdlist = new List<string>();
            while (dr.Read())
            {
                pdlist.Add((dr["Product_Id"].ToString()));
            }
            foreach (string productid in pdlist)
            {
                string d = "select * from Cart_Tab where Product_Id=" + productid + "and User_Id=" + Session["uid"] + "";
                SqlDataReader dv = obj.Fn_Reader(d);
                string subtotal = "", qty = "";
                while (dv.Read())
                {
                    subtotal = (dv["SubTotal"].ToString());
                    qty = (dv["Quantity"].ToString());
                }
                string w = "insert into Order_Tab values(" + Session["uid"] + "," + productid + "," + qty + "," + subtotal + ",'Order','" + DateTime.Now.ToString("yyyy-MM-dd") + "')";
                int i = obj.Fn_Nonquery(w);


                string k = "update Cart_Tab set Cart_Status=0 where Product_Id=" + productid + "";
                int g = obj.Fn_Nonquery(k);
            }

            string a = "select sum(SubTotal) from Order_Tab where User_Id=" + Session["uid"] + "and Order_Status='Order'";
            string l = obj.Fn_Scalar(a);

            string q = "insert into Bill_Tab values(" + Session["uid"] + "," + l + ",'" + DateTime.Now.ToString("yyyy-MM-dd").ToString() + "')";
            int t = obj.Fn_Nonquery(q);
            string z = "select Max(Bill_Id) from Bill_Tab where User_Id=" + Session["uid"] + "";
            string h = obj.Fn_Scalar(z);
            int eq = Convert.ToInt32(h);

            Session["Bid"] = eq;

            if (t == 1)
            {

                Grid_view();
                Response.Redirect("BillView.aspx");
            }
            else
            {
                Label6.Visible = true;
                Label6.Text = "Error";
            }
        }
    }
    
}