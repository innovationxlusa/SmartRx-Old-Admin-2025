using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class FileManagement
    {
        public string CompanyID { get; set; }
        public string PrescriptionID { get; set; }
        public string FilePath { get; set; }
        public string PrescriptionDate { get; set; }
        public string Chember { get; set; }
        public string EntryDate { get; set; }
        public string ApprovalDate { get; set; }

        public static FileManagement ConvertToModel(DataRow row)
        {
            var model = new FileManagement();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.PrescriptionID = Convert.ToString(row["PrescriptionID"]);
            model.FilePath = Convert.ToString(row["FilePath"]);
            model.Chember = Convert.ToString(row["Chember"]);
            model.PrescriptionDate = string.IsNullOrEmpty(Convert.ToString(row["PrescriptionDate"])) ? Convert.ToString(row["PrescriptionDate"]) : Convert.ToString(row["PrescriptionDate"]).Substring(0, 11);
            model.EntryDate = string.IsNullOrEmpty(Convert.ToString(row["EntryDate"])) ? Convert.ToString(row["EntryDate"]) : Convert.ToString(row["EntryDate"]).Substring(0, 11);
            model.ApprovalDate = string.IsNullOrEmpty(Convert.ToString(row["ApprovalDate"])) ? Convert.ToString(row["ApprovalDate"]) : Convert.ToString(row["ApprovalDate"]).Substring(0, 11);

            return model;
        }
    }
}
