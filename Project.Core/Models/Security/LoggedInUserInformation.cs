using System;
using System.Data;
using Project.Core.Models.Common;
 

namespace Project.Core.Models.Security
{
    public class LoggedInUserInformation
    {
        public string UserId { get; set; }
        public string LastLogInDate { get; set; }
        
        public static LoggedInUserInformation ConvertToLoggedInUser(DataRow row)
        {
            return new LoggedInUserInformation
            {
                UserId = Convert.ToString(row["UserId"]),
                LastLogInDate = Convert.ToString(row["LastLogInDate"])
                
            };
        }
    }
}
