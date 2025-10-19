using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class MedicineCategory
    {
        public string CompanyID { get; set; }
        public string CategoryID { get; set; }
        public string CategoryName { get; set; }

        public static MedicineCategory ConvertToModel(DataRow row)
        {
            var model = new MedicineCategory();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.CategoryID = Convert.ToString(row["CategoryID"]);
            model.CategoryName = row.Table.Columns.Contains("CategoryName") ? Convert.ToString(row["CategoryName"]) : string.Empty;
            return model;
        }
    }
}
