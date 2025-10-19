using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class PrescriptionList
    {
        public string CompanyID { get; set; }
        public string UserID { get; set; }
        public string PrescriptionID { get; set; }
        public string FilePath { get; set; }
        public string UploadDate { get; set; }
        public bool IsLocked { get; set; }
        public string LockDate { get; set; }
        public string LockedBy { get; set; }
        public string LockedByName { get; set; }
        public bool IsCompleted { get; set; }
        public string EntryUserID { get; set; }
        public string EntryUserName { get; set; }
        public string EntryDate { get; set; }
        public bool IsApproved { get; set; }
        public string ApproverID { get; set; }
        public string ApproverName { get; set; }
        public string ApprovalDate { get; set; }

        public static PrescriptionList ConvertToModel(DataRow row)
        {
            var model = new PrescriptionList();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.UserID = Convert.ToString(row["UserID"]);
            model.PrescriptionID = Convert.ToString(row["PrescriptionID"]);
            model.FilePath = Convert.ToString(row["FilePath"]);
            model.UploadDate = string.IsNullOrEmpty(Convert.ToString(row["UploadDate"])) ? Convert.ToString(row["UploadDate"]) : Convert.ToString(row["UploadDate"]).Substring(0, 11);
            model.IsLocked = Convert.ToBoolean(row["IsLocked"]);
            model.LockedBy = row.Table.Columns.Contains("LockedBy") ? Convert.ToString(row["LockedBy"]) : string.Empty;
            model.LockDate = string.IsNullOrEmpty(Convert.ToString(row["LockDate"])) ? Convert.ToString(row["LockDate"]) : Convert.ToString(row["LockDate"]).Substring(0, 11);
            model.LockedByName = row.Table.Columns.Contains("LockedByName") ? Convert.ToString(row["LockedByName"]) : string.Empty;
            model.IsCompleted = Convert.ToBoolean(row["IsCompleted"]);
            model.EntryUserID = Convert.ToString(row["EntryUserID"]);
            model.EntryUserName = row.Table.Columns.Contains("EntryUserName") ? Convert.ToString(row["EntryUserName"]) : string.Empty;
            model.EntryDate = string.IsNullOrEmpty(Convert.ToString(row["EntryDate"])) ? Convert.ToString(row["EntryDate"]) : Convert.ToString(row["EntryDate"]).Substring(0,11);
            model.IsApproved = Convert.ToBoolean(row["IsApproved"]);
            model.ApproverID = Convert.ToString(row["ApproverID"]);
            model.ApproverName = row.Table.Columns.Contains("ApproverName") ? Convert.ToString(row["ApproverName"]) : string.Empty;
            model.ApprovalDate = string.IsNullOrEmpty(Convert.ToString(row["ApprovalDate"])) ? Convert.ToString(row["ApprovalDate"]) : Convert.ToString(row["ApprovalDate"]).Substring(0, 11);
            return model;
        }
    }
}
