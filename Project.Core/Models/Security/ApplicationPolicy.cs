
using System;
using System.Data;
namespace Project.Core.Models.Security
{
    public class ApplicationPolicy
    {
        public string ClientID { get; set; }
        public bool IsCreateClientAdmin { get; set; }
        public bool IsCreateCompany { get; set; }
        public bool IsEmployeeIDMendatory { get; set; }
        public bool IsUseHRSecurityModule { get; set; }
        public bool UseEmailAsUserName { get; set; }
        public string ResetPassword { get; set; }

        public static ApplicationPolicy ConvertToModel(DataRow row)
        {
            var model = new ApplicationPolicy();
            model.ClientID = Convert.ToString(row["ClientID"]);
            model.IsCreateClientAdmin = Convert.ToBoolean(row["IsCreateClientAdmin"]);
            model.IsCreateCompany = Convert.ToBoolean(row["IsCreateCompany"]);
            model.IsEmployeeIDMendatory = Convert.ToBoolean(row["IsEmployeeIDMendatory"]);
            model.IsUseHRSecurityModule = Convert.ToBoolean(row["IsUseHRSecurityModule"]);
            model.UseEmailAsUserName = Convert.ToBoolean(row["UseEmailAsUserName"]);
            model.ResetPassword = Convert.ToString(row["ResetPassword"]);
            return model;
        }
     
    }
}
