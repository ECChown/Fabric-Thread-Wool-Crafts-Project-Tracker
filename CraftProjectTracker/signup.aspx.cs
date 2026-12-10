using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using static System.Net.Mime.MediaTypeNames;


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
            if (DataValidation(readUsername, readPassword, readRePassword, readEmail, readDoB))
            {
                SaveInfo(readUsername, readPassword, readName, readSurname, readEmail);
            }
        }
        
        protected bool DataValidation(string usn, string pw,string pw2,string email, string dob)
        {

            if (pw != pw2)
            {
                warningTxt.InnerText = "Passwords do not match.";
                Debug.Write("Passwords do not match.");
                return false;
            }
            if (email.Contains('@') == false)
            {
                warningTxt.InnerText = "Invalid email.";
                Debug.Write("Invalid email.");
                return false;
            }
            SqlDataReader myreader;
            var sqlWork = new SqlCommand();
            //find a row from Users table where Username matches
            sqlWork.CommandText = "select [UserName] from [User] where [UserName] ='" + usn + "'";
            sqlWork.CommandType = System.Data.CommandType.Text;
            //Get Database information from DBClass.cs, for development we will be editing the Crafting.Dev database
            DBClass.PrepareQuery(sqlWork, "DEV");
            myreader = sqlWork.ExecuteReader();
            //If a username is found
            if (myreader.HasRows)
            {
                warningTxt.InnerText = "Username taken.";
                DBClass.CloseQuery(myreader, sqlWork);
                return false;
            }
            else
            {
                DBClass.CloseQuery(myreader, sqlWork);
                return true;
            }
        }

  

        protected bool SaveInfo(string un, string pw, string name, string surn, string email)
        {
            //Hash password using Sha256
            var hashAsString = "";
            using (var sha256 = new SHA256Managed())
            {
                hashAsString = BitConverter.ToString(sha256.ComputeHash(Encoding.UTF8.GetBytes(pw))).Replace("-", "");
            }
            string insertQuery = "insert into [User] ([UserName],[Surname],[FirstName],[Password],[Email]) values ('" + un + "','" + surn + "','" + name + "','" + hashAsString + "','" + email + "')";
            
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
                Debug.Write("Fail.\n");
                return false;
            }

        }
    }
}