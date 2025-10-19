using System;
using System.Data;

namespace Utility.Models
{
    public class AccessRight
    {
        public string ScreenCode { get; set; }

        public bool CanView { get; set; }

        public bool CanAdd { get; set; }

        public bool CanModify { get; set; }

        public bool CanDelete { get; set; }

        public override string ToString()
        {
            string access = CanView ? "1" : "0";
            access += CanAdd ? "1" : "0";
            access += CanModify ? "1" : "0";
            access += CanDelete ? "1" : "0";

            return access;
        }

        public static AccessRight ConvertToAccessRight(DataRow row)
        {
            var permission = new AccessRight();
            permission.ScreenCode = Convert.ToString(row["ScreenCode"]);
            permission.CanAdd = row["AccessRight"].ToString().Substring(0, 1) == "1";
            permission.CanView = row["AccessRight"].ToString().Substring(1, 1) == "1";
            permission.CanModify = row["AccessRight"].ToString().Substring(2, 1) == "1";
            permission.CanDelete = row["AccessRight"].ToString().Substring(3, 1) == "1";
            return permission;

        }
    }
}
