using System;
using System.Collections.Generic;
using System.Data;

namespace Project.Core.Models.Security
{
    public class Screen
    {

        public string ScreenCode { get; set; }
        public string ScreenName { get; set; }
        public string SubModuleId { get; set; }
        public int Scope { get; set; }
        public string URL { get; set; }
        public string ParentScreenCode { get; set; }
        public string Description { get; set; }
        public bool IsRequiredForApproval { get; set; }
        public bool IsFinancialScreen { get; set; }
        public bool IsSelfServiceScreen { get; set; }
        public string Manager { get; set; }
        public DateTime SetDate { get; set; }
        public string UserName { get; set; }

        public bool Create { get; set; }
        public bool Read { get; set; }
        public bool Update { get; set; }
        public bool Delete { get; set; }
        
        public decimal MinimumAmount { get; set; }
        public decimal MaximumAmount { get; set; }
        public int NoOfApprover { get; set; }

        
        public virtual IEnumerable<ApplicationClientWiseScreen> ApplicationClientWiseScreens { get; set; }
        public virtual SubModule SubModule { get; set; }

        public static Screen ConvertToScreen(DataRow row)
        {
            return new Screen
            {
                ScreenCode = Convert.ToString(row["ScreenCode"]),
                ScreenName = Convert.ToString(row["ScreenName"]),
                SubModuleId = Convert.ToString(row["SubModuleId"]),
                URL = row.Table.Columns.Contains("URL") ? Convert.ToString(row["URL"]) : string.Empty,                
                //Scope = row.Table.Columns.Contains("Scope") ? Convert.ToInt32(row["Scope"]) : 0,
                ParentScreenCode = row.Table.Columns.Contains("ParentScreenCode") ? Convert.ToString(row["ParentScreenCode"]) : string.Empty,
               // Description = row.Table.Columns.Contains("Description") ? Convert.ToString(row["Description"]) : string.Empty,
                IsRequiredForApproval = row.Table.Columns.Contains("IsRequiredForApproval") && Convert.ToBoolean(row["IsRequiredForApproval"]),
                IsFinancialScreen = row.Table.Columns.Contains("IsFinancialScreen") && Convert.ToBoolean(row["IsFinancialScreen"]),
                IsSelfServiceScreen = row.Table.Columns.Contains("IsSelfServiceScreen") && Convert.ToBoolean(row["IsSelfServiceScreen"]),
              //  Manager = row.Table.Columns.Contains("Manager") ? Convert.ToString(row["Manager"]) : string.Empty,

                Create = row.Table.Columns.Contains("Create") && Convert.ToBoolean(Convert.ToInt32(row["Create"])),
                Read = row.Table.Columns.Contains("Read") && Convert.ToBoolean(Convert.ToInt32(row["Read"])),
                Update = row.Table.Columns.Contains("Update") && Convert.ToBoolean(Convert.ToInt32(row["Update"])),
                Delete = row.Table.Columns.Contains("Delete") && Convert.ToBoolean(Convert.ToInt32(row["Delete"])),

                MinimumAmount = row.Table.Columns.Contains("MinimumAmount") ? Convert.ToDecimal(row["MinimumAmount"]) : 0,
                MaximumAmount = row.Table.Columns.Contains("MaximumAmount") ? Convert.ToDecimal(row["MaximumAmount"]) : 0,
                NoOfApprover = row.Table.Columns.Contains("NoOfApprover") ? Convert.ToInt32(row["NoOfApprover"]) : 0 
            };
        }
    }
}
