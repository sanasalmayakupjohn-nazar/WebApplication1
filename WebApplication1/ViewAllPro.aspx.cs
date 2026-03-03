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
    public partial class WebForm4 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Class1 ob = new Class1();
            if (!IsPostBack)
            {
                string st = "select * from ProductTab where Product_Stat='AVAILABLE' and Cat_Id=" + Session["Cat_Id"];

                DataSet ds = ob.fnexeadapter(st);

                DataList1.DataSource = ds;
                DataList1.DataBind();
            }
        }

        protected void ImageButton1_Command(object sender, CommandEventArgs e)
        {
            int getid = Convert.ToInt32(e.CommandArgument);
            Session["Product_Id"] = getid;
            Response.Redirect("View1Product.aspx");
        }
    }
}