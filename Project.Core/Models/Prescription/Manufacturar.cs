using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class Manufacturar
    {
        public string CompanyID { get; set; }
        public string ManufacturerID { get; set; }
        public string ManufacturarName { get; set; }

        public static Manufacturar ConvertToModel(DataRow row)
        {
            var model = new Manufacturar();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.ManufacturerID = Convert.ToString(row["ManufacturerID"]);
            model.ManufacturarName = row.Table.Columns.Contains("ManufacturarName") ? Convert.ToString(row["ManufacturarName"]) : string.Empty;
            return model;
        }
    }
}
