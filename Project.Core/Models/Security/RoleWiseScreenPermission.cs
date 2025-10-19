using System;
using System.Data;

namespace Project.Core.Models.Security
{
    public class RoleWiseScreenPermission
    {
        public string ScreenCode { get; set; }
        public string ScreenName { get; set; }
        public Nullable<int> Ordinal { get; set; }
        public string Url { get; set; }
        public string AccessRight { get; set; }
        public string ModueId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleIconName { get; set; }
        public string SubmoduleId { get; set; }
        public string SubmoduleName { get; set; }
        public string SubmoduleIconName { get; set; }
        public string SectionId { get; set; }
        public string SectionName { get; set; }
        public string SectionIconName { get; set; }
        public string AreaName { get; set; }
        public bool IsSelfServiceScreen { get; set; }

        public static RoleWiseScreenPermission ConvertToRoleWiseScreenPermission(DataRow row)
        {
            return new RoleWiseScreenPermission
            {
                ScreenCode = row.Table.Columns.Contains("ScreenCode") ? Convert.ToString(row["ScreenCode"]) : string.Empty,
                ScreenName = row.Table.Columns.Contains("ScreenName") ? Convert.ToString(row["ScreenName"]) : string.Empty,
                SubmoduleId = row.Table.Columns.Contains("SubModuleId") ? Convert.ToString(row["SubModuleId"]) : string.Empty,
                SubmoduleName = row.Table.Columns.Contains("SubModuleName") ? Convert.ToString(row["SubModuleName"]) : string.Empty,
                Url = row.Table.Columns.Contains("URL") ? Convert.ToString(row["URL"]) : string.Empty,
                AreaName = row.Table.Columns.Contains("AreaName") ? Convert.ToString(row["AreaName"]) : string.Empty,
                ModueId = row.Table.Columns.Contains("ModuleId") ? Convert.ToString(row["ModuleId"]) : string.Empty,
                ModuleName = row.Table.Columns.Contains("ModuleName") ? Convert.ToString(row["ModuleName"]) : string.Empty,
                AccessRight = row.Table.Columns.Contains("AccessRight") ? Convert.ToString(row["AccessRight"]) : string.Empty,
                SectionId = row.Table.Columns.Contains("SectionId") ? row["SectionId"] != DBNull.Value ? Convert.ToString(row["SectionId"]) : string.Empty : string.Empty,
                SectionName = row.Table.Columns.Contains("SectionName") ? row["SectionName"] != DBNull.Value ? Convert.ToString(row["SectionName"]) : string.Empty : string.Empty,
                ModuleIconName = row.Table.Columns.Contains("ModuleIconName") ? row["ModuleIconName"].ToString() : string.Empty,
                SectionIconName = row.Table.Columns.Contains("SectionIconName") ? row["SectionIconName"].ToString() : string.Empty,
                SubmoduleIconName = row.Table.Columns.Contains("SubmoduleIconName") ? row["SubmoduleIconName"].ToString() : string.Empty,
                IsSelfServiceScreen = row.Table.Columns.Contains("IsSelfServiceScreen") && Convert.ToBoolean(row["IsSelfServiceScreen"])
            };
        }


        public static ScreenPermission ConvertToScreenPermission(DataRow row)
        {
            var permission = new ScreenPermission();
            permission.ScreenCode = Convert.ToString(row["ScreenCode"]);
            permission.CanAdd = row["AccessRight"].ToString().Substring(0, 1) == "1";
            permission.CanView = row["AccessRight"].ToString().Substring(1, 1) == "1";
            permission.CanModify = row["AccessRight"].ToString().Substring(2, 1) == "1";
            permission.CanDelete = row["AccessRight"].ToString().Substring(3, 1) == "1";
            return permission;

        }




    }
}
