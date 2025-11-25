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
    public partial class BillView : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            grandtotal();
            if (!IsPostBack)
            {
                string f = "SELECT dbo.User_Reg_tab.User_Name, dbo.User_Reg_tab.User_Email, dbo.User_Reg_tab.User_Phone, dbo.User_Reg_tab.User_Address, dbo.Bill_Tab.GrandTotal,Bill_Tab.Bill_Date FROM dbo.User_Reg_tab INNER JOIN dbo.Bill_Tab ON dbo.User_Reg_tab.User_Id = dbo.Bill_Tab.User_Id where dbo.Bill_Tab.User_Id=" + Session["uid"] + "and dbo.Bill_Tab.Bill_Id=" + Session["Bid"] + "";
                SqlDataReader dr = obj.Fn_Reader(f);
                if (dr.Read())
                {
                    lblCustomerName.Text = dr["User_Name"].ToString();
                    lblCustomerAddress.Text = dr["User_Address"].ToString();
                    lblCustomerphone.Text = dr["User_Phone"].ToString();
                   
                    lblCustomerEmail.Text = dr["User_Email"].ToString();
                    lblOrderDate.Text = dr["Bill_Date"].ToString();
                }


                string j = "SELECT dbo.Order_Tab.Quantity, dbo.Order_Tab.SubTotal, dbo.Product_Tab.Product_Name, dbo.Product_Tab.product_Price FROM dbo.Order_Tab INNER JOIN dbo.Product_Tab ON dbo.Order_Tab.Product_Id = dbo.Product_Tab.Product_Id where dbo.Order_Tab.User_Id=" + Session["uid"] + " and Order_Tab.Order_Status='order'";
                DataSet ds = obj.Fn_Adapter(j);
                gridview1.DataSource = ds;
                gridview1.DataBind();
            }
        }

        public void grandtotal()
        {
            string j = "select sum(SubTotal) from Order_Tab where User_Id=" + Session["uid"] + "and Order_Status='order'";
            string f = obj.Fn_Scalar(j);
            lblGrandTotal.Text = f;
        }
        protected void btnPrint_Click(object sender, EventArgs e)
        {
            Response.Redirect("Account.aspx");
        }
    }
    }
