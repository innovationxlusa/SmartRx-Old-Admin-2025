
using System;
using System.Data;
namespace Project.Core.Models.Security
{
    public class User
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string UserFullName { get; set; }
        public string Password { get; set; }
        public string OldPassword { get; set; }
        public string AccessLevel { get; set; }
        public string ConfirmPassword { get; set; }
        public string Email { get; set; }
        public string RoleID { get; set; }
        public string RoleName { get; set; }
        public bool ChangePassword { get; set; }
        public bool IsActive { get; set; }
        public bool IsLockedOut { get; set; }
        public virtual UserRole UserRole { get; set; }
        public virtual ClientCompany ClientCompany { get; set; }

        public static User ConvertToUser(DataRow row, UserRole userRole)
        {
            return new User
            {
                UserId = Convert.ToString(row["UserId"]),
                AccessLevel = Convert.ToString(row["AccessLevel"]),
                UserName = Convert.ToString(row["UserName"]),
                UserFullName = Convert.ToString(row["UserFullName"]),
                RoleID = Convert.ToString(row["RoleId"]),
                Email = row.Table.Columns.Contains("Email") ? Convert.ToString(row["Email"]) : "",
                RoleName = row.Table.Columns.Contains("RoleName") ? Convert.ToString(row["RoleName"]) : "",
                EmployeeID = row.Table.Columns.Contains("EmployeeID") ? Convert.ToString(row["EmployeeID"]) : "",
                Password = Convert.ToString(row["Password"]),
                IsActive = Convert.ToBoolean(row["IsActive"]),
                IsLockedOut = Convert.ToBoolean(row["IsLockedOut"]),
                ChangePassword = row.Table.Columns.Contains("ChangePassword") ? Convert.ToBoolean(row["ChangePassword"]) : false,
                UserRole = userRole
            };
        }
    }
}
