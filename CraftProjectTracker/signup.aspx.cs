using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data.SqlClient;


namespace CraftProjectTracker
{
    public partial class signup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void loginSUButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("login.aspx");
        }

        protected void signUpSUbutton_Click1(object sender, EventArgs e)
        {
            string readUsername = unSUfield.Value;
            string readPassword = pwSUfield.Value;
            string readRePassword = pw2SUfield.Value;
            string readName = fnSUfield.Value;
            string readSurname = lnSUfield.Value;
            string readEmail = emSUfield.Value;
            string readDoB = dobSUfield.Value;
            DataValidation(readUsername, readPassword, readRePassword, readName, readSurname, readEmail, readDoB);
            SaveInfo(readUsername, readPassword, readName, readSurname, readEmail);
        }

        protected bool DataValidation(string un,string pw,string pw2,string name,string surn,string email, string dob)
        {
            return false;
        }

        protected bool SaveInfo(string un, string pw, string name, string surn, string email)
        {
            string insertQuery = "insert into [User] ([UserName],[Surname],[FirstName],[Password],[Email]) values ('" + un + "','" + surn + "','" + name + "','" + pw + "','" + email + "')";
            SqlDataReader myreader;
            try
            {
                var sqlWork = new SqlCommand();
                //find a row from Users table where Username and password match
                sqlWork.CommandText = insertQuery;
                sqlWork.CommandType = System.Data.CommandType.Text;
                DBClass.PrepareQuery(sqlWork, "DEV");
                myreader = sqlWork.ExecuteReader();
                Debug.Write("Success.");
                return true;
            }
            catch
            {
                Debug.Write("Fail.");
                return false;
            }
            
        }
    }
}