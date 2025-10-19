using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class Generic
    {
        public string CompanyID { get; set; }
        public string GenericID { get; set; }
        public string GenericName { get; set; }

        public static Generic ConvertToModel(DataRow row)
        {
            var model = new Generic();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.GenericID = Convert.ToString(row["GenericID"]);
            model.GenericName = row.Table.Columns.Contains("GenericName") ? Convert.ToString(row["GenericName"]) : string.Empty;
            return model;
        }
    }
}
