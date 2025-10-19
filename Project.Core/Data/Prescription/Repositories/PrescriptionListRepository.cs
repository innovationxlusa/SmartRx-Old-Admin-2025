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
    public class PrescriptionListRepository: DataCommon, IPrescriptionListRepository
    {
        public PrescriptionListRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        public int Update(PrescriptionList model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("UPDATE [Prescription].[UploadedPrescription] SET ChemberID=@ChemberID,DoctorsName=@DoctorsName,Specialization=@Specialization,Designation=@Designation,Department=@Department,BMDCRegNo=@BMDCRegNo,ReferencePrescriptionID=@ReferencePrescriptionID,SetDate=GETDATE(),UserID=@UserID ");
            query.Append("Where CompanyID=@CompanyID AND DoctorID=@DoctorID");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@ChemberID", Type = DbType.String, Value = model.UserID });
            _inputParameters.Add(new Parameter { Name = "@DoctorID", Type = DbType.String, Value = model.PrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }
        
        public IEnumerable<PrescriptionList> GetAll(string companyId, string fromDate, string toDate, string status)
        {
            var query = new StringBuilder();
            query.Append("SELECT p.CompanyID,p.UserID,p.PrescriptionID,p.FilePath,p.UploadDate,p.IsLocked,p.LockedBy,l.UserFullName LockedByName,p.LockDate,p.IsCompleted,p.EntryUserID,e.UserFullName EntryUserName,p.EntryDate,p.IsApproved,p.ApproverID,a.UserFullName ApproverName,p.ApprovalDate into #temp FROM [Prescription].[UploadedPrescription] p ");
            query.Append("Left Join Security.Users l on l.UserID=p.LockedBy ");
            query.Append("Left Join Security.Users e on e.UserID=p.EntryUserID ");
            query.Append("Left Join Security.Users a on a.UserID=p.ApproverID ");
            query.Append("WHERE CompanyID=@CompanyID AND CONVERT(Date,UploadDate) BETWEEN ISNULL(@FromDate,'01-Jan-2021') AND ISNULL(@ToDate,'01-Jan-2050') Order By p.PrescriptionID ASC ");
            query.Append("IF @Status='00' Select * From #temp Order By CONVERT(Date,UploadDate) DESC ");
            query.Append("ELSE IF @Status='01' Select * From #temp Where IsLocked=0 AND IsCompleted=0 AND IsApproved=0 ");
            query.Append("ELSE IF @Status='02' Select * From #temp Where IsLocked=1 AND IsCompleted=0 AND IsApproved=0 ");
            query.Append("ELSE IF @Status='03' Select * From #temp Where IsLocked=1 AND IsCompleted=1 AND IsApproved=0 ");
            query.Append("ELSE IF @Status='04' Select * From #temp Where IsApproved=1 ");
            query.Append("ELSE IF @Status='05' Select * From #temp Where IsReported=1 ");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@FromDate", Type = DbType.String, Value = string.IsNullOrEmpty(fromDate) ? (object)DBNull.Value : fromDate });
            _inputParameters.Add(new Parameter { Name = "@ToDate", Type = DbType.String, Value = string.IsNullOrEmpty(toDate) ? (object)DBNull.Value : toDate });
            _inputParameters.Add(new Parameter { Name = "@Status", Type = DbType.String, Value = string.IsNullOrEmpty(status) ? (object)DBNull.Value : status });
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select PrescriptionList.ConvertToModel(row));
            return null;
        }

        public PrescriptionList Get(string companyId, string userId, string prescriptionId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = userId });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[UploadedPrescription] WHERE CompanyID=@CompanyID AND UserID=@UserID AND PrescriptionID=@PrescriptionID", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select PrescriptionList.ConvertToModel(row)).FirstOrDefault();
            return null;
        }

        public int Delete(string companyId, string userId, string prescriptionId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = userId });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            return _dbContext.ExecuteQuery("DELETE FROM [Prescription].[UploadedPrescription] Where CompanyID=@CompanyID AND UserID=@UserID AND PrescriptionID=@PrescriptionID", _inputParameters);
        }
    }
}
