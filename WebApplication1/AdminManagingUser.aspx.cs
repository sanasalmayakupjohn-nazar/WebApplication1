using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

namespace WebApplication1
{
    public partial class AdminManagingUser : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            

            if (!IsPostBack)
            {
                BindUsers();
            }

        }
        private void BindUsers()
        {
            string query = "select User_Id, User_Name from UserRegTab order by User_Name";
            DataTable dt = obj.fnexedatatable(query);

            DropDownUsers.DataSource = dt;
            DropDownUsers.DataTextField = "User_Name";
            DropDownUsers.DataValueField = "User_Id";
            DropDownUsers.DataBind();
        }
        protected void BtnUpdateStatus_Click(object sender, EventArgs e)
        {
            string userId = DropDownUsers.SelectedValue;
            string status = RadioStatus.SelectedValue; // ACTIVE or BLOCKED

            string query = "update UserRegTab set User_Status='" + status + "' where User_Id=" + userId;
            int result = obj.Fnnonquery(query);

            if (result == 1)
            {
                LabelMessage.Text = "User status updated to " + status + " successfully!";
            }
            else
            {
                LabelMessage.Text = "Failed to update user status.";
            }
        }
    }
 
}