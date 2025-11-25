using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace ASP_PROJECT
{
    public partial class Account : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            string cv = "select sum(SubTotal) from Order_Tab where User_Id=" + Session["uid"] + "and Order_Status='order'";
            string f = obj.Fn_Scalar(cv);
            txtPayAmount.Text = f;
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            string kl = "insert into Account_Tab values(" + Session["uid"] + ",'" + ddlAccType.SelectedItem.Text + "','" + txtAccNumber.Text + "','" + txtBalance.Text + "')";
            int i = obj.Fn_Nonquery(kl);
            if (i == 1)
            {
                pnlPayment.Visible = true;
                pnlAccount.Visible = false;
            }
            else
            {
                pnlAccount.Visible = true;
                pnlPayment.Visible = false;
            }

        }

        protected void txtAccNumber_TextChanged(object sender, EventArgs e)
        {
            string p = "select count(Account_Number) from Account_Tab where User_Id=" + Session["uid"] + "and Account_Number=" + txtAccNumber.Text + "";
            string f = obj.Fn_Scalar(p);
            int r = Convert.ToInt32(f);
            if (r == 1)
            {
                pnlPayment.Visible = true;
                pnlAccount.Visible = false;

            }
            else
            {
                pnlAccount.Visible = true;
                pnlPayment.Visible = false;
            }
        }

        protected void btnPay_Click(object sender, EventArgs e)
        {
            BalanceService.ServiceClient obj3 = new BalanceService.ServiceClient();
            string o = obj3.balancheck(txtAccNumber.Text);
            int r = Convert.ToInt32(txtPayAmount.Text);
            int n = Convert.ToInt32(o);
            if (n < r)
            {
                lblPayStatus.Text = "insufficent balance";
            }
            else
            {
                string f = "select Product_Id from Order_Tab where User_Id=" + Session["uid"] + "and Order_Status='order'";
                SqlDataReader dr = obj.Fn_Reader(f);
                List<string> pdlist = new List<string>();
                while (dr.Read())
                {
                    pdlist.Add((dr["Product_Id"].ToString()));
                }
                foreach (string productid in pdlist)
                {
                    string d = "select * from Order_Tab where Product_Id=" + productid + "and User_Id=" + Session["uid"] + "";
                    SqlDataReader dv = obj.Fn_Reader(d);
                    string qty = "";
                    while (dv.Read())
                    {

                        qty = (dv["Quantity"].ToString());
                    }
                    string vb = "update Order_Tab set Order_Status='payed' where User_Id=" + Session["uid"] + "and Product_Id=" + productid + "";
                    int i = obj.Fn_Nonquery(vb);


                    string b = "select Product_Stock from Product_Tab where Product_Id=" + productid + "";
                    string ni = obj.Fn_Scalar(b);
                    int oldStock = Convert.ToInt32(ni);

                    int orderedQty = Convert.ToInt32(qty);

                    int updatedStock = oldStock - orderedQty;

                    string up = "update Product_Tab set Product_Stock=" + updatedStock + " where Product_Id=" + productid;
                    int aw = obj.Fn_Nonquery(up);

                }
                string df = "select Balance_Amount from Account_Tab where User_Id=" + Session["uid"] + "and Account_Number='" + txtAccNumber.Text + "'";
                string gh = obj.Fn_Scalar(df);
                int jk = Convert.ToInt32(gh);
                int kl = Convert.ToInt32(txtPayAmount.Text);
                int ds = jk - kl;



                int uid = Convert.ToInt32(Session["uid"]);
                int j = obj3.amountreduce(txtAccNumber.Text, uid, ds);
                lblPayStatus.Text = "payed";

            }
        }
    }
}