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
    public partial class Catedit : System.Web.UI.Page
    { Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        
            {
                if (!IsPostBack)
                    getgrid();
            }
            public void getgrid()
            {
                string s = "select * from CatTab";
                DataSet ds = obj.fnexeadapter(s);


           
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
            int getid = Convert.ToInt32(GridView1.DataKeys[i].Value);
            TextBox txtname = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
            TextBox txtdesc = (TextBox)GridView1.Rows[i].Cells[4].Controls[0];
            TextBox txtstat = (TextBox)GridView1.Rows[i].Cells[6].Controls[0];

            FileUpload fu = (FileUpload)GridView1.Rows[i].FindControl("FileUpload1");
            HiddenField hf = (HiddenField)GridView1.Rows[i].FindControl("HiddenField1");

            string imagePath = hf.Value;

            // IF NEW IMAGE SELECTED
            if (fu.HasFile)
            {
                imagePath = "~/catimages/" + fu.FileName;
                fu.SaveAs(Server.MapPath(imagePath));
            }


            string str = "update CatTab set Cat_Name='" + txtname.Text + "',Cat_Desc='" + txtdesc.Text + "',Cat_Status='" + txtstat.Text + "',Cat_Image='" + imagePath + "' where Cat_Id=" + getid;


            int r = obj.Fnnonquery(str);
            GridView1.EditIndex = -1;
            getgrid();
        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {

            GridView1.EditIndex = -1;
            getgrid();
        }
    }
    
}