using Project.Core.Data.Prescription.Interfaces;
using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.Data.Prescription.Repositories
{
    public class SmartRXRepository: DataCommon, ISmartRXRepository
    {
        public SmartRXRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int CreateMasterEntry(SmartRX model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO [Prescription].[PrescriptionMaster] (CompanyID,UserID,PrescriptionID,FilePath,ChemberName,ContactNo,Address1,Address2,Area,District,PostalCode,VisitingHours,ChemberRemarks,DoctorName,DoctorSpecialization,DoctorDepartment,DoctorDesignation,BMDCRegistrationNo,DoctorRemarks,PatientName,Age,Gender,BloodGroup,PatientAddress,PatientContactNo,PrescriptionDate,PatientWeight,PatientBloodPressure,ChiefComplaint,PresentIllness,PastIllness,MedicineHistory,PastInvestigationRecord,PatientHistoryRemarks,GeneralExamination,SystemicExamination,Diagonosis,DiagonosisRemarks,Restrictions,Advice,NextAppointmentDate,NextAppointmentTime,ReferredConsultentName,ReferredConsultentSpecialization,ReferredConsultentChember,ReferredConsultentNotes,DiscountMedicine,DiscountLab,Remarks,EntryDate,ChemberCoordination,DoctorCoordination,PatientCoordination,PatientHistoryCoordination,DiagonosisCoordination,MedicineCoordination,LabInvestigationCoordination,OthersCoordination,ReferralCoordination,RecommendedTestCenterID,SetDate,EntryUserID)");
            query.Append("VALUES(@CompanyID,@UserID,@PrescriptionID,@FilePath,@ChemberName,@ContactNo,@Address1,@Address2,@Area,@District,@PostalCode,@VisitingHours,@ChemberRemarks,@DoctorName,@DoctorSpecialization,@DoctorDepartment,@DoctorDesignation,@BMDCRegistrationNo,@DoctorRemarks,@PatientName,@Age,@Gender,@BloodGroup,@PatientAddress,@PatientContactNo,@PrescriptionDate,@PatientWeight,@PatientBloodPressure,@ChiefComplaint,@PresentIllness,@PastIllness,@MedicineHistory,@PastInvestigationRecord,@PatientHistoryRemarks,@GeneralExamination,@SystemicExamination,@Diagonosis,@DiagonosisRemarks,@Restrictions,@Advice,@NextAppointmentDate,@NextAppointmentTime,@ReferredConsultentName,@ReferredConsultentSpecialization,@ReferredConsultentChember,@ReferredConsultentNotes,@DiscountMedicine,@DiscountLab,@Remarks,GETDATE(),@ChemberCoordination,@DoctorCoordination,@PatientCoordination,@PatientHistoryCoordination,@DiagonosisCoordination,@MedicineCoordination,@LabInvestigationCoordination,@OthersCoordination,@ReferralCoordination,@RecommendedTestCenterID,GETDATE(),@EntryUserID)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = model.UserID });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = model.PrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@FilePath", Type = DbType.String, Value = string.IsNullOrEmpty(model.FilePath) ? (object)DBNull.Value : model.FilePath });
            _inputParameters.Add(new Parameter { Name = "@ChemberName", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChemberName) ? (object)DBNull.Value : model.ChemberName });
            _inputParameters.Add(new Parameter { Name = "@ContactNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.ContactNo) ? (object)DBNull.Value : model.ContactNo });
            _inputParameters.Add(new Parameter { Name = "@Address1", Type = DbType.String, Value = string.IsNullOrEmpty(model.Address1) ? (object)DBNull.Value : model.Address1 });
            _inputParameters.Add(new Parameter { Name = "@Address2", Type = DbType.String, Value = string.IsNullOrEmpty(model.Address2) ? (object)DBNull.Value : model.Address2 });
            _inputParameters.Add(new Parameter { Name = "@Area", Type = DbType.String, Value = string.IsNullOrEmpty(model.Area) ? (object)DBNull.Value : model.Area });
            _inputParameters.Add(new Parameter { Name = "@District", Type = DbType.String, Value = string.IsNullOrEmpty(model.District) ? (object)DBNull.Value : model.District });
            _inputParameters.Add(new Parameter { Name = "@PostalCode", Type = DbType.String, Value = string.IsNullOrEmpty(model.PostalCode) ? (object)DBNull.Value : model.PostalCode });
            _inputParameters.Add(new Parameter { Name = "@VisitingHours", Type = DbType.String, Value = string.IsNullOrEmpty(model.VisitingHours) ? (object)DBNull.Value : model.VisitingHours });
            _inputParameters.Add(new Parameter { Name = "@ChemberRemarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChemberRemarks) ? (object)DBNull.Value : model.ChemberRemarks });
            _inputParameters.Add(new Parameter { Name = "@DoctorName", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorName) ? (object)DBNull.Value : model.DoctorName });
            _inputParameters.Add(new Parameter { Name = "@DoctorSpecialization", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorSpecialization) ? (object)DBNull.Value : model.DoctorSpecialization });
            _inputParameters.Add(new Parameter { Name = "@DoctorDepartment", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorDepartment) ? (object)DBNull.Value : model.DoctorDepartment });
            _inputParameters.Add(new Parameter { Name = "@DoctorDesignation", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorDesignation) ? (object)DBNull.Value : model.DoctorDesignation });
            _inputParameters.Add(new Parameter { Name = "@BMDCRegistrationNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.BMDCRegistrationNo) ? (object)DBNull.Value : model.BMDCRegistrationNo });
            _inputParameters.Add(new Parameter { Name = "@DoctorRemarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorRemarks) ? (object)DBNull.Value : model.DoctorRemarks });
            _inputParameters.Add(new Parameter { Name = "@PatientName", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientName) ? (object)DBNull.Value : model.PatientName });
            _inputParameters.Add(new Parameter { Name = "@Age", Type = DbType.String, Value = string.IsNullOrEmpty(model.Age) ? (object)DBNull.Value : model.Age });
            _inputParameters.Add(new Parameter { Name = "@Gender", Type = DbType.String, Value = string.IsNullOrEmpty(model.Gender) ? (object)DBNull.Value : model.Gender });
            _inputParameters.Add(new Parameter { Name = "@BloodGroup", Type = DbType.String, Value = string.IsNullOrEmpty(model.BloodGroup) ? (object)DBNull.Value : model.BloodGroup });
            _inputParameters.Add(new Parameter { Name = "@PatientAddress", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientAddress) ? (object)DBNull.Value : model.PatientAddress });
            _inputParameters.Add(new Parameter { Name = "@PatientContactNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientContactNo) ? (object)DBNull.Value : model.PatientContactNo });
            _inputParameters.Add(new Parameter { Name = "@PatientWeight", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientWeight) ? (object)DBNull.Value : model.PatientWeight });
            _inputParameters.Add(new Parameter { Name = "@PatientBloodPressure", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientBloodPressure) ? (object)DBNull.Value : model.PatientBloodPressure });
            _inputParameters.Add(new Parameter { Name = "@ChiefComplaint", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChiefComplaint) ? (object)DBNull.Value : model.ChiefComplaint });
            _inputParameters.Add(new Parameter { Name = "@PresentIllness", Type = DbType.String, Value = string.IsNullOrEmpty(model.PresentIllness) ? (object)DBNull.Value : model.PresentIllness });
            _inputParameters.Add(new Parameter { Name = "@PastIllness", Type = DbType.String, Value = string.IsNullOrEmpty(model.PastIllness) ? (object)DBNull.Value : model.PastIllness });
            _inputParameters.Add(new Parameter { Name = "@MedicineHistory", Type = DbType.String, Value = string.IsNullOrEmpty(model.MedicineHistory) ? (object)DBNull.Value : model.MedicineHistory });
            _inputParameters.Add(new Parameter { Name = "@PastInvestigationRecord", Type = DbType.String, Value = string.IsNullOrEmpty(model.PastInvestigationRecord) ? (object)DBNull.Value : model.PastInvestigationRecord });
            _inputParameters.Add(new Parameter { Name = "@PatientHistoryRemarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientHistoryRemarks) ? (object)DBNull.Value : model.PatientHistoryRemarks });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionDate", Type = DbType.String, Value = string.IsNullOrEmpty(model.PrescriptionDate) ? (object)DBNull.Value : model.PrescriptionDate });
            _inputParameters.Add(new Parameter { Name = "@DiscountMedicine", Type = DbType.String, Value = string.IsNullOrEmpty(model.DiscountMedicine) ? (object)DBNull.Value : model.DiscountMedicine });
            _inputParameters.Add(new Parameter { Name = "@DiscountLab", Type = DbType.String, Value = string.IsNullOrEmpty(model.DiscountLab) ? (object)DBNull.Value : model.DiscountLab });
            _inputParameters.Add(new Parameter { Name = "@GeneralExamination", Type = DbType.String, Value = string.IsNullOrEmpty(model.GeneralExamination) ? (object)DBNull.Value : model.GeneralExamination });
            _inputParameters.Add(new Parameter { Name = "@SystemicExamination", Type = DbType.String, Value = string.IsNullOrEmpty(model.SystemicExamination) ? (object)DBNull.Value : model.SystemicExamination });
            _inputParameters.Add(new Parameter { Name = "@Diagonosis", Type = DbType.String, Value = string.IsNullOrEmpty(model.Diagonosis) ? (object)DBNull.Value : model.Diagonosis });
            _inputParameters.Add(new Parameter { Name = "@DiagonosisRemarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.DiagonosisRemarks) ? (object)DBNull.Value : model.DiagonosisRemarks });
            _inputParameters.Add(new Parameter { Name = "@Restrictions", Type = DbType.String, Value = string.IsNullOrEmpty(model.Restrictions) ? (object)DBNull.Value : model.Restrictions });
            _inputParameters.Add(new Parameter { Name = "@Advice", Type = DbType.String, Value = string.IsNullOrEmpty(model.Advice) ? (object)DBNull.Value : model.Advice });
            _inputParameters.Add(new Parameter { Name = "@NextAppointmentDate", Type = DbType.String, Value = string.IsNullOrEmpty(model.NextAppointmentDate) ? (object)DBNull.Value : model.NextAppointmentDate });
            _inputParameters.Add(new Parameter { Name = "@NextAppointmentTime", Type = DbType.String, Value = string.IsNullOrEmpty(model.NextAppointmentTime) ? (object)DBNull.Value : model.NextAppointmentTime });
            _inputParameters.Add(new Parameter { Name = "@ReferredConsultentName", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferredConsultentName) ? (object)DBNull.Value : model.ReferredConsultentName });
            _inputParameters.Add(new Parameter { Name = "@ReferredConsultentSpecialization", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferredConsultentSpecialization) ? (object)DBNull.Value : model.ReferredConsultentSpecialization });
            _inputParameters.Add(new Parameter { Name = "@ReferredConsultentChember", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferredConsultentChember) ? (object)DBNull.Value : model.ReferredConsultentChember });
            _inputParameters.Add(new Parameter { Name = "@ReferredConsultentNotes", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferredConsultentNotes) ? (object)DBNull.Value : model.ReferredConsultentNotes });
            _inputParameters.Add(new Parameter { Name = "@ChemberCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChemberCoordination) ? (object)DBNull.Value : model.ChemberCoordination });
            _inputParameters.Add(new Parameter { Name = "@DoctorCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorCoordination) ? (object)DBNull.Value : model.DoctorCoordination });
            _inputParameters.Add(new Parameter { Name = "@PatientCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientCoordination) ? (object)DBNull.Value : model.PatientCoordination });
            _inputParameters.Add(new Parameter { Name = "@PatientHistoryCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientHistoryCoordination) ? (object)DBNull.Value : model.PatientHistoryCoordination });
            _inputParameters.Add(new Parameter { Name = "@DiagonosisCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.DiagonosisCoordination) ? (object)DBNull.Value : model.DiagonosisCoordination });
            _inputParameters.Add(new Parameter { Name = "@MedicineCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.MedicineCoordination) ? (object)DBNull.Value : model.MedicineCoordination });
            _inputParameters.Add(new Parameter { Name = "@LabInvestigationCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.LabInvestigationCoordination) ? (object)DBNull.Value : model.LabInvestigationCoordination });
            _inputParameters.Add(new Parameter { Name = "@OthersCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.OthersCoordination) ? (object)DBNull.Value : model.OthersCoordination });
            _inputParameters.Add(new Parameter { Name = "@ReferralCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferralCoordination) ? (object)DBNull.Value : model.ReferralCoordination });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.Remarks) ? (object)DBNull.Value : model.Remarks });
            _inputParameters.Add(new Parameter { Name = "@DepartmentID", Type = DbType.String, Value = string.IsNullOrEmpty(model.DepartmentID) ? (object)DBNull.Value : model.DepartmentID });
            _inputParameters.Add(new Parameter { Name = "@RecommendedTestCenterID", Type = DbType.String, Value = string.IsNullOrEmpty(model.RecommendedTestCenterID) ? (object)DBNull.Value : model.RecommendedTestCenterID });
            _inputParameters.Add(new Parameter { Name = "@SectionID", Type = DbType.String, Value = string.IsNullOrEmpty(model.SectionID) ? (object)DBNull.Value : model.SectionID });
            _inputParameters.Add(new Parameter { Name = "@EntryUserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int CreateMedicineEntry(SmartRXMedicines model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO [Prescription].[PrescriptionMedicineDetails] (CompanyID,UserID,PrescriptionID,MedicinName,ProductID,Quantity,Frequency,Dose,DoseNumber,DoseType,Duration,DurationInDays,Notes)");
            query.Append("VALUES (@CompanyID,@UserID,@PrescriptionID,@MedicinName,@MedicinID,@Quantity,@Frequency,@Dose,@DoseNumber,@DoseType,@Duration,@DurationInDays,@Notes)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = model.UserID });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = model.PrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@MedicinName", Type = DbType.String, Value = model.MedicinName });
            _inputParameters.Add(new Parameter { Name = "@MedicinID", Type = DbType.String, Value = string.IsNullOrEmpty(model.MedicinID) ? (object)DBNull.Value : model.MedicinID });
            _inputParameters.Add(new Parameter { Name = "@Quantity", Type = DbType.String, Value = string.IsNullOrEmpty(model.Quantity) ? (object)DBNull.Value : model.Quantity });
            _inputParameters.Add(new Parameter { Name = "@Dose", Type = DbType.String, Value = string.IsNullOrEmpty(model.Dose) ? (object)DBNull.Value : model.Dose });
            _inputParameters.Add(new Parameter { Name = "@Frequency", Type = DbType.String, Value = string.IsNullOrEmpty(model.Frequency) ? (object)DBNull.Value : model.Frequency });
            _inputParameters.Add(new Parameter { Name = "@Duration", Type = DbType.String, Value = string.IsNullOrEmpty(model.Duration) ? (object)DBNull.Value : model.Duration });
            _inputParameters.Add(new Parameter { Name = "@DurationInDays", Type = DbType.Int32, Value = string.IsNullOrEmpty(Convert.ToString(model.DurationInDays)) ? 0 : model.DurationInDays });
            _inputParameters.Add(new Parameter { Name = "@DoseNumber", Type = DbType.Int32, Value = string.IsNullOrEmpty(Convert.ToString(model.DoseNumber)) ? 0 : model.DoseNumber });
            _inputParameters.Add(new Parameter { Name = "@DoseType", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoseType) ? (object)DBNull.Value : model.DoseType });
            _inputParameters.Add(new Parameter { Name = "@Notes", Type = DbType.String, Value = string.IsNullOrEmpty(model.Notes) ? (object)DBNull.Value : model.Notes });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int CreateLabEntry(SmartRXLab model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO [Prescription].[PrescriptionLabInvestigationDetails] (CompanyID,UserID,PrescriptionID,Investigation,InvestigationID,Instruction,Notes)");
            query.Append("VALUES (@CompanyID,@UserID,@PrescriptionID,@Investigation,@TestID,@Instruction,@Notes)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = model.UserID });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = model.PrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@Investigation", Type = DbType.String, Value = model.Investigation });
            _inputParameters.Add(new Parameter { Name = "@TestID", Type = DbType.String, Value = string.IsNullOrEmpty(model.TestID) ? (object)DBNull.Value : model.TestID });
            _inputParameters.Add(new Parameter { Name = "@Instruction", Type = DbType.String, Value = string.IsNullOrEmpty(model.Instruction) ? (object)DBNull.Value : model.Instruction });
            _inputParameters.Add(new Parameter { Name = "@Notes", Type = DbType.String, Value = string.IsNullOrEmpty(model.Notes) ? (object)DBNull.Value : model.Notes });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int CreateAdvice(SmartRX model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO [Patient].[Advice](CompanyID,Advice,SetDate,UserId)");
            query.Append("VALUES( @CompanyID,@Advice,GETDATE(),@UserId)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@Advice", Type = DbType.String, Value = model.Advice });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }
        
        public bool IsAdviceExists(string companyId, string advice)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@Advice", Type = DbType.String, Value = advice });
            var dt = _dbContext.GetDataTable("Select * from [Patient].[Advice] Where CompanyID=@CompanyID And Advice=@Advice", _inputParameters);
            if (dt.Rows.Count > 0)
                return true;
            return false;
        }
        
        public IEnumerable<SmartRX> GetAllAdviceByText(string companyId, string text)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT Advice FROM  [Prescription].[Advice] WHERE CompanyID=@CompanyID And Advice Like N'%" + text + "%'", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select SmartRX.ConvertToAdvice(row));
            return null;
        }

        public IEnumerable<SmartRX> GetAllMedicineByText(string companyId, string text)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            //var dt = _dbContext.GetDataTable("SELECT Case When m.CategoryName IS NULL Then p.ProductName Else p.ProductName + ' (' + m.CategoryName + ')' End ProductName FROM  [Prescription].[MedicineProductInfo] p Left Join [Prescription].[MedicineCategory] m on p.CategoryID=m.CategoryID WHERE p.ProductName Like N'" + text + "%'", _inputParameters);
            var dt = _dbContext.GetDataTable("SELECT ISNULL(m.CategoryName,'') + ' ' + p.ProductName  + ' [' + ISNULL(p.Strength,'') + ',' + p.ProductID + ']' ProductName FROM  [Prescription].[MedicineProductInfo] p Left Join [Prescription].[MedicineCategory] m on p.CategoryID=m.CategoryID WHERE p.ProductName Like N'" + text + "%'", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select SmartRX.ConvertToMedicine(row));
            return null;
        }

        public IEnumerable<SmartRX> GetAllLabInvestigationByText(string companyId, string text)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT TestName + ' [' + TestID + ']' TestName FROM  [Prescription].[DiagonosticTestInfo] WHERE CompanyID=@CompanyID And TestName Like N'" + text + "%'", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select SmartRX.ConvertToLabInvestigation(row));
            return null;
        }

        public IEnumerable<SmartRX> GetAllChemberByText(string companyId, string text)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT ChemberName+'_'+ChemberID Name FROM [Prescription].[Chember] WHERE CompanyID=@CompanyID And ChemberName Like N'" + text + "%'", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select SmartRX.ConvertToChember(row));
            return null;
        }

        public IEnumerable<SmartRX> GetAllDoctorsByText(string companyId, string chemberId, string text)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@ChemberID", Type = DbType.String, Value = string.IsNullOrEmpty(chemberId) ? "%" : chemberId });
            var dt = _dbContext.GetDataTable("SELECT DoctorsName+'_'+DoctorID Name FROM [Prescription].[Doctors] WHERE CompanyID=@CompanyID AND ISNULL(ChemberID,'') Like @ChemberID And DoctorsName Like N'" + text + "%'", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select SmartRX.ConvertToDoctors(row));
            return null;
        }

        public Chember GetChemberDetails(string companyId, string chemberId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@ChemberID", Type = DbType.String, Value = string.IsNullOrEmpty(chemberId) ? "%" : chemberId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[Chember] WHERE CompanyID=@CompanyID And ChemberID=@ChemberID", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Chember.ConvertToModel(row)).FirstOrDefault();
            return null;
        }

        public Doctor GetDoctorDetails(string companyId, string doctorId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@DoctorID", Type = DbType.String, Value = doctorId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[Doctors] WHERE CompanyID=@CompanyID And DoctorID=@DoctorID", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Doctor.ConvertToModel(row)).FirstOrDefault();
            return null;
        }

        public int UpdateUploadedPrescription(string companyId, string userId, string prescriptionId, AppSession session)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = userId });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            _inputParameters.Add(new Parameter { Name = "@EntryUserID", Type = DbType.String, Value = session.UserId });
            return _dbContext.ExecuteQuery("Update [Prescription].[UploadedPrescription] Set IsCompleted=1,EntryUserID=@EntryUserID,EntryDate=GETDATE() Where CompanyID=@CompanyID AND PrescriptionID=@PrescriptionID", _inputParameters);
        }

        public int ReportPrescription(string companyId, string userId, string prescriptionId, string reportReason, string reportDetails, AppSession session)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = userId });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            _inputParameters.Add(new Parameter { Name = "@ReportReason", Type = DbType.String, Value = reportReason });
            _inputParameters.Add(new Parameter { Name = "@ReportDetails", Type = DbType.String, Value = reportDetails });
            return _dbContext.ExecuteQuery("Update [Prescription].[UploadedPrescription] Set IsReported=1,ReportReason=@ReportReason,ReportDetails=@ReportDetails Where CompanyID=@CompanyID AND PrescriptionID=@PrescriptionID", _inputParameters);
        }

        public int UpdateMasterEntry(SmartRX model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("Update [Prescription].[PrescriptionMaster] Set ChemberName=@ChemberName,ContactNo=@ContactNo,Address1=@Address1,Address2=@Address2,Area=@Area,District=@District,PostalCode=@PostalCode,VisitingHours=@VisitingHours,ChemberRemarks=@ChemberRemarks ");
            query.Append(",DoctorName=@DoctorName,DoctorSpecialization=@DoctorSpecialization,DoctorDepartment=@DoctorDepartment,DoctorDesignation=@DoctorDesignation,BMDCRegistrationNo=@BMDCRegistrationNo,DoctorRemarks=@DoctorRemarks,PatientName=@PatientName,Age=@Age,Gender=@Gender ");
            query.Append(",BloodGroup=@BloodGroup,PatientAddress=@PatientAddress,PatientContactNo=@PatientContactNo,PrescriptionDate=@PrescriptionDate,PatientWeight=@PatientWeight,PatientBloodPressure=@PatientBloodPressure,ChiefComplaint=@ChiefComplaint,PresentIllness=@PresentIllness,PastIllness=@PastIllness ");
            query.Append(",MedicineHistory=@MedicineHistory,PastInvestigationRecord=@PastInvestigationRecord,PatientHistoryRemarks=@PatientHistoryRemarks,GeneralExamination=@GeneralExamination,SystemicExamination=@SystemicExamination,Diagonosis=@Diagonosis,DiagonosisRemarks=@DiagonosisRemarks ");
            query.Append(",Restrictions=@Restrictions,Advice=@Advice,NextAppointmentDate=@NextAppointmentDate,NextAppointmentTime=@NextAppointmentTime,ReferredConsultentName=@ReferredConsultentName,ReferredConsultentSpecialization=@ReferredConsultentSpecialization,ReferredConsultentChember=ReferredConsultentChember ");
            query.Append(",ReferredConsultentNotes=@ReferredConsultentNotes,DiscountMedicine=@DiscountMedicine,DiscountLab=@DiscountLab,Remarks=@Remarks,IsUpdated=1,UpdateDate=GETDATE(),EntryUserID=@EntryUserID ");
            query.Append(",ChemberCoordination=@ChemberCoordination,DoctorCoordination=@DoctorCoordination,PatientCoordination=@PatientCoordination,PatientHistoryCoordination=@PatientHistoryCoordination,DiagonosisCoordination=@DiagonosisCoordination,MedicineCoordination=@MedicineCoordination,LabInvestigationCoordination=@LabInvestigationCoordination,OthersCoordination=@OthersCoordination,ReferralCoordination=@ReferralCoordination ");
            query.Append(" Where CompanyID=@CompanyID AND UserID=@UserID AND PrescriptionID=@PrescriptionID");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = model.UserID });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = model.PrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@FilePath", Type = DbType.String, Value = string.IsNullOrEmpty(model.FilePath) ? (object)DBNull.Value : model.FilePath });
            _inputParameters.Add(new Parameter { Name = "@ChemberName", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChemberName) ? (object)DBNull.Value : model.ChemberName });
            _inputParameters.Add(new Parameter { Name = "@ContactNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.ContactNo) ? (object)DBNull.Value : model.ContactNo });
            _inputParameters.Add(new Parameter { Name = "@Address1", Type = DbType.String, Value = string.IsNullOrEmpty(model.Address1) ? (object)DBNull.Value : model.Address1 });
            _inputParameters.Add(new Parameter { Name = "@Address2", Type = DbType.String, Value = string.IsNullOrEmpty(model.Address2) ? (object)DBNull.Value : model.Address2 });
            _inputParameters.Add(new Parameter { Name = "@Area", Type = DbType.String, Value = string.IsNullOrEmpty(model.Area) ? (object)DBNull.Value : model.Area });
            _inputParameters.Add(new Parameter { Name = "@District", Type = DbType.String, Value = string.IsNullOrEmpty(model.District) ? (object)DBNull.Value : model.District });
            _inputParameters.Add(new Parameter { Name = "@PostalCode", Type = DbType.String, Value = string.IsNullOrEmpty(model.PostalCode) ? (object)DBNull.Value : model.PostalCode });
            _inputParameters.Add(new Parameter { Name = "@VisitingHours", Type = DbType.String, Value = string.IsNullOrEmpty(model.VisitingHours) ? (object)DBNull.Value : model.VisitingHours });
            _inputParameters.Add(new Parameter { Name = "@ChemberRemarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChemberRemarks) ? (object)DBNull.Value : model.ChemberRemarks });
            _inputParameters.Add(new Parameter { Name = "@DoctorName", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorName) ? (object)DBNull.Value : model.DoctorName });
            _inputParameters.Add(new Parameter { Name = "@DoctorSpecialization", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorSpecialization) ? (object)DBNull.Value : model.DoctorSpecialization });
            _inputParameters.Add(new Parameter { Name = "@DoctorDepartment", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorDepartment) ? (object)DBNull.Value : model.DoctorDepartment });
            _inputParameters.Add(new Parameter { Name = "@DoctorDesignation", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorDesignation) ? (object)DBNull.Value : model.DoctorDesignation });
            _inputParameters.Add(new Parameter { Name = "@BMDCRegistrationNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.BMDCRegistrationNo) ? (object)DBNull.Value : model.BMDCRegistrationNo });
            _inputParameters.Add(new Parameter { Name = "@DoctorRemarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorRemarks) ? (object)DBNull.Value : model.DoctorRemarks });
            _inputParameters.Add(new Parameter { Name = "@PatientName", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientName) ? (object)DBNull.Value : model.PatientName });
            _inputParameters.Add(new Parameter { Name = "@Age", Type = DbType.String, Value = string.IsNullOrEmpty(model.Age) ? (object)DBNull.Value : model.Age });
            _inputParameters.Add(new Parameter { Name = "@Gender", Type = DbType.String, Value = string.IsNullOrEmpty(model.Gender) ? (object)DBNull.Value : model.Gender });
            _inputParameters.Add(new Parameter { Name = "@BloodGroup", Type = DbType.String, Value = string.IsNullOrEmpty(model.BloodGroup) ? (object)DBNull.Value : model.BloodGroup });
            _inputParameters.Add(new Parameter { Name = "@PatientAddress", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientAddress) ? (object)DBNull.Value : model.PatientAddress });
            _inputParameters.Add(new Parameter { Name = "@PatientContactNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientContactNo) ? (object)DBNull.Value : model.PatientContactNo });
            _inputParameters.Add(new Parameter { Name = "@PatientWeight", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientWeight) ? (object)DBNull.Value : model.PatientWeight });
            _inputParameters.Add(new Parameter { Name = "@PatientBloodPressure", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientBloodPressure) ? (object)DBNull.Value : model.PatientBloodPressure });
            _inputParameters.Add(new Parameter { Name = "@ChiefComplaint", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChiefComplaint) ? (object)DBNull.Value : model.ChiefComplaint });
            _inputParameters.Add(new Parameter { Name = "@PresentIllness", Type = DbType.String, Value = string.IsNullOrEmpty(model.PresentIllness) ? (object)DBNull.Value : model.PresentIllness });
            _inputParameters.Add(new Parameter { Name = "@PastIllness", Type = DbType.String, Value = string.IsNullOrEmpty(model.PastIllness) ? (object)DBNull.Value : model.PastIllness });
            _inputParameters.Add(new Parameter { Name = "@MedicineHistory", Type = DbType.String, Value = string.IsNullOrEmpty(model.MedicineHistory) ? (object)DBNull.Value : model.MedicineHistory });
            _inputParameters.Add(new Parameter { Name = "@PastInvestigationRecord", Type = DbType.String, Value = string.IsNullOrEmpty(model.PastInvestigationRecord) ? (object)DBNull.Value : model.PastInvestigationRecord });
            _inputParameters.Add(new Parameter { Name = "@PatientHistoryRemarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientHistoryRemarks) ? (object)DBNull.Value : model.PatientHistoryRemarks });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionDate", Type = DbType.String, Value = string.IsNullOrEmpty(model.PrescriptionDate) ? (object)DBNull.Value : model.PrescriptionDate });
            _inputParameters.Add(new Parameter { Name = "@DiscountMedicine", Type = DbType.String, Value = string.IsNullOrEmpty(model.DiscountMedicine) ? (object)DBNull.Value : model.DiscountMedicine });
            _inputParameters.Add(new Parameter { Name = "@DiscountLab", Type = DbType.String, Value = string.IsNullOrEmpty(model.DiscountLab) ? (object)DBNull.Value : model.DiscountLab });
            _inputParameters.Add(new Parameter { Name = "@GeneralExamination", Type = DbType.String, Value = string.IsNullOrEmpty(model.GeneralExamination) ? (object)DBNull.Value : model.GeneralExamination });
            _inputParameters.Add(new Parameter { Name = "@SystemicExamination", Type = DbType.String, Value = string.IsNullOrEmpty(model.SystemicExamination) ? (object)DBNull.Value : model.SystemicExamination });
            _inputParameters.Add(new Parameter { Name = "@Diagonosis", Type = DbType.String, Value = string.IsNullOrEmpty(model.Diagonosis) ? (object)DBNull.Value : model.Diagonosis });
            _inputParameters.Add(new Parameter { Name = "@DiagonosisRemarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.DiagonosisRemarks) ? (object)DBNull.Value : model.DiagonosisRemarks });
            _inputParameters.Add(new Parameter { Name = "@Restrictions", Type = DbType.String, Value = string.IsNullOrEmpty(model.Restrictions) ? (object)DBNull.Value : model.Restrictions });
            _inputParameters.Add(new Parameter { Name = "@Advice", Type = DbType.String, Value = string.IsNullOrEmpty(model.Advice) ? (object)DBNull.Value : model.Advice });
            _inputParameters.Add(new Parameter { Name = "@NextAppointmentDate", Type = DbType.String, Value = string.IsNullOrEmpty(model.NextAppointmentDate) ? (object)DBNull.Value : model.NextAppointmentDate });
            _inputParameters.Add(new Parameter { Name = "@NextAppointmentTime", Type = DbType.String, Value = string.IsNullOrEmpty(model.NextAppointmentTime) ? (object)DBNull.Value : model.NextAppointmentTime });
            _inputParameters.Add(new Parameter { Name = "@ReferredConsultentName", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferredConsultentName) ? (object)DBNull.Value : model.ReferredConsultentName });
            _inputParameters.Add(new Parameter { Name = "@ReferredConsultentSpecialization", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferredConsultentSpecialization) ? (object)DBNull.Value : model.ReferredConsultentSpecialization });
            _inputParameters.Add(new Parameter { Name = "@ReferredConsultentChember", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferredConsultentChember) ? (object)DBNull.Value : model.ReferredConsultentChember });
            _inputParameters.Add(new Parameter { Name = "@ReferredConsultentNotes", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferredConsultentNotes) ? (object)DBNull.Value : model.ReferredConsultentNotes });
            _inputParameters.Add(new Parameter { Name = "@ChemberCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChemberCoordination) ? (object)DBNull.Value : model.ChemberCoordination });
            _inputParameters.Add(new Parameter { Name = "@DoctorCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.DoctorCoordination) ? (object)DBNull.Value : model.DoctorCoordination });
            _inputParameters.Add(new Parameter { Name = "@PatientCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientCoordination) ? (object)DBNull.Value : model.PatientCoordination });
            _inputParameters.Add(new Parameter { Name = "@PatientHistoryCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.PatientHistoryCoordination) ? (object)DBNull.Value : model.PatientHistoryCoordination });
            _inputParameters.Add(new Parameter { Name = "@DiagonosisCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.DiagonosisCoordination) ? (object)DBNull.Value : model.DiagonosisCoordination });
            _inputParameters.Add(new Parameter { Name = "@MedicineCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.MedicineCoordination) ? (object)DBNull.Value : model.MedicineCoordination });
            _inputParameters.Add(new Parameter { Name = "@LabInvestigationCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.LabInvestigationCoordination) ? (object)DBNull.Value : model.LabInvestigationCoordination });
            _inputParameters.Add(new Parameter { Name = "@OthersCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.OthersCoordination) ? (object)DBNull.Value : model.OthersCoordination });
            _inputParameters.Add(new Parameter { Name = "@ReferralCoordination", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferralCoordination) ? (object)DBNull.Value : model.ReferralCoordination });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.Remarks) ? (object)DBNull.Value : model.Remarks });
            _inputParameters.Add(new Parameter { Name = "@EntryUserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }
        
        public int DeleteMedicineEntry(string companyId, string userId, string prescriptionId)
        {
            var query = new StringBuilder();
            query.Append("Delete From [Prescription].[PrescriptionMedicineDetails] Where CompanyID=@CompanyID AND UserID=@UserID AND PrescriptionID=@PrescriptionID");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = userId });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }
        
        public int DeleteLabEntry(string companyId, string userId, string prescriptionId)
        {
            var query = new StringBuilder();
            query.Append("Delete From [Prescription].[PrescriptionLabInvestigationDetails] Where CompanyID=@CompanyID AND UserID=@UserID AND PrescriptionID=@PrescriptionID");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = userId });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public Vitals GetVitalDetails(string companyId, string vital)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@VitalName", Type = DbType.String, Value = vital });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[Vitals] WHERE CompanyID=@CompanyID And VitalName=@VitalName", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Vitals.ConvertToModel(row)).FirstOrDefault();
            return null;
        }

        public int CreateVitalEntry(Vitals model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO [Prescription].[PrescriptionVitalDetails] (CompanyID,UserID,PrescriptionID,VitalName,Reading,MeasurementUnit)");
            query.Append("VALUES (@CompanyID,@UserID,@PrescriptionID,@VitalName,@Reading,@MeasurementUnit)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = model.UserID });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = model.PrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@VitalName", Type = DbType.String, Value = model.VitalName });
            _inputParameters.Add(new Parameter { Name = "@Reading", Type = DbType.String, Value = string.IsNullOrEmpty(model.Reading) ? (object)DBNull.Value : model.Reading });
            _inputParameters.Add(new Parameter { Name = "@MeasurementUnit", Type = DbType.String, Value = string.IsNullOrEmpty(model.MeasurementUnit) ? (object)DBNull.Value : model.MeasurementUnit });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int DeleteVitals(string companyId, string userId, string prescriptionId)
        {
            var query = new StringBuilder();
            query.Append("Delete From [Prescription].[PrescriptionVitalDetails] Where CompanyID=@CompanyID AND UserID=@UserID AND PrescriptionID=@PrescriptionID");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = userId });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }
    }
}
