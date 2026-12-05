using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Imaging;


namespace CraftProjectTracker
{
    public partial class test : System.Web.UI.Page
    {

        
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack == false)
            {

                Testclass.test();

                SqlDataReader myreader;

                var sqlWork = new SqlCommand();
                sqlWork.CommandText = "select * from [User]";
                sqlWork.CommandType = System.Data.CommandType.Text;
                DBClass.PrepareQuery(sqlWork, "DEV");
                myreader = sqlWork.ExecuteReader();
                Repeater1.DataSource = myreader;
                Repeater1.DataBind();
                DBClass.CloseQuery(myreader, sqlWork);

            }
        }

        protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var literal = (Literal)e.Item.FindControl("Literal1");
                literal.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "UserName"));
                
            }
        }

    }
}