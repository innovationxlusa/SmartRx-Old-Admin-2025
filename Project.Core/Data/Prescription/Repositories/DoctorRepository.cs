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
    public class DoctorRepository: DataCommon, IDoctorRepository
    {
        public DoctorRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Create(Doctor model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO [Prescription].[Doctors] (CompanyID,ChemberID,DoctorID,DoctorsName,Specialization,Designation,Department,BMDCRegNo,ReferencePrescriptionID,SetDate,UserID)");
            query.Append("VALUES (@CompanyID,@ChemberID,@DoctorID,@DoctorsName,@Specialization,@Designation,@Department,@BMDCRegNo,@ReferencePrescriptionID,GETDATE(),@UserID)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@ChemberID", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChemberID) ? (object)DBNull.Value : model.ChemberID });
            _inputParameters.Add(new Parameter { Name = "@DoctorID", Type = DbType.String, Value = model.DoctorID });
            _inputParameters.Add(new Parameter { Name = "@DoctorsName", Type = DbType.String, Value = model.DoctorsName });
            _inputParameters.Add(new Parameter { Name = "@Specialization", Type = DbType.String, Value = string.IsNullOrEmpty(model.Specialization) ? (object)DBNull.Value : model.Specialization });
            _inputParameters.Add(new Parameter { Name = "@Designation", Type = DbType.String, Value = string.IsNullOrEmpty(model.Designation) ? (object)DBNull.Value : model.Designation });
            _inputParameters.Add(new Parameter { Name = "@Department", Type = DbType.String, Value = string.IsNullOrEmpty(model.Department) ? (object)DBNull.Value : model.Department });
            _inputParameters.Add(new Parameter { Name = "@BMDCRegNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.BMDCRegNo) ? (object)DBNull.Value : model.BMDCRegNo });
            _inputParameters.Add(new Parameter { Name = "@ReferencePrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferencePrescriptionID) ? (object)DBNull.Value : model.ReferencePrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Update(Doctor model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("UPDATE [Prescription].[Doctors] SET ChemberID=@ChemberID,DoctorsName=@DoctorsName,Specialization=@Specialization,Designation=@Designation,Department=@Department,BMDCRegNo=@BMDCRegNo,ReferencePrescriptionID=@ReferencePrescriptionID,SetDate=GETDATE(),UserID=@UserID ");
            query.Append("Where CompanyID=@CompanyID AND DoctorID=@DoctorID");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@ChemberID", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChemberID) ? (object)DBNull.Value : model.ChemberID });
            _inputParameters.Add(new Parameter { Name = "@DoctorID", Type = DbType.String, Value = model.DoctorID });
            _inputParameters.Add(new Parameter { Name = "@DoctorsName", Type = DbType.String, Value = model.DoctorsName });
            _inputParameters.Add(new Parameter { Name = "@Specialization", Type = DbType.String, Value = string.IsNullOrEmpty(model.Specialization) ? (object)DBNull.Value : model.Specialization });
            _inputParameters.Add(new Parameter { Name = "@Designation", Type = DbType.String, Value = string.IsNullOrEmpty(model.Designation) ? (object)DBNull.Value : model.Designation });
            _inputParameters.Add(new Parameter { Name = "@Department", Type = DbType.String, Value = string.IsNullOrEmpty(model.Department) ? (object)DBNull.Value : model.Department });
            _inputParameters.Add(new Parameter { Name = "@BMDCRegNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.BMDCRegNo) ? (object)DBNull.Value : model.BMDCRegNo });
            _inputParameters.Add(new Parameter { Name = "@ReferencePrescriptionID", Type = DbType.String, Value = string.IsNullOrEmpty(model.ReferencePrescriptionID) ? (object)DBNull.Value : model.ReferencePrescriptionID });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public IEnumerable<Doctor> GetAllByPrescriptionID(string companyId, string prescriptionId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@PrescriptionID", Type = DbType.String, Value = prescriptionId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[Doctors] WHERE CompanyID=@CompanyID And ReferencePrescriptionID=@PrescriptionID", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Doctor.ConvertToModel(row));
            return null;
        }

        public IEnumerable<Doctor> GetAll(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[Doctors] WHERE CompanyID=@CompanyID Order By DoctorsName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Doctor.ConvertToModel(row));
            return null;
        }

        public Doctor Get(string companyId, string doctorId)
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

        public Doctor GetByName(string companyId, string doctorsName)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@DoctorsName", Type = DbType.String, Value = doctorsName });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[Doctors] WHERE CompanyID=@CompanyID And DoctorsName=@DoctorsName", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Doctor.ConvertToModel(row)).FirstOrDefault();
            return null;
        }

        public string GetNewID(string companyId)
        {
            _query = "SELECT MAX(DoctorID) +1 DoctorID FROM [Prescription].[Doctors] Where CompanyID=@CompanyID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var value = _dbContext.GetSingleString(_query, _inputParameters);
            if (!string.IsNullOrEmpty(value))
                return string.Format("{0:D8}", Convert.ToInt32(value));
            return "00000001";
        }

        public int Delete(string companyId, string doctorId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@DoctorID", Type = DbType.String, Value = doctorId });
            return _dbContext.ExecuteQuery("DELETE FROM [Prescription].[Doctors] Where CompanyID=@CompanyID AND DoctorID=@DoctorID", _inputParameters);
        }
    }
}
