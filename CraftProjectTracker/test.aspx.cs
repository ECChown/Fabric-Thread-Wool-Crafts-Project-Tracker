using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Drawing.Imaging;
using System.Diagnostics;

namespace CraftProjectTracker
{
    //Reference code for reading from Database.
    public partial class test : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack == false)
            {
                SqlDataReader myreader;

                var sqlWork = new SqlCommand();
                sqlWork.CommandText = "select * from [User]";
                sqlWork.CommandType = System.Data.CommandType.Text;
                //Get Database information from DBClass.cs, for development we will be editing the Crafting.Dev database
                DBClass.PrepareQuery(sqlWork, "DEV");
                myreader = sqlWork.ExecuteReader();
                Repeater1.DataSource = myreader;
                Repeater1.ItemDataBound +=
                    new RepeaterItemEventHandler(this.Repeater1_ItemDataBound);
                Repeater1.DataBind();
                DBClass.CloseQuery(myreader, sqlWork);
                Debug.Write("Hello.\n");

            }
        }

        protected void Repeater1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            Debug.Write("Bound.");
            if (e.Item.ItemType == ListItemType.Item ||
                e.Item.ItemType == ListItemType.AlternatingItem)
            {
                var literal = (Literal)e.Item.FindControl("Literal1");
                literal.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "UserName"));
                Debug.Write(literal + "\n");

            }
            else
            {
                Debug.Write("Fail.\n");
            }
        }
        
        protected void readDatabase()
        {

        }
    }
}