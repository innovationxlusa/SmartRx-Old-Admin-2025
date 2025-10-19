using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class SmartRXLab
    {
        public string CompanyID { get; set; }
        public string UserID { get; set; }
        public string PrescriptionID { get; set; }
        public string Investigation { get; set; }
        public string InvestigationID { get; set; }
        public string Instruction { get; set; }
        public string Notes { get; set; }
        public string TestID { get; set; }

        public static SmartRXLab ConvertToModel(DataRow row)
        {
            var model = new SmartRXLab();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.UserID = Convert.ToString(row["UserID"]);
            model.PrescriptionID = Convert.ToString(row["PrescriptionID"]);
            model.Investigation = Convert.ToString(row["Investigation"]);
            model.InvestigationID = row.Table.Columns.Contains("InvestigationID") ? Convert.ToString(row["InvestigationID"]) : string.Empty;
            model.Instruction = Convert.ToString(row["Instruction"]);
            model.Notes = Convert.ToString(row["Notes"]);
            model.TestID = row.Table.Columns.Contains("TestID") ? Convert.ToString(row["TestID"]) : string.Empty;
            return model;
        }
    }
}
