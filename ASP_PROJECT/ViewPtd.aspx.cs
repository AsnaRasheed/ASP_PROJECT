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
    public partial class ViewPtd : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                string s = "select * from Product_Tab where Category_Id=" + Session["cid"] +" and Product_Status='Available'";
                DataSet ds = obj.Fn_Adapter(s);
                DataList1.DataSource = ds;
                DataList1.DataBind();
                    
            }
        }

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            int getid = Convert.ToInt32(e.CommandArgument);
            Session["Pid"] = getid;
            Response.Redirect("ViewOnePdt.aspx");
        }
    }
}