using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class SmartRX
    {
        public string CompanyID { get; set; }
        public string UserID { get; set; }
        public string PrescriptionID { get; set; }
        public string PrescriptionDate { get; set; }
        public string ChemberName { get; set; }
        public string ContactNo { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Area { get; set; }
        public string District { get; set; }
        public string PostalCode { get; set; }
        public string VisitingHours { get; set; }
        public string ChemberRemarks { get; set; }
        public string DoctorName { get; set; }
        public string DoctorSpecialization { get; set; }
        public string DoctorDepartment { get; set; }
        public string DoctorDesignation { get; set; }
        public string BMDCRegistrationNo { get; set; }
        public string DoctorRemarks { get; set; }
        public string PatientName { get; set; }
        public string Age { get; set; }
        public string Gender { get; set; }
        public string BloodGroup { get; set; }
        public string PatientAddress { get; set; }
        public string PatientContactNo { get; set; }
        public string PatientWeight { get; set; }
        public string PatientBloodPressure { get; set; }
        public string ChiefComplaint { get; set; }
        public string PresentIllness { get; set; }
        public string PastIllness { get; set; }
        public string MedicineHistory { get; set; }
        public string PastInvestigationRecord { get; set; }
        public string PatientHistoryRemarks { get; set; }
        public string Restrictions { get; set; }
        public string DiscountMedicine { get; set; }
        public string DiscountLab { get; set; }
        public string GeneralExamination { get; set; }
        public string SystemicExamination { get; set; }
        public string Diagonosis { get; set; }
        public string DiagonosisRemarks { get; set; }
        public string Advice { get; set; }
        public string NextAppointmentDate { get; set; }
        public string NextAppointmentTime { get; set; }
        public string ReferredConsultentName { get; set; }
        public string ReferredConsultentSpecialization { get; set; }
        public string ReferredConsultentChember { get; set; }
        public string ReferredConsultentNotes { get; set; }
        public string Remarks { get; set; }
        public string ApprovalDate { get; set; }
        public string ApproverRemarks { get; set; }
        public bool IsApproved { get; set; }
        public bool IsRejected { get; set; }
        public bool IsRecommended { get; set; }
        public string RecommenderID { get; set; }
        public string RecommendationDate { get; set; }
        public string RecommendationRemarks { get; set; }
        public string ProductName { get; set; }
        public string TestName { get; set; }
        public string EntryDate { get; set; }
        public string FilePath { get; set; }
        public string ChemberCoordination { get; set; }
        public string DoctorCoordination { get; set; }
        public string PatientCoordination { get; set; }
        public string PatientHistoryCoordination { get; set; }
        public string DiagonosisCoordination { get; set; }
        public string MedicineCoordination { get; set; }
        public string LabInvestigationCoordination { get; set; }
        public string OthersCoordination { get; set; }
        public string ReferralCoordination { get; set; }
        public string DepartmentID { get; set; }
        public string SectionID { get; set; }
        public string SpecialNotes { get; set; }
        public string RecommendedTestCenterID { get; set; }

        public static SmartRX ConvertToModel(DataRow row)
        {
            var model = new SmartRX();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.UserID = Convert.ToString(row["UserID"]);
            model.PrescriptionID = Convert.ToString(row["PrescriptionID"]);
            model.ChemberName = Convert.ToString(row["ChemberName"]);
            model.ContactNo = Convert.ToString(row["ContactNo"]);
            model.Address1 = Convert.ToString(row["Address1"]);
            model.Address2 = Convert.ToString(row["Address2"]);
            model.Area = Convert.ToString(row["Area"]);
            model.District = Convert.ToString(row["District"]);
            model.PostalCode = Convert.ToString(row["PostalCode"]);
            model.VisitingHours = Convert.ToString(row["VisitingHours"]);
            model.ChemberRemarks = Convert.ToString(row["ChemberRemarks"]);
            model.DoctorName = Convert.ToString(row["DoctorName"]);
            model.DoctorSpecialization = Convert.ToString(row["DoctorSpecialization"]);
            model.DoctorDepartment = Convert.ToString(row["DoctorDepartment"]);
            model.DoctorDesignation = Convert.ToString(row["DoctorDesignation"]);
            model.BMDCRegistrationNo = Convert.ToString(row["BMDCRegistrationNo"]);
            model.DoctorRemarks = Convert.ToString(row["DoctorRemarks"]);
            model.PatientName = Convert.ToString(row["PatientName"]);
            model.Age = Convert.ToString(row["Age"]);
            model.Gender = Convert.ToString(row["Gender"]);
            model.BloodGroup = Convert.ToString(row["BloodGroup"]);
            model.PatientAddress = Convert.ToString(row["PatientAddress"]);
            model.PatientContactNo = Convert.ToString(row["PatientContactNo"]);
            model.PatientWeight = Convert.ToString(row["PatientWeight"]);
            model.PatientBloodPressure = Convert.ToString(row["PatientBloodPressure"]);
            model.ChiefComplaint = Convert.ToString(row["ChiefComplaint"]);
            model.PresentIllness = Convert.ToString(row["PresentIllness"]);
            model.PastIllness = Convert.ToString(row["PastIllness"]);
            model.MedicineHistory = Convert.ToString(row["MedicineHistory"]);
            model.PastInvestigationRecord = Convert.ToString(row["PastInvestigationRecord"]);
            model.PatientHistoryRemarks = Convert.ToString(row["PatientHistoryRemarks"]);
            model.PrescriptionDate = string.IsNullOrEmpty(Convert.ToString(row["PrescriptionDate"])) ? Convert.ToString(row["PrescriptionDate"]) : Convert.ToString(row["PrescriptionDate"]).Substring(0, 11);
            model.DiscountMedicine = Convert.ToString(row["DiscountMedicine"]);
            model.DiscountLab = Convert.ToString(row["DiscountLab"]);
            model.GeneralExamination = Convert.ToString(row["GeneralExamination"]);
            model.SystemicExamination = Convert.ToString(row["SystemicExamination"]);
            model.Diagonosis = Convert.ToString(row["Diagonosis"]);
            model.DiagonosisRemarks = Convert.ToString(row["DiagonosisRemarks"]);
            model.PastInvestigationRecord = Convert.ToString(row["PastInvestigationRecord"]);
            model.Advice = Convert.ToString(row["Advice"]);
            model.Restrictions = Convert.ToString(row["Restrictions"]);
            model.NextAppointmentDate = string.IsNullOrEmpty(Convert.ToString(row["NextAppointmentDate"])) ? Convert.ToString(row["NextAppointmentDate"]) : Convert.ToString(row["NextAppointmentDate"]).Substring(0, 11);
            if (!string.IsNullOrEmpty(Convert.ToString(row["NextAppointmentTime"])))
            {
                model.NextAppointmentTime = Convert.ToDateTime(row["NextAppointmentTime"]).ToString("hh:mm tt ");
            }
            model.EntryDate = string.IsNullOrEmpty(Convert.ToString(row["EntryDate"])) ? Convert.ToString(row["EntryDate"]) : Convert.ToString(row["EntryDate"]).Substring(0, 11);
            model.ReferredConsultentName = Convert.ToString(row["ReferredConsultentName"]);
            model.ReferredConsultentSpecialization = Convert.ToString(row["ReferredConsultentSpecialization"]);
            model.ReferredConsultentChember = Convert.ToString(row["ReferredConsultentChember"]);
            model.ReferredConsultentNotes = Convert.ToString(row["ReferredConsultentNotes"]);
            model.Remarks = Convert.ToString(row["Remarks"]);
            model.FilePath = Convert.ToString(row["FilePath"]);
            model.ChemberCoordination = row.Table.Columns.Contains("ChemberCoordination") ? Convert.ToString(row["ChemberCoordination"]) : string.Empty;
            model.DoctorCoordination = row.Table.Columns.Contains("DoctorCoordination") ? Convert.ToString(row["DoctorCoordination"]) : string.Empty;
            model.PatientCoordination = row.Table.Columns.Contains("PatientCoordination") ? Convert.ToString(row["PatientCoordination"]) : string.Empty;
            model.PatientHistoryCoordination = row.Table.Columns.Contains("PatientHistoryCoordination") ? Convert.ToString(row["PatientHistoryCoordination"]) : string.Empty;
            model.DiagonosisCoordination = row.Table.Columns.Contains("DiagonosisCoordination") ? Convert.ToString(row["DiagonosisCoordination"]) : string.Empty;
            model.MedicineCoordination = row.Table.Columns.Contains("MedicineCoordination") ? Convert.ToString(row["MedicineCoordination"]) : string.Empty;
            model.LabInvestigationCoordination = row.Table.Columns.Contains("LabInvestigationCoordination") ? Convert.ToString(row["LabInvestigationCoordination"]) : string.Empty;
            model.OthersCoordination = row.Table.Columns.Contains("OthersCoordination") ? Convert.ToString(row["OthersCoordination"]) : string.Empty;
            model.ReferralCoordination = row.Table.Columns.Contains("ReferralCoordination") ? Convert.ToString(row["ReferralCoordination"]) : string.Empty;
            model.DepartmentID = row.Table.Columns.Contains("DepartmentID") ? Convert.ToString(row["DepartmentID"]) : string.Empty;
            model.SectionID = row.Table.Columns.Contains("SectionID") ? Convert.ToString(row["SectionID"]) : string.Empty;
            model.IsApproved = row.Table.Columns.Contains("IsApproved") ? Convert.ToBoolean(row["IsApproved"]) : false;
            model.IsRejected = row.Table.Columns.Contains("IsRejected") ? Convert.ToBoolean(row["IsRejected"]) : false;
            model.ApproverRemarks = row.Table.Columns.Contains("ApproverRemarks") ? Convert.ToString(row["ApproverRemarks"]) : string.Empty;
            model.IsRecommended = row.Table.Columns.Contains("IsRecommended") ? Convert.ToBoolean(row["IsRecommended"]) : false;
            model.RecommendationRemarks = row.Table.Columns.Contains("RecommendationRemarks") ? Convert.ToString(row["RecommendationRemarks"]) : string.Empty;
            model.SpecialNotes = row.Table.Columns.Contains("SpecialNotes") ? Convert.ToString(row["SpecialNotes"]) : string.Empty;
            model.RecommendedTestCenterID = row.Table.Columns.Contains("RecommendedTestCenterID") ? Convert.ToString(row["RecommendedTestCenterID"]) : string.Empty;
            return model;
        }

        public static SmartRX ConvertToAdvice(DataRow row)
        {
            var model = new SmartRX();
            model.Advice = Convert.ToString(row["Advice"]);
            return model;
        }

        public static SmartRX ConvertToMedicine(DataRow row)
        {
            var model = new SmartRX();
            model.ProductName = Convert.ToString(row["ProductName"]);
            return model;
        }

        public static SmartRX ConvertToLabInvestigation(DataRow row)
        {
            var model = new SmartRX();
            model.ProductName = Convert.ToString(row["TestName"]);
            return model;
        }

        public static SmartRX ConvertToChember(DataRow row)
        {
            var model = new SmartRX();
            model.ProductName = Convert.ToString(row["Name"]);
            return model;
        }

        public static SmartRX ConvertToDoctors(DataRow row)
        {
            var model = new SmartRX();
            model.ProductName = Convert.ToString(row["Name"]);
            return model;
        }
    }
}
