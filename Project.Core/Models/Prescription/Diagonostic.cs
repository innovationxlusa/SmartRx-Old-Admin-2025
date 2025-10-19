using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class Diagonostic
    {
        public string CompanyID { get; set; }
        public string TestID { get; set; }
        public string TestName { get; set; }
        public string CategoryID { get; set; }
        public string CategoryName { get; set; }
        public string Remarks { get; set; }
        public string CenterID { get; set; }
        public string CenterName { get; set; }

        public static Diagonostic ConvertToModel(DataRow row)
        {
            var model = new Diagonostic();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.TestID = Convert.ToString(row["TestID"]);
            model.TestName = Convert.ToString(row["TestName"]);
            model.CategoryID = Convert.ToString(row["CategoryID"]);
            model.CategoryName = row.Table.Columns.Contains("CategoryName") ? Convert.ToString(row["CategoryName"]) : string.Empty;
            model.Remarks = Convert.ToString(row["Remarks"]);
            return model;
        }

        public static Diagonostic ConvertToTestCenter(DataRow row)
        {
            var model = new Diagonostic();
            model.CenterID = Convert.ToString(row["CenterID"]);
            model.CenterName = Convert.ToString(row["CenterName"]);
            return model;
        }
    }
}
