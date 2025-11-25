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
    public partial class Usermanage : System.Web.UI.Page
    { 
    ConCls obj=new ConCls(); 
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid_view();
            }

        }
        public void Grid_view()
        {
            string f = "select User_Id,User_Name,User_Email,User_Phone,User_Status from User_Reg_tab ";
            DataSet ds = obj.Fn_Adapter(f);
            GridView1.DataSource = ds;
            GridView1.DataBind();

        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            RadioButtonList rad = (RadioButtonList)GridView1.Rows[i].FindControl("RadioButtonList1");
            string s = rad.SelectedItem.Text;

            string f = "update User_Reg_tab set User_status='" + s + "' where User_Id=" + getid + "";
            int c = obj.Fn_Nonquery(f);
            GridView1.EditIndex = -1;
            Grid_view();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            Grid_view();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            Grid_view();
        }
    }
}
