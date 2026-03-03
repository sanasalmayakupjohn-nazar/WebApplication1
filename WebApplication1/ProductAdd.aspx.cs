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
    public partial class ProductAdd : System.Web.UI.Page
    {
        Class1 ob = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack)
            {
                string n = "select Cat_Id,Cat_Name from CatTab";
                DataSet ds = ob.fnexeadapter(n);

                DropDownList1.DataSource = ds;
                DropDownList1.DataTextField = "Cat_Name";
                DropDownList1.DataValueField = "Cat_Id";
                DropDownList1.DataBind();
                DropDownList1.Items.Insert(0, "-select-");
            }

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string pc = "~/Bookproimages" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(pc));

            int st = Convert.ToInt32(TextBox5.Text);
            decimal price = Convert.ToDecimal(TextBox4.Text);
            string s = "INSERT INTO ProductTab VALUES('" + DropDownList1.SelectedItem.Value + "', '" + TextBox1.Text + "', '" + TextBox2.Text + "', '" + pc + "', " + price + ",'" + TextBox3.Text + "', " + st + ", 'AVAILABLE')";
            int ins = ob.Fnnonquery(s);
            if (ins == 1)
            {
                Label1.Visible = true;
                Label1.Text = "PRODUCT SUCCESSFULY ADDED";
            }
        }
    }
}
    
