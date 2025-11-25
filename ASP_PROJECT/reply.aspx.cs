using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASP_PROJECT
{
    public partial class reply : System.Web.UI.Page
    {
        ConCls obj = new ConCls();
        protected void Page_Load(object sender, EventArgs e)
        {
            string s = "select Admin_Email from Admin_Reg_tab where Admin_Id=" + Session["uid"] + "";
            SqlDataReader dr = obj.Fn_Reader(s);
            while (dr.Read())
            {
                txtFrom.Text = dr["Admin_Email"].ToString();
            }
            string z = "SELECT dbo.User_Reg_tab.User_Email FROM dbo.User_Reg_tab INNER JOIN dbo.Feedback_Tab ON dbo.User_Reg_tab.User_Id = dbo.Feedback_Tab.User_Id where dbo.Feedback_Tab.Feedback_Id=" + Session["feedid"] + "";
            SqlDataReader dr1 = obj.Fn_Reader(z);
            while (dr1.Read())
            {
                txtTo.Text = dr1["User_Email"].ToString();
            }

        }

        protected void btnSend_Click(object sender, EventArgs e)
        {
            string s = "select Admin_Name from Admin_Reg_tab where Admin_Id=" + Session["uid"] + "";
            string cv = obj.Fn_Scalar(s);
            string z = "SELECT dbo.User_Reg_tab.User_Name FROM dbo.User_Reg_tab INNER JOIN dbo.Feedback_Tab ON dbo.User_Reg_tab.User_Id = dbo.Feedback_Tab.User_Id where dbo.Feedback_Tab.Feedback_Id=" + Session["feedid"] + "";
            string gh = obj.Fn_Scalar(z);

            try
            {
                // Try sending the email
                SendEmail2(cv, txtFrom.Text, "nxxf vyak xmbw iomg", gh, txtTo.Text, txtSubject.Text, txtBody.Text);

                // If no exception thrown => email sent successfully
                string updateQuery = "UPDATE Feedback_Tab  SET feedback_Status = 0 WHERE Feedback_Id = " + Session["feedid"] + "";
                obj.Fn_Nonquery(updateQuery);

                Label1.Text = "Email sent successfully. Reply status updated.";
            }
            catch (SmtpException ex)
            {
                Label1.Text = "Failed to send email: " + ex.Message;
            }
            catch (Exception ex)
            {
                Label1.Text = "Unexpected error: " + ex.Message;
            }


        }
        public static void SendEmail2(string yourname, string yourGmailUserName, string yourGmailPassword, string tonaame, string toEmail, string subject, string body)

        {
            string to = toEmail; //To address    
            string from = yourGmailUserName; //From address    
            MailMessage message = new MailMessage(from, to);

            string mailbody = body;
            message.Subject = subject;
            message.Body = mailbody;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;
            SmtpClient client = new SmtpClient("smtp.gmail.com", 587); //Gmail smtp    
            System.Net.NetworkCredential basicCredential1 = new
            System.Net.NetworkCredential(yourGmailUserName, yourGmailPassword);
            client.EnableSsl = true;
            client.UseDefaultCredentials = true;
            client.Credentials = basicCredential1;
            try
            {
                client.Send(message);
            }

            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}