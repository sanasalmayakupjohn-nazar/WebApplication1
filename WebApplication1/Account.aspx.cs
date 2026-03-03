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
    public partial class WebForm5 : System.Web.UI.Page
    {
        Class1 ob = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Panel1.Visible = false;
                Panel2.Visible = false;
                
            }

        }

        protected void TextBoxAc_TextChanged(object sender, EventArgs e)
        {
            Panel1.Visible = false;
            Panel2.Visible = false;
            Panel3.Visible = false;

            int uid = Convert.ToInt32(Session["userid"]);

            ServiceReference1.ServiceClient obj = new ServiceReference1.ServiceClient();

            string res = obj.GetAccountDetails(uid, TextBoxAc.Text);



            if (!string.IsNullOrEmpty(res))
            {
                Panel1.Visible = true;

                string[] arr = res.Split('|');

                TBAcNam1.Text = arr[0];   
                TBBal1.Text = arr[1];
                TBBalOld.Text = arr[1];
            }

                    else
                    {
                        // New account
                        Panel1.Visible = false;
                        Panel2.Visible = true;
                        Panel3.Visible = false;

            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            int uid = Convert.ToInt32(Session["userid"]);

            string ins = "insert into AccTab values(" + uid + ",'" + TBAcNam2.Text+ "','" + TextBoxAc.Text + "'," + TBBal2.Text + ")";

            int i = ob.Fnnonquery(ins);
            if (i == 1)
            {
                Labelin.Text = "Account Created Successfully";
            }
            else
            {
                Labelin.Text = "Error Adding Account";
            }

        }

       

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            decimal oldBal = Convert.ToDecimal(TBBalOld.Text);
            decimal addAmt = Convert.ToDecimal(TBAddAmt.Text);
            decimal newBal = oldBal + addAmt;

            string qry = "update AccTab set Balance_Amount= " + newBal + " where Acc_No = " + TextBoxAc.Text;
            int i = ob.Fnnonquery(qry);

            // Refresh values
            TBBal1.Text = newBal.ToString();
            TBBalOld.Text = newBal.ToString();
            TBAddAmt.Text = "";

          
        }

        protected void ButtonBalupdate_Click(object sender, EventArgs e)
        {
            Panel3.Visible = true;
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Session["accno"] = TextBoxAc.Text;
            Response.Redirect("Checkout.aspx");
        }
    }

}