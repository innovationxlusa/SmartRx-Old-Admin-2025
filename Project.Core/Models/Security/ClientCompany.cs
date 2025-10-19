using System;
using System.Collections.Generic;
using System.Data;

namespace Project.Core.Models.Security
{
    public class ClientCompany
    {
        public string CompanyID { get; set; }
        public string GroupID { get; set; }
        public string GroupName { get; set; }
        public string CompanyName { get; set; }
        public string CompanyEmail { get; set; }
        public string CompanyAddress { get; set; }
        public string LogoUrl { get; set; }

        public static ClientCompany ConvertToClientCompany(DataRow row)
        {
            return new ClientCompany
            {
                CompanyID = Convert.ToString(row["CompanyID"]),
                GroupID = Convert.ToString(row["GroupID"]),
                GroupName = Convert.ToString(row["GroupName"]),
                CompanyName = Convert.ToString(row["CompanyName"]),
                CompanyEmail = Convert.ToString(row["CompanyEmail"]),
                CompanyAddress = Convert.ToString(row["CompanyAddress"]),
                LogoUrl=Convert.ToString(row["LogoUrl"])
            };
        }
    }
}
