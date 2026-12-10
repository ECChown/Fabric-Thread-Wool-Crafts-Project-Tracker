using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CraftProjectTracker
{
    public partial class login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void loginButton_Click(object sender, EventArgs e)
        {
            string readUsername = unField.Text;
            string readPassword = pwField.Value;
            bool verification = readDatabase(readUsername,readPassword);
            Debug.Write(verification + "\n");
        }
        //Response.Redirect("Webform.aspx");

        protected bool readDatabase(string usn, string pwf)
        {
            SqlDataReader myreader;

            var sqlWork = new SqlCommand();
            var hashAsString = "";
            using (var sha256 = new SHA256Managed())
            {
                hashAsString = BitConverter.ToString(sha256.ComputeHash(Encoding.UTF8.GetBytes(pwf))).Replace("-", "");
            }
            //find a row from Users table where Username and password match
            sqlWork.CommandText = "select [UserName] from [User] where [UserName] ='" + usn + "' and [Password] = '" + hashAsString + "'";
            sqlWork.CommandType = System.Data.CommandType.Text;
            //Get Database information from DBClass.cs, for development we will be editing the Crafting.Dev database
            DBClass.PrepareQuery(sqlWork, "DEV");
            myreader = sqlWork.ExecuteReader();
            //If a username and password is found
            if (myreader.HasRows)
            {
                DBClass.CloseQuery(myreader, sqlWork);
                return true;
            }
            else
            {
                DBClass.CloseQuery(myreader, sqlWork);
                return false;
            }
        }

        protected void signupButton_Click(object sender, EventArgs e)
        {
            Response.Redirect("signup.aspx");
        }
    }
}