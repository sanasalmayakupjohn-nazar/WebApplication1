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
    public partial class View1Product : System.Web.UI.Page
    {
        Class1 ob = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
               
        if (!IsPostBack)
                {
                    int pid = Convert.ToInt32(Request.QueryString["pid"]);
                    LoadStockDDL();
                    loadProduct();
            }
        }

        public void LoadStockDDL()
        {
            string s = "select * from ProductTab where Product_Id='" + Session["Product_Id"] + "'";
            DataSet ds = ob.fnexeadapter(s);

            DropDownList1.Items.Clear();

            if (ds.Tables[0].Rows.Count > 0)
            {
                int stock = Convert.ToInt32(ds.Tables[0].Rows[0]["Product_Stock"]);

                if (stock > 0)
                {
                    for (int i = 1; i <= stock; i++)
                    {
                        DropDownList1.Items.Add(i.ToString());
                    }

                    lblSt.Text = "";
                }
                else
                {
                    lblSt.Text = "Out of Stock";
                }
            }
        }
        public void loadProduct()
        {
            string s = "select * from ProductTab where Product_Id='" + Session["Product_Id"] + "'";
            SqlDataReader dr = ob.fnexereader(s);
            while (dr.Read())
            { 
                Label1.Text = dr["Product_Name"].ToString();
                Session["Product_Name"] = dr["Product_Name"].ToString();

                Label2.Text = dr["Author"].ToString();
                Label3.Text = "₹" + dr["Product_Price"].ToString();

                Session["Product_Price"] = dr["Product_Price"].ToString();

                Label4.Text = dr["Product_Desc"].ToString();
                Image1.ImageUrl = dr["Product_Image"].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
           
            int userId = Convert.ToInt32(Session["userid"]);
            int productId = Convert.ToInt32(Session["Product_Id"]);
            int quantity = Convert.ToInt32(DropDownList1.SelectedItem.Text);
            decimal price = Convert.ToDecimal(Session["Product_Price"]);

            decimal subTotal = price * quantity;

            string ins = "insert into CartTab values(" + userId + "," + productId + "," + quantity + "," + subTotal + ",'1')";
            int i = ob.Fnnonquery(ins);
            if(i==1)
            {
                Label6.Visible = true;
                Label6.Text = "Added to Cart";

            }
          
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewAllPro.aspx");
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            Response.Redirect("ViewCart.aspx");
        }
    }

}
