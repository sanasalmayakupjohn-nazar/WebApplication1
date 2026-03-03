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
    public partial class Payment : System.Web.UI.Page
    {
        Class1 ob = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)

            {

                int billId = Convert.ToInt32(Request.QueryString["billid"]);

                // Get Bill + Customer Details
                string billQry = "select BillTab.Bill_Id, BillTab.Bill_Date, BillTab.Bill_Total,UserRegTab.User_Name, UserRegTab.User_Address, UserRegTab.User_Phone from BillTab join UserRegTab on BillTab.User_Id = UserRegTab.User_Id where BillTab.Bill_Id=" + billId;

                SqlDataReader dr = ob.fnexereader(billQry);

                if (dr.Read())
                {
                    LabelBillId.Text = dr["Bill_Id"].ToString();
                    LabelDate.Text = Convert.ToDateTime(dr["Bill_Date"]).ToString("dd-MM-yyyy");
                    LabelTotal.Text = dr["Bill_Total"].ToString();

                    LabelName.Text = dr["User_Name"].ToString();
                    LabelAddress.Text = dr["User_Address"].ToString();
                    
                }
                dr.Close();


                //Get Bill Details
                string detailQry = "select ProductTab.Product_Name from BillDetailsTab join ProductTab on BillDetailsTab.Product_Id = ProductTab.Product_Id where BillDetailsTab.Bill_Id=" + billId;

                SqlDataReader dr2 = ob.fnexereader(detailQry);

                string products = "";

                while (dr2.Read())
                {
                    products += dr2["Product_Name"].ToString() + "<br/>";
                }

                dr2.Close();

                LabelProducts.Text = products;
            }



        }

        protected void ButtonSBMT_Click(object sender, EventArgs e)
        {
            int uid = Convert.ToInt32(Session["userid"]);
            string feedback = TextFB.Text;

            string ins = "insert into FbTab values (" + uid + ", '" + feedback + "', 'Admin', 'User FeedBack')";
            ob.Fnnonquery(ins);

            LabelSUCS.Text = "Thank you! Your feedback has been submitted.";

            TextFB.Text = "";
        }
    }
}