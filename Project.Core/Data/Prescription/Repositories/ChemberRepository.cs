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
    public class ChemberRepository: DataCommon, IChemberRepository
    {
        public ChemberRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Create(Chember model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO [Prescription].[Chember] (CompanyID,ChemberID,ChemberName,Address1,Address2,Area,District,PostalCode,ContactNo,VisitingHours,Remarks,IsActive,SetDate,UserID)");
            query.Append("VALUES (@CompanyID,@ChemberID,@ChemberName,@Address1,@Address2,@Area,@District,@PostalCode,@ContactNo,@VisitingHours,@Remarks,@IsActive,GETDATE(),@UserID)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@ChemberID", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChemberID) ? (object)DBNull.Value : model.ChemberID });
            _inputParameters.Add(new Parameter { Name = "@ChemberName", Type = DbType.String, Value = model.ChemberName });
            _inputParameters.Add(new Parameter { Name = "@Address1", Type = DbType.String, Value = string.IsNullOrEmpty(model.Address1) ? (object)DBNull.Value : model.Address1 });
            _inputParameters.Add(new Parameter { Name = "@Address2", Type = DbType.String, Value = string.IsNullOrEmpty(model.Address2) ? (object)DBNull.Value : model.Address2 });
            _inputParameters.Add(new Parameter { Name = "@Area", Type = DbType.String, Value = string.IsNullOrEmpty(model.Area) ? (object)DBNull.Value : model.Area });
            _inputParameters.Add(new Parameter { Name = "@District", Type = DbType.String, Value = string.IsNullOrEmpty(model.District) ? (object)DBNull.Value : model.District });
            _inputParameters.Add(new Parameter { Name = "@PostalCode", Type = DbType.String, Value = string.IsNullOrEmpty(model.PostalCode) ? (object)DBNull.Value : model.PostalCode });
            _inputParameters.Add(new Parameter { Name = "@ContactNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.ContactNo) ? (object)DBNull.Value : model.ContactNo });
            _inputParameters.Add(new Parameter { Name = "@VisitingHours", Type = DbType.String, Value = string.IsNullOrEmpty(model.VisitingHours) ? (object)DBNull.Value : model.VisitingHours });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.Remarks) ? (object)DBNull.Value : model.Remarks });
            _inputParameters.Add(new Parameter { Name = "@IsActive", Type = DbType.String, Value = model.IsActive });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Update(Chember model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("UPDATE [Prescription].[Chember] SET ChemberName=@ChemberName,Address1=@Address1,Address2=@Address2,Area=@Area,District=@District,PostalCode=@PostalCode,ContactNo=@ContactNo,VisitingHours=@VisitingHours,Remarks=@Remarks,IsActive=@IsActive,SetDate=GETDATE(),UserID=@UserID ");
            query.Append("Where CompanyID=@CompanyID AND ChemberID=@ChemberID");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@ChemberID", Type = DbType.String, Value = string.IsNullOrEmpty(model.ChemberID) ? (object)DBNull.Value : model.ChemberID });
            _inputParameters.Add(new Parameter { Name = "@ChemberName", Type = DbType.String, Value = model.ChemberName });
            _inputParameters.Add(new Parameter { Name = "@Address1", Type = DbType.String, Value = string.IsNullOrEmpty(model.Address1) ? (object)DBNull.Value : model.Address1 });
            _inputParameters.Add(new Parameter { Name = "@Address2", Type = DbType.String, Value = string.IsNullOrEmpty(model.Address2) ? (object)DBNull.Value : model.Address2 });
            _inputParameters.Add(new Parameter { Name = "@Area", Type = DbType.String, Value = string.IsNullOrEmpty(model.Area) ? (object)DBNull.Value : model.Area });
            _inputParameters.Add(new Parameter { Name = "@District", Type = DbType.String, Value = string.IsNullOrEmpty(model.District) ? (object)DBNull.Value : model.District });
            _inputParameters.Add(new Parameter { Name = "@PostalCode", Type = DbType.String, Value = string.IsNullOrEmpty(model.PostalCode) ? (object)DBNull.Value : model.PostalCode });
            _inputParameters.Add(new Parameter { Name = "@ContactNo", Type = DbType.String, Value = string.IsNullOrEmpty(model.ContactNo) ? (object)DBNull.Value : model.ContactNo });
            _inputParameters.Add(new Parameter { Name = "@VisitingHours", Type = DbType.String, Value = string.IsNullOrEmpty(model.VisitingHours) ? (object)DBNull.Value : model.VisitingHours });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.Remarks) ? (object)DBNull.Value : model.Remarks });
            _inputParameters.Add(new Parameter { Name = "@IsActive", Type = DbType.String, Value = model.IsActive });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public Chember Get(string companyId, string chemberId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@ChemberID", Type = DbType.String, Value = chemberId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[Chember] WHERE CompanyID=@CompanyID And ChemberID=@ChemberID", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Chember.ConvertToModel(row)).FirstOrDefault();
            return null;
        }

        public Chember GetByName(string companyId, string chemberName)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@ChemberName", Type = DbType.String, Value = chemberName });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[Chember] WHERE CompanyID=@CompanyID And ChemberName=@ChemberName", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Chember.ConvertToModel(row)).FirstOrDefault();
            return null;
        }

        public IEnumerable<Chember> GetAll(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[Chember] WHERE CompanyID=@CompanyID Order By ChemberName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Chember.ConvertToModel(row));
            return null;
        }

        public string GetNewID(string companyId)
        {
            _query = "SELECT MAX(ChemberID) +1 ChemberID FROM [Prescription].[Chember] Where CompanyID=@CompanyID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var value = _dbContext.GetSingleString(_query, _inputParameters);
            if (!string.IsNullOrEmpty(value))
                return string.Format("{0:D8}", Convert.ToInt32(value));
            return "00000001";
        }

        public int Delete(string companyId, string chemberId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@ChemberID", Type = DbType.String, Value = chemberId });
            return _dbContext.ExecuteQuery("DELETE FROM [Prescription].[Chember] Where CompanyID=@CompanyID AND ChemberID=@ChemberID", _inputParameters);
        }
    }
}
