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
    public partial class Insertadmin : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string chkname = TextBox4.Text.Trim();
            string checkUser = "select count(*) from LogInTab where Login_UName = '" + chkname + "'";
            int userExists = Convert.ToInt32(obj.Fnexescalar(checkUser));

            if (userExists > 0) // username already taken
            {
                Labelt.Text = "Username already exists! Please choose another.";
                TextBox4.Focus(); // move cursor back to username textbox
                return;
            }
            string sel = "select max(Reg_Id) from LogInTab";
            string maxregid = obj.Fnexescalar(sel);
            int regid = 0;
            if (maxregid == "")
            {
                regid = 1;
            }
            else
            {
                int newregid = Convert.ToInt32(maxregid);
                regid = newregid + 1;
            }
            string ins = "insert into AdminRegTab values(" + regid + ",'" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "')";
            int i = obj.Fnnonquery(ins);
            if (i == 1)
            {
                string inslog = "insert into LogInTab values(" + regid + ",'" + TextBox4.Text + "','" + TextBox5.Text + "','ADMIN')";
                int j = obj.Fnnonquery(inslog);
                if (i == 1 && j == 1)
                {
                    Label1.Text = "Successfully Registered";
                }
            }
            else
            {
                Label1.Text = "Invalid entry";
                Labelt.Text = "";
            }

        }
    }
}