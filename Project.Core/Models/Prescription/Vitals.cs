using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class Vitals
    {
        public string CompanyID { get; set; }
        public string VitalID { get; set; }
        public string VitalName { get; set; }
        public string MinValue { get; set; }
        public string MaxValue { get; set; }
        public string MeasurementUnit { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }
        public string UserID { get; set; }
        public string PrescriptionID { get; set; }
        public string Reading { get; set; }

        public static Vitals ConvertToModel(DataRow row)
        {
            var model = new Vitals();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.VitalID = row.Table.Columns.Contains("VitalID") ? Convert.ToString(row["VitalID"]) : string.Empty;
            model.VitalName = row.Table.Columns.Contains("VitalName") ? Convert.ToString(row["VitalName"]) : string.Empty;
            model.MinValue = row.Table.Columns.Contains("MinValue") ? Convert.ToString(row["MinValue"]) : string.Empty;
            model.MaxValue = row.Table.Columns.Contains("MaxValue") ? Convert.ToString(row["MaxValue"]) : string.Empty;
            model.MeasurementUnit = row.Table.Columns.Contains("MeasurementUnit") ? Convert.ToString(row["MeasurementUnit"]) : string.Empty;
            model.IsActive = row.Table.Columns.Contains("IsActive") ? string.IsNullOrEmpty(Convert.ToString(row["IsActive"])) ? false : Convert.ToBoolean(row["IsActive"]): false;
            model.Remarks = row.Table.Columns.Contains("Remarks") ? Convert.ToString(row["Remarks"]) : string.Empty;
            model.Reading = row.Table.Columns.Contains("Reading") ? Convert.ToString(row["Reading"]) : string.Empty;
            return model;
        }
    }
}
