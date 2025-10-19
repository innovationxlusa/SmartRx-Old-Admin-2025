using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace Project.Core.Models.Security
{
    public class UserRole
    {
        public int RoleId { get; set; }
        public string CompanyID { get; set; }
        public string RoleName { get; set; }
        public string RoleDescription { get; set; }
        public bool IsSelfService { get; set; }
        public DateTime SetDate { get; set; }
        public string UserName { get; set; }
        public virtual IEnumerable<RoleWiseScreenPermission> RoleWiseScreenPermissions { get; set; }



        public static UserRole ConvertToUserRole(DataRow row)
        {
            return new UserRole
            {
                RoleId = Convert.ToInt32(row["RoleID"]),
                CompanyID = Convert.ToString(row["CompanyID"]),
                RoleName = Convert.ToString(row["RoleName"]),
                RoleDescription = Convert.ToString(row["RoleDescription"]),
                IsSelfService = Convert.ToBoolean(row["IsSelfService"])
            };
        }
    }
}
