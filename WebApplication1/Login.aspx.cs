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
    public partial class Login : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            string str = "select count(Reg_Id) from LogInTab where Login_UName='" + TextBox1.Text + "'and Login_Password='" + TextBox2.Text + "'";
            string cid = obj.Fnexescalar(str);
            int cid1 = Convert.ToInt32(cid);
            if (cid1 == 1)
            {
                string str1 = "select Reg_Id from LogInTab where Login_UName='" + TextBox1.Text + "'and Login_Password='" + TextBox2.Text + "'";
                string regid = obj.Fnexescalar(str1);
                Session["userid"] = regid;


                string str2 = "select Log_Type from LogInTab where Login_UName='" + TextBox1.Text + "'and Login_Password='" + TextBox2.Text + "'";
                string logtype = obj.Fnexescalar(str2);
                if (logtype == "ADMIN")
                {
                    Response.Redirect("AdminHome.aspx");
                }
                else if (logtype == "USER")
                {
                  
                    string queryStatus = "select User_Status from UserRegTab where User_Id= '"+regid+"'";
                    string status = obj.Fnexescalar(queryStatus);

                    if (status== "ACTIVE")
                    {
                        Response.Redirect("UseruHome.aspx");
                    }
                    else
                    {
                        Labelblk.Text = "Blocked by admin! Contact support.";
                    }
                }
            }
            else
            {
                Panel1.Visible = true;
                Label1.Text = "INVALID ENTRY";
            }


        }
    }
}