using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace ASP_PROJECT
{
    public partial class EditCategory : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid_view();
            }
        }
        public void Grid_view()
        {
            string p = "select * from Category_Tab";
            DataSet ds = obj.Fn_Adapter(p);
            GridView1.DataSource = ds;
            GridView1.DataBind();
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

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox textdesc = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
            TextBox textstatus = (TextBox)GridView1.Rows[i].Cells[4].Controls[0];
            FileUpload fileUpload = (FileUpload)GridView1.Rows[i].FindControl("FileUpload1");
            HiddenField hiddenOldImage = (HiddenField)GridView1.Rows[i].FindControl("HiddenFieldOldImage");
            string imgPath = hiddenOldImage.Value;
            if (fileUpload != null && fileUpload.HasFile)
            {


                string fileName = Path.GetFileName(fileUpload.FileName);
                string uploadPath = Server.MapPath("~/Photos/") + fileName;
                fileUpload.SaveAs(uploadPath);
                imgPath = "~/Photos/" + fileName;

            }
            string h = "update Category_Tab set Category_Desc='" + textdesc.Text + "',Category_Status='" + textstatus.Text + "',Category_Image='" + imgPath + "' where Category_Id=" + getid + "";
            int c = obj.Fn_Nonquery(h);
            if (c == 1)
            {
                Label1.Visible = true;
                Label1.Text = "updated";

                GridView1.EditIndex = -1;
                Grid_view();
            }
            else
            {
                Label1.Visible = true;
                Label1.Text = "error";
            }
        }
    }
}