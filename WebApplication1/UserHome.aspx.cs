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
    public partial class UserHome : System.Web.UI.Page
    {
        Class1 objcls = new Class1();
        protected void Page_Load(object sender, EventArgs e)

        {

                string p = "select User_Name, User_Age, User_Address, User_Phone,User_Email,User_Pincode from UserRegTab where User_Id=" + Session["userid"] + "";
                SqlDataReader dr = objcls.fnexereader(p);

                while (dr.Read())
                {
                    TextBox1.Text = dr["User_Name"].ToString();
                    TextBox2.Text = dr["User_Age"].ToString();
                    TextBox3.Text = dr["User_Address"].ToString();
                    TextBox4.Text = dr["User_Phone"].ToString();
                    TextBox5.Text = dr["User_Email"].ToString();
                    TextBox6.Text = dr["User_Pincode"].ToString();
                }
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            string ne = "update table2 set Age=" + TextBox2.Text + ", Address='" + TextBox3.Text + "'where Id=" + Session["uid"] + "";
           int r = objcls.Fnnonquery(ne);
            if (r == 1)
            {
                Label1.Text = "Updated";
            }
        }
    }
}