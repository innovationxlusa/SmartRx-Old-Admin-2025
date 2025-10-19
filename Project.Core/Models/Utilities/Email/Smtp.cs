using System;
using System.Data;

namespace Project.Core.Models.Utilities.Email
{
    public class Smtp
    {
        public string CompanyID { get; set; }
        public string Server { get; set; }
        public int Port { get; set; }
        public bool UseDefaultCredentials { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public bool EnableSsl { get; set; }
        public int Timeout { get; set; }
        public string SenderMail { get; set; }
        public string SenderName { get; set; }

        public static Smtp SetSmtpInformation(DataRow row)
        {
            return new Smtp
            {
                CompanyID = Convert.ToString(row["CompanyID"]), Server = Convert.ToString(row["MailServer"]), 
                Port = Convert.ToInt32(row["Port"]),
                UserName = Convert.ToString(row["UserName"]), Password = Convert.ToString(row["Password"]), 
                SenderMail = Convert.ToString(row["SenderMail"]),
                EnableSsl = row.Table.Columns.Contains("EnableSsl") ? Convert.ToBoolean(row["EnableSsl"]) : false,
                SenderName = row.Table.Columns.Contains("SenderName") ? Convert.ToString(row["SenderName"]) : string.Empty
            };
        }
    }
    public class SmtpClient
    {
        public static  string companyId { get; set; }
        public static string Server { get; set; }
        public static int Port { get; set; }
        public static bool UseDefaultCredentials { get; set; }
        public static string UserName { get; set; }
        public static string Password { get; set; }
        public static bool EnableSsl { get; set; }
        public static int Timeout { get; set; }
    }

}
