
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Xml.Linq;
using System.Data.Common;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace CraftProjectTracker
{
    public class DBClass
    {
        public static string DBName = "Crafting";
        public static void PrepareQuery(System.Data.SqlClient.SqlCommand sqlQuery, string sEnvironment)
        {



            var sqlCon = new System.Data.SqlClient.SqlConnection();

            if (sEnvironment.ToUpper() == "LIVE") { DBName = "Crafting"; } else { DBName = "Crafting_Dev"; }
           ;

            sqlCon.ConnectionString = @"packet size=4096;TrustServerCertificate=True;user ID=sa;password=4wes0me!;data source=""localhost\SQLEXPRESS"";persist security info=True;initial catalog=" + DBName;
            sqlQuery.Connection = sqlCon;
            sqlCon.Open();
            sqlQuery.Parameters.Clear();
            sqlQuery.Parameters.Add(new System.Data.SqlClient.SqlParameter("@RETURN_VALUE", System.Data.SqlDbType.Int, 4, System.Data.ParameterDirection.ReturnValue, false, 0, 0, "", System.Data.DataRowVersion.Current, null));
        }

        public static void CloseDB(System.Data.SqlClient.SqlCommand sqlQuery)
        {
            System.Data.SqlClient.SqlConnection sqlCon;
            try
            {
                sqlCon = sqlQuery.Connection;
                sqlCon.Close();
            }
            catch (Exception ex)
            {
            }
        }

        public static void CloseQuery(System.Data.SqlClient.SqlDataReader rdrData, System.Data.SqlClient.SqlCommand sqlQuery)
        {
            System.Data.SqlClient.SqlConnection sqlCon;
            try
            {
                rdrData.Close();
            }
            catch (Exception ex)
            {
            }

            try
            {
                sqlCon = sqlQuery.Connection;
                sqlCon.Close();
            }
            catch (Exception ex)
            {
            }

        }

        public static void LogDB(string environment, string LogText)
        {



            var sqlWork = new System.Data.SqlClient.SqlCommand();
            sqlWork.CommandText = "insert into Logging (Logging_Text) values (@Text)";
            DBClass.PrepareQuery(sqlWork, environment);
            sqlWork.Parameters.AddWithValue("@Text", LogText);
            sqlWork.ExecuteNonQuery();
            DBClass.CloseDB(sqlWork);

        }

        public static void WriteLog(string strLog)
        {
            string logFilePath = @"C:\Logs\Log-" + System.DateTime.Today.ToString("MM-dd-yyyy") + "." + "txt";
            FileInfo logFileInfo = new FileInfo(logFilePath);
            DirectoryInfo logDirInfo = new DirectoryInfo(logFileInfo.DirectoryName);
            if (!logDirInfo.Exists) logDirInfo.Create();
            using (FileStream fileStream = new FileStream(logFilePath, FileMode.Append))
            {
                using (StreamWriter log = new StreamWriter(fileStream))
                {
                    log.WriteLine(strLog);
                }
            }
        }


        public static string Hash(string password)
        {
            var bytes = new UTF8Encoding().GetBytes(password);
            byte[] hashBytes;
            using (var algorithm = new System.Security.Cryptography.SHA512Managed())
            {
                hashBytes = algorithm.ComputeHash(bytes);
            }
            return Convert.ToBase64String(hashBytes);
        }



        public static string FixNullStr(string work)
        {
            if (work is null) { work = ""; }
            ;
            return work;
        }

        public static int FixNullInt(int? work)
        {
            return work ?? 0;
        }
    }
}