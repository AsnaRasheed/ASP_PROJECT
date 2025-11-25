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
    public partial class Viewfeedback : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            string f = "SELECT dbo.User_Reg_tab.User_Id,dbo.User_Reg_tab.User_Name, dbo.Feedback_Tab.Feedback_Id, dbo.Feedback_Tab.Review_Message FROM dbo.User_Reg_tab INNER JOIN dbo.Feedback_Tab ON dbo.User_Reg_tab.User_Id = dbo.Feedback_Tab.User_Id where dbo.Feedback_Tab.Feedback_Status=1";
            DataSet ds = obj.Fn_Adapter(f);
            gridview1.DataSource = ds;
            gridview1.DataBind();
        }

        protected void LinkButton1_Command(object sender, CommandEventArgs e)
        {
            int getid = Convert.ToInt32(e.CommandArgument);
            Session["feedid"] = getid;
            Response.Redirect("reply.aspx");
        }
    }
}