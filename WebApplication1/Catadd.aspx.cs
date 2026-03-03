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
   
    public partial class Cartadd : System.Web.UI.Page
    {
        Class1 ob = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string pc = "~/catimages" + FileUpload1.FileName;
            FileUpload1.SaveAs(MapPath(pc));


            
            string i = "insert into CatTab values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + pc +"', 'AVAILABLE')";
            int ins = ob.Fnnonquery(i);
            if(ins==1)
            {
                Label1.Visible = true;
                Label1.Text = "CATEGORY SUCCESSFULY ADDED";
            }
        }
    }
}