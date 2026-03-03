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
    public partial class AddtoCart : System.Web.UI.Page
    {
        Class1 ob = new Class1();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                getgrid();
            }
        }
        public void getgrid()
            {
            int userId = Convert.ToInt32(Session["userid"]);
            string s = "select * from CartTab left join ProductTab on CartTab.Prod_Id = ProductTab.Product_Id where CartTab.User_Id = " + userId + " and Cart_Status = 1";
            DataSet ds = ob.fnexeadapter(s);

                GridView1.DataSource = ds;
                GridView1.DataBind();
            }
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            getgrid();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int i = e.RowIndex;
            int prodId = Convert.ToInt32(GridView1.DataKeys[i].Values["Prod_Id"]);  // get product id
            int userId = Convert.ToInt32(GridView1.DataKeys[i].Values["User_Id"]);  // get user id

            // Get the quantity from the editable
            TextBox txtQuantity = (TextBox)GridView1.Rows[i].FindControl("txtQuantity");
            int quantity = Convert.ToInt32(txtQuantity.Text);

            // Get price from GridView cell (assuming it's cell 1)
            Label lblPrice = (Label)GridView1.Rows[i].FindControl("lblPrice");
            decimal price = Convert.ToDecimal(lblPrice.Text);


            // Calculate SubTotal
            decimal subTotal = quantity * price;

            // Build UPDATE query
            string q = "update CartTab set Quantity = " + quantity + ", Sub_Total = " + subTotal + " where Prod_Id = " + prodId + " AND User_Id = " + userId;
            ob.Fnnonquery(q);
            GridView1.EditIndex = -1;
            getgrid();

        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            getgrid();
        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int i = e.RowIndex;

            int prodId = Convert.ToInt32(GridView1.DataKeys[i].Values["Prod_Id"]);
            int userId = Convert.ToInt32(GridView1.DataKeys[i].Values["User_Id"]);

            string q = "delete from CartTab where Prod_Id = " + prodId + " AND User_Id = " + userId;

            ob.Fnnonquery(q);

            getgrid();
        }

        protected void orderbutn_Click(object sender, EventArgs e)
        {
            Response.Redirect("Account.aspx");
        }
    }
}
