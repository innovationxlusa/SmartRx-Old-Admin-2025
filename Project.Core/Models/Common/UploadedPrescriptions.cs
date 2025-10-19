using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Common
{
    public class UploadedPrescriptions
    {
        public string UserID { get; set; }
        public string PrescriptionID { get; set; }
        public string FilePath { get; set; }
        public bool IsUpdate { get; set; }

        public static UploadedPrescriptions ConvertToModel(DataRow row)
        {
            var model = new UploadedPrescriptions();
            model.UserID = Convert.ToString(row["UserID"]);
            model.PrescriptionID = Convert.ToString(row["PrescriptionID"]);
            model.FilePath = string.IsNullOrEmpty(Convert.ToString(row["FilePath"]))? Convert.ToString(row["FilePath"]) : Convert.ToString(row["FilePath"]).Replace(@"\", "-");
            model.IsUpdate = row.Table.Columns.Contains("IsUpdate") ? Convert.ToBoolean(row["IsUpdate"]) : false;
            return model;
        }
    }
}
