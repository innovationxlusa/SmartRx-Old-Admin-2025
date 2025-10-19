using System;
using System.Collections.Generic;
using System.Data;
namespace Project.Core.Models.Security
{
    public sealed class Module
    {
        public Module()
        {
            SubModules = new HashSet<SubModule>();
        }

        public string ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string NextScreenCode { get; set; }
        public string IconName { get; set; }
        public DateTime SetDate { get; set; }
        public string UserName { get; set; }

        public ICollection<SubModule> SubModules { get; set; }

        public static Module ConvertToModule(DataRow row)
        {
            return new Module
            {
                ModuleId = Convert.ToString(row["ModuleId"]),
                ModuleName = Convert.ToString(row["ModuleName"]),
                NextScreenCode = row.Table.Columns.Contains("NextScreenCode") ? Convert.ToString(row["NextScreenCode"]) : string.Empty,
                IconName = row.Table.Columns.Contains("IconName") ? Convert.ToString(row["IconName"]) : string.Empty
            };
        }
    }
}
