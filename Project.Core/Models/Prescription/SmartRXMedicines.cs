using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class SmartRXMedicines
    {
        public string CompanyID { get; set; }
        public string UserID { get; set; }
        public string PrescriptionID { get; set; }
        public int SerialNo { get; set; }
        public string MedicinName { get; set; }
        public string MedicinID { get; set; }
        public string Quantity { get; set; }
        public string Frequency { get; set; }
        public string Dose { get; set; }
        public string Duration { get; set; }
        public string Notes { get; set; }
        public int DoseNumber { get; set; }
        public int DurationInDays { get; set; }
        public string DoseType { get; set; }

        public static SmartRXMedicines ConvertToModel(DataRow row)
        {
            var model = new SmartRXMedicines();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.UserID = Convert.ToString(row["UserID"]);
            model.PrescriptionID = Convert.ToString(row["PrescriptionID"]);
            model.MedicinName = Convert.ToString(row["MedicinName"]);
            model.MedicinID = row.Table.Columns.Contains("ProductID") ? Convert.ToString(row["ProductID"]) : string.Empty;
            model.Quantity = Convert.ToString(row["Quantity"]);
            model.Frequency = Convert.ToString(row["Frequency"]);
            model.Dose = Convert.ToString(row["Dose"]);
            model.Duration = Convert.ToString(row["Duration"]);
            model.Notes = Convert.ToString(row["Notes"]);
            model.DoseNumber = row.Table.Columns.Contains("DoseNumber") ? Convert.ToInt32(row["DoseNumber"]) : 0;
            model.DoseType = row.Table.Columns.Contains("DoseType") ? Convert.ToString(row["DoseType"]) : string.Empty;
            model.DurationInDays = row.Table.Columns.Contains("DurationInDays") ? Convert.ToInt32(row["DurationInDays"]) : 0;
            return model;
        }
    }
}
