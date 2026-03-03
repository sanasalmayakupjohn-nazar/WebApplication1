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
    public partial class Checkout : System.Web.UI.Page
    {
        Class1 ob = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 1. Get user details
                string u = "select * from UserRegTab where User_Id=" + Session["userid"];
                SqlDataReader dr = ob.fnexereader(u);
                while (dr.Read())
                {
                    LabelName.Text = dr["User_Name"].ToString();
                    LabelAddr.Text = dr["User_Address"].ToString();
                    Labelph.Text = dr["User_Phone"].ToString();
                }
                dr.Close();

            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewCart.aspx");
        }

        protected void Buttonpay_Click(object sender, EventArgs e)
        {
            int uid = Convert.ToInt32(Session["userid"]);
            string accno = Session["accno"].ToString();

            string totalQry = "select sum(Sub_Total) from CartTab where User_Id=" + uid + " and Cart_Status=1";
            object totalObj = ob.Fnexescalar(totalQry);

            if (totalObj == null)
            {
                LabMsg.Text = "Cart is empty!";
                return;
            }

            decimal total = Convert.ToDecimal(totalObj);

            
            ServiceReference2.ServiceClient obj = new ServiceReference2.ServiceClient();
            decimal result = obj.DeductAmount(uid, accno, total);

            if (result == -1)
            {
                LabMsg.Text = "Insufficient Balance!";
                return;
            }

            //Insert Bill
            string billInsert = "insert into BillTab values(" + uid + ",getdate()," + total + ",'Paid')";
            ob.Fnnonquery(billInsert);

            //Get Bill_Id
            string billIdQry = "select max(Bill_Id) from BillTab where User_Id=" + uid;
            int billId = Convert.ToInt32(ob.Fnexescalar(billIdQry));

            //Get product list
            string s = "select Prod_Id from CartTab where User_Id=" + uid + " and Cart_Status=1";
            SqlDataReader dr = ob.fnexereader(s);

            List<int> pdtlist = new List<int>();

            while (dr.Read())
            {
                pdtlist.Add(Convert.ToInt32(dr["Prod_Id"]));
            }
            dr.Close();

            //Insert into BillDetailsTab
            foreach (int pid in pdtlist)
            {
                string q = "select Quantity, Product_Price from CartTab join ProductTab on CartTab.Prod_Id = ProductTab.Product_Id where User_Id=" + uid + " and Cart_Status=1 and CartTab.Prod_Id=" + pid;


                SqlDataReader dr1 = ob.fnexereader(q);

                int qty = 0;
                decimal price = 0;
                decimal subtotal = 0;

                while (dr1.Read())
                {
                    qty = Convert.ToInt32(dr1["Quantity"]);
                    price = Convert.ToDecimal(dr1["Product_Price"]);
                    subtotal = qty * price;
                }
                dr1.Close();
                string detailInsert = "insert into BillDetailsTab values("
                        + billId + "," + pid + "," + qty + "," + price + "," + subtotal + ")";

                    ob.Fnnonquery(detailInsert);

                //Get stock
                string stockQry = "select Product_Stock from ProductTab where Product_Id=" + pid;
                int stock = Convert.ToInt32(ob.Fnexescalar(stockQry));

                int newStock = stock - qty;

                //Update stock
                string updateStock = "update ProductTab set Product_Stock=" + newStock + " where Product_Id=" + pid;
                ob.Fnnonquery(updateStock);

            }
            //Update Cart Status
            string updCart = "update CartTab set Cart_Status=0 where User_Id=" + uid + " and Cart_Status=1";
                ob.Fnnonquery(updCart);


            Response.Redirect("Receipt.aspx?billid=" + billId);

            

        }
}    
    
}