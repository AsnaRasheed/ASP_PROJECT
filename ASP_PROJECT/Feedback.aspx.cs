using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASP_PROJECT
{
    public partial class Feedback : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

      

        protected void btnSubmit_Click1(object sender, EventArgs e)
        {
            string s = "insert into Feedback_Tab values(" + Session["uid"] + ",'" + txtFeedback.Text + "','nil',1)";
            int i = obj.Fn_Nonquery(s);
            if (i == 1)
            {
                lblMsg.Visible = true;
            }
            else
            {
                lblMsg.Visible = false;
            }
        }
    }
}