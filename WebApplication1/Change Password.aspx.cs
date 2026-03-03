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
    public partial class Change_Password : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            string op = "Select Login_Password FROM LogInTab WHERE Reg_Id = " + Session["userid"] + "";
            string j = obj.Fnexescalar(op).ToString();
            TextBox1.Text = j;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            String h = "update LogInTab set Login_Password= ('" + TextBox2.Text + "') WHERE Reg_Id = " + Session["userid"] + "";
            int i = obj.Fnnonquery(h);
            if (i == 1)
            {
                Label1.Visible = true;
                Label1.Text = "Password Changed";
            }


        }
    }
}