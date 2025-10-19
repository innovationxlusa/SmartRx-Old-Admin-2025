using System;
using System.Collections.Generic;
using System.Data;

namespace Project.Core.Models.Security
{
    public class SubModule
    {      
        public string SubModuleId { get; set; }
        public string ModuleId { get; set; }
        public string Name { get; set; }
        public string NextScreenCode { get; set; }
        public DateTime SetDate { get; set; }
        public string UserName { get; set; }

        public virtual Module Module { get; set; }
        public virtual IEnumerable<Screen> Screens { get; set; }

        public static SubModule ConvertToSubModule(DataRow row)
        {
            return new SubModule
            {
                SubModuleId = Convert.ToString(row["SubModuleId"]),
                ModuleId = Convert.ToString(row["ModuleId"]),
                Name = Convert.ToString(row["SubModuleName"]),
                NextScreenCode = row.Table.Columns.Contains("NextScreenCode") ? Convert.ToString(row["NextScreenCode"]) : string.Empty
            };
        }
    }
}

