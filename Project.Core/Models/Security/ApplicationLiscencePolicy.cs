using System;
using System.Data;

namespace Project.Core.Models.Security
{
    public class ApplicationLiscencePolicy
    {
        public string ClientID { get; set; }
        public bool IsCompanyLimit { get; set; }
        public int CompanyLimit { get; set; }
        public bool IsAreaLimit { get; set; }
        public int AreaLimit { get; set; }
        public bool IsUserLimit { get; set; }
        public int UserLimit { get; set; }
        public bool IsEmployeeLimit { get; set; }
        public int EmployeeLimit { get; set; }
        public string ExpireDate { get; set; }


        public static ApplicationLiscencePolicy ConvertToApplicationLiscencePolicy(DataRow row)
        {
            var model = new ApplicationLiscencePolicy();
            model.ClientID = Convert.ToString(row["ClientID"]);
            model.IsCompanyLimit = Convert.ToBoolean(row["IsCompanyLimit"]);
            model.CompanyLimit = Convert.ToInt32(row["CompanyLimit"]);
            model.IsAreaLimit = Convert.ToBoolean(row["IsAreaLimit"]);
            model.AreaLimit = Convert.ToInt32(row["AreaLimit"]);
            model.IsUserLimit = Convert.ToBoolean(row["IsUserLimit"]);
            model.UserLimit = Convert.ToInt32(row["UserLimit"]);

            model.IsEmployeeLimit = Convert.ToBoolean(row["IsEmployeeLimit"]);
            model.EmployeeLimit = Convert.ToInt32(row["EmployeeLimit"]);
            model.ExpireDate = Convert.ToDateTime(row["ExpireDate"]).ToString("dd-MMM-yyyy");
            return model;
        }
       
    }
}
