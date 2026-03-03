using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;   // for MailMessage, SmtpClient
using System.Text;       // for Encoding.UTF8


namespace WebApplication1
{
    public partial class AdminFB : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindFeedback();
            }

        }
        private void BindFeedback()
        {
            string query = "select f.Fb_Id, f.Fb_Msg, f.Fb_RpMsg, f.Fb_Status, u.User_Name, u.User_Email " +
                "from FbTab f " +
                "join UserRegTab u on f.User_Id = u.User_Id " +
                "order by f.Fb_Id desc";

            DataTable dt = obj.fnexedatatable(query);
            GridViewFb.DataSource = dt;
            GridViewFb.DataBind();
        }
        protected void GridViewFb_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "UpdateFb")
            {// Get the GridView row
                GridViewRow row = (GridViewRow)((Button)e.CommandSource).NamingContainer;

                // Get Fb_Id from CommandArgument
                string fbId = e.CommandArgument.ToString();

                // Get the reply and status from the row controls
                string reply = ((TextBox)row.FindControl("TextFbReply")).Text.Trim();
                string status = ((DropDownList)row.FindControl("DropFbStatus")).SelectedValue;

                // Get user email from hidden field or DataKey
                string toEmail = GridViewFb.DataKeys[row.RowIndex]["User_Email"].ToString();
                string userName = GridViewFb.DataKeys[row.RowIndex]["User_Name"].ToString();

                string query = "update FbTab set Fb_RpMsg='" + reply + "', Fb_Status='" + status + "'where Fb_Id=" + fbId;
                int result = obj.Fnnonquery(query);

                if (result == 1)
                {
                    try
                    {
                        string subject = "Reply to your feedback";
                        string body = $"Hi {userName},<br/><br/>Your feedback reply:<br/>{reply}<br/><br/>Status: {status}<br/><br/>Thanks,<br/>Admin Team";
                        SendEmail2("BUSY BEE", "sanazar0202@gmail.com", "innj iapv xtms thcx", userName, toEmail, subject, body);

                        LabelMsg.Text = "Feedback updated and email sent successfully!";
                        BindFeedback(); // refresh GridView
                    }
                    catch (Exception ex)
                    {
                        LabelMsg.Text = "Feedback updated but email failed: " + ex.Message;
                    }
                }
                else
                {
                    LabelMsg.Text = "Failed to update feedback.";
                }

            }
        }
        public static void SendEmail2(string yourName, string yourGmailUserName, string yourGmailPassword, string toName, string toEmail, string subject, string body)
        {
            string from = yourGmailUserName;
            MailMessage message = new MailMessage(from, toEmail);

            message.Subject = subject;
            message.Body = body;
            message.BodyEncoding = Encoding.UTF8;
            message.IsBodyHtml = true;

            SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
            client.EnableSsl = true;
            client.UseDefaultCredentials = false;
            client.Credentials = new System.Net.NetworkCredential(yourGmailUserName, yourGmailPassword);

            client.Send(message);
        }
    }
}
  
