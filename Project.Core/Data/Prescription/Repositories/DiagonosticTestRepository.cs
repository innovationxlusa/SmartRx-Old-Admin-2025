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
    public class DiagonosticTestRepository: DataCommon, IDiagonosticTestRepository
    {
        public DiagonosticTestRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Create(Diagonostic model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO [Prescription].[DiagonosticTestInfo] (CompanyID,TestID,TestName,CategoryID,Remarks,SetDate,UserID)");
            query.Append("VALUES (@CompanyID,@TestID,@TestName,@CategoryID,@Remarks,GETDATE(),@UserID)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@TestID", Type = DbType.String, Value = string.IsNullOrEmpty(model.TestID) ? (object)DBNull.Value : model.TestID });
            _inputParameters.Add(new Parameter { Name = "@TestName", Type = DbType.String, Value = model.TestName });
            _inputParameters.Add(new Parameter { Name = "@CategoryID", Type = DbType.String, Value = string.IsNullOrEmpty(model.CategoryID) ? (object)DBNull.Value : model.CategoryID });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.Remarks) ? (object)DBNull.Value : model.Remarks });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Update(Diagonostic model, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("UPDATE [Prescription].[DiagonosticTestInfo] SET TestName=@TestName,CategoryID=@CategoryID,Remarks=@Remarks,SetDate=GETDATE(),UserID=@UserID ");
            query.Append("Where CompanyID=@CompanyID AND TestID=@TestID");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = model.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@TestID", Type = DbType.String, Value = string.IsNullOrEmpty(model.TestID) ? (object)DBNull.Value : model.TestID });
            _inputParameters.Add(new Parameter { Name = "@TestName", Type = DbType.String, Value = model.TestName });
            _inputParameters.Add(new Parameter { Name = "@CategoryID", Type = DbType.String, Value = string.IsNullOrEmpty(model.CategoryID) ? (object)DBNull.Value : model.CategoryID });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(model.Remarks) ? (object)DBNull.Value : model.Remarks });
            _inputParameters.Add(new Parameter { Name = "@UserID", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public Diagonostic Get(string companyId, string testId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@TestID", Type = DbType.String, Value = testId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[DiagonosticTestInfo] WHERE CompanyID=@CompanyID And TestID=@TestID", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Diagonostic.ConvertToModel(row)).FirstOrDefault();
            return null;
        }

        public IEnumerable<Diagonostic> GetAll(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT d.CompanyID,d.TestID,d.TestName,d.CategoryID,c.CategoryName,d.Remarks FROM [Prescription].[DiagonosticTestInfo] d Left Join [Prescription].[DiagonosticTestCategory] c on c.CompanyID=d.CompanyID AND c.CategoryID=d.CategoryID  WHERE d.CompanyID=@CompanyID Order By d.TestName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select Diagonostic.ConvertToModel(row));
            return null;
        }

        public string GetNewID(string companyId)
        {
            _query = "SELECT MAX(TestID) +1 TestID FROM [Prescription].[DiagonosticTestInfo] Where CompanyID=@CompanyID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var value = _dbContext.GetSingleString(_query, _inputParameters);
            if (!string.IsNullOrEmpty(value))
                return string.Format("{0:D3}", Convert.ToInt32(value));
            return "001";
        }

        public int Delete(string companyId, string testId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@TestID", Type = DbType.String, Value = testId });
            return _dbContext.ExecuteQuery("DELETE FROM [Prescription].[DiagonosticTestInfo] Where CompanyID=@CompanyID AND TestID=@TestID", _inputParameters);
        }
    }
}
