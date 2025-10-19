using System;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Project.Core.Models.Security
{
    public class SecurityPolicy
    {
        public int SecurityPolicyId { get; set; }

        [Required]
        public string CompanyID { get; set; }
        public int MaximumWrongLoginTry { get; set; }
        public int MinimumPasswordLength { get; set; }
        public int PasswordAttemptWindow { get; set; }        
        public int UserOnlineTimeWindow { get; set; }
        public bool IsAlphaNumericPasswordRequired { get; set; }
        public bool IsPasswordSaltRequired { get; set; }
        public bool IspasswordStrengthRequired { get; set; }        
        public bool IsUniqueEmailRequired { get; set; }
        public bool IsEmployeeIdRequired { get; set; }

        public static SecurityPolicy ConvertToModel(DataRow row)
        {
            var model = new SecurityPolicy();
            model.SecurityPolicyId = Convert.ToInt32(row["SecurityPolicyID"]);
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.MaximumWrongLoginTry = Convert.ToInt32(row["MaximumWrongLoginTry"]);
            model.MinimumPasswordLength = Convert.ToInt32(row["MinimumPasswordLength"]);
            model.PasswordAttemptWindow = Convert.ToInt32(row["PasswordAttemptWindow"]);
            model.UserOnlineTimeWindow = Convert.ToInt32(row["UserOnlineTimeWindow"]);
            model.IsAlphaNumericPasswordRequired = Convert.ToBoolean(row["IsAlphaNumericPasswordRequired"]);
            model.IsPasswordSaltRequired = Convert.ToBoolean(row["IsPasswordSaltRequired"]);
            model.IspasswordStrengthRequired = Convert.ToBoolean(row["IspasswordStrengthRequired"]);
            model.IsUniqueEmailRequired = Convert.ToBoolean(row["IsUniqueEmailRequired"]);
            model.IsEmployeeIdRequired = Convert.ToBoolean(row["IsEmployeeIdRequired"]);
            return model;
        }

    }
}
