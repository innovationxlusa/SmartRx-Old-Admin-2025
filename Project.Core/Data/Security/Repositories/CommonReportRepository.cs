using System;
using System.Data;
using System.Text;
using Project.Core.Data.Security.Interfaces;
using Utility.Models;

namespace Project.Core.Data.Security.Repositories
{
    public class CommonReportRepository:DataCommon, ICommonReportRepository
    {
        public CommonReportRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public DataTable GetUserActivityDetails(string companyId, string fromDate, string toDate, string userName, string moduleId, string subModuleId, string screenCode, string operation, AppSession session)
        {
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = string.IsNullOrEmpty(companyId) ? "%" : companyId });
            _inputParameters.Add(new Parameter { Name = "@FromDate", Type = DbType.String, Value = string.IsNullOrEmpty(fromDate) ? (object)DBNull.Value : fromDate });
            _inputParameters.Add(new Parameter { Name = "@ToDate", Type = DbType.String, Value = string.IsNullOrEmpty(toDate) ? (object)DBNull.Value : toDate });
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = string.IsNullOrEmpty(userName) ? "%" : userName });
            _inputParameters.Add(new Parameter { Name = "@ModuleId", Type = DbType.String, Value = string.IsNullOrEmpty(moduleId) ? "%" : moduleId });
            _inputParameters.Add(new Parameter { Name = "@SubModuleId", Type = DbType.String, Value = string.IsNullOrEmpty(subModuleId) ? "%" : subModuleId });
            _inputParameters.Add(new Parameter { Name = "@ScreenCode", Type = DbType.String, Value = string.IsNullOrEmpty(screenCode) ? "%" : screenCode });
            _inputParameters.Add(new Parameter { Name = "@Operation", Type = DbType.String, Value = string.IsNullOrEmpty(operation) ? "%" : operation });

            var query = new StringBuilder();
            query.Append("EXEC [Security].[SP_RptUserActivityDetials] @CompanyID,@FromDate,@ToDate,@UserName,@ModuleId,@SubModuleId,@ScreenCode,@Operation");
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            return dt.Rows.Count > 0 ? dt : null;
        }


        public DataTable GetUserWrongLogInInfo(string companyId, string userName, string fromDate, string toDate, bool isWrongLogin, AppSession session)
        {
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = string.IsNullOrEmpty(companyId) ? "%" : companyId });
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = string.IsNullOrEmpty(userName) ? "%" : userName });
            _inputParameters.Add(new Parameter { Name = "@FromDate", Type = DbType.String, Value = string.IsNullOrEmpty(fromDate) ? (object)DBNull.Value : fromDate });
            _inputParameters.Add(new Parameter { Name = "@ToDate", Type = DbType.String, Value = string.IsNullOrEmpty(toDate) ? (object)DBNull.Value : toDate });
            _inputParameters.Add(new Parameter { Name = "@IsWrongLogin", Type = DbType.Boolean, Value = isWrongLogin });

            var query = new StringBuilder();
            query.Append("EXEC [Security].[SP_RptUserWrongLogInTry] @CompanyID,@UserName,@FromDate,@ToDate,@IsWrongLogin");
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            return dt.Rows.Count > 0 ? dt : null;
        }


        public DataTable GetUserList(string companyId, int roleId, AppSession session)
        {
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = string.IsNullOrEmpty(companyId) ? "%" : companyId });
            _inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = roleId });
            var query = new StringBuilder();
            query.Append("EXEC [Security].[SP_RptUserList] @CompanyID,@RoleId");
            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            return dt.Rows.Count > 0 ? dt : null;
        }
    }
}
