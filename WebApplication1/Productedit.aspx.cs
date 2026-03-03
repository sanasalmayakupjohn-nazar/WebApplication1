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
    public partial class Productedit : System.Web.UI.Page
    {
        Class1 obj = new Class1();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadCategory();
                getgrid();
            }
        }
        public void loadCategory()
        {
            string s = "select Cat_Id, Cat_Name from CatTab";
            DataSet ds = obj.fnexeadapter(s);

            ddlCategory.DataSource = ds;
            ddlCategory.DataTextField = "Cat_Name";
            ddlCategory.DataValueField = "Cat_Id";
            ddlCategory.DataBind();

            ddlCategory.Items.Insert(0, new ListItem("--Select Category--", "0"));
        }

        public void getgrid()
        {
            string s = "select * from ProductTab";
            DataSet ds = obj.fnexeadapter(s);
            GridView1.DataSource = ds;
            GridView1.DataBind();
        }

        public void getgrid(int cid)
        {
            string s = "select * from ProductTab where Cat_Id=" + cid;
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
            TextBox txtname = (TextBox)GridView1.Rows[i].Cells[1].Controls[0];
            TextBox txtauth = (TextBox)GridView1.Rows[i].Cells[2].Controls[0];
            TextBox txtprice = (TextBox)GridView1.Rows[i].Cells[3].Controls[0];
            TextBox txtdesc = (TextBox)GridView1.Rows[i].Cells[4].Controls[0];
            TextBox txtstoc = (TextBox)GridView1.Rows[i].Cells[5].Controls[0];
            TextBox txtstat = (TextBox)GridView1.Rows[i].Cells[6].Controls[0];
            FileUpload fu = (FileUpload)GridView1.Rows[i].FindControl("FileUpload1");
            HiddenField hf = (HiddenField)GridView1.Rows[i].FindControl("HiddenField1");

            string imagePath = hf.Value;

            // IF NEW IMAGE SELECTED
            if (fu.HasFile)
            {
                imagePath = "~/Bookproimages/" + fu.FileName;
                fu.SaveAs(Server.MapPath(imagePath));
            }

                string str = "update ProductTab set Product_Name='" + txtname.Text + "',Author='" + txtauth.Text + "',Product_Price=" + txtprice.Text + ",Product_Desc='" + txtdesc.Text + "',Product_Stock=" + txtstoc.Text + ",Product_Stat='" + txtstat.Text + "',Product_Image='" + imagePath + "' where Product_Id=" + getid;


                obj.Fnnonquery(str);
                GridView1.EditIndex = -1;

                int cid = Convert.ToInt32(ddlCategory.SelectedValue);
                if (cid == 0) getgrid();
                else getgrid(cid);
            
        }
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            getgrid();
        }
        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int cid = Convert.ToInt32(ddlCategory.SelectedValue);

            if (cid == 0)
            {
                getgrid(); 
            }
            else
            {
                getgrid(cid); 
            }
        }

        
    }

}
    