using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using Utility.Models;

namespace Project.Core.Data.Security.Repositories
{
    public class UserLogRepository : DataCommon, IUserLogRepository
    {

        public UserLogRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public int Create(string companyId, string userId, string screenCode, string operation, string method, string remarks, string ipAddress,string loginId)
        {
            var query = new StringBuilder();
            query.Append(" INSERT INTO Security.UserLog(companyId,UserId,ScreenCode,VisitedDate,Operation,Method,Remarks,IPAddress,LoginId)");
            query.Append(" VALUES( @CompanyID,@UserId,@ScreenCode,GetDate(),@Operation,@Method,@Remarks,@IPAddress,@LoginId)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = string.IsNullOrEmpty(companyId) ? (object)DBNull.Value : companyId });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = string.IsNullOrEmpty(userId) ? (object)DBNull.Value : userId });
            _inputParameters.Add(new Parameter { Name = "@ScreenCode", Type = DbType.String, Value = string.IsNullOrEmpty(screenCode) ? (object)DBNull.Value : screenCode });
            _inputParameters.Add(new Parameter { Name = "@Operation", Type = DbType.String, Value = string.IsNullOrEmpty(operation) ? (object)DBNull.Value : operation });
            _inputParameters.Add(new Parameter { Name = "@Method", Type = DbType.String, Value = string.IsNullOrEmpty(method) ? (object)DBNull.Value : method });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks });
            _inputParameters.Add(new Parameter { Name = "@IPAddress", Type = DbType.String, Value = string.IsNullOrEmpty(ipAddress) ? (object)DBNull.Value : ipAddress });
            _inputParameters.Add(new Parameter { Name = "@LoginId", Type = DbType.String, Value = string.IsNullOrEmpty(loginId) ? (object)DBNull.Value : loginId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Create(int screenCode, string operation, string method, string remarks, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append(" INSERT INTO Security.UserLog(companyId,UserId,ScreenCode,VisitedDate,Operation,Method,Remarks,IPAddress,LoginId)");
            query.Append(" VALUES( @CompanyID,@UserId,@ScreenCode,GetDate(),@Operation,@Method,@Remarks,@IPAddress,@LoginId)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = string.IsNullOrEmpty(appSession.CompanyID) ? (object)DBNull.Value : appSession.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = string.IsNullOrEmpty(appSession.UserId) ? (object)DBNull.Value : appSession.UserId });
            _inputParameters.Add(new Parameter { Name = "@ScreenCode", Type = DbType.String, Value = screenCode == 0 ? (object)DBNull.Value : "0" + Convert.ToString(screenCode) });
            _inputParameters.Add(new Parameter { Name = "@Operation", Type = DbType.String, Value = string.IsNullOrEmpty(operation) ? (object)DBNull.Value : operation });
            _inputParameters.Add(new Parameter { Name = "@Method", Type = DbType.String, Value = string.IsNullOrEmpty(method) ? (object)DBNull.Value : method });
            _inputParameters.Add(new Parameter { Name = "@Remarks", Type = DbType.String, Value = string.IsNullOrEmpty(remarks) ? (object)DBNull.Value : remarks });
            _inputParameters.Add(new Parameter { Name = "@IPAddress", Type = DbType.String, Value = string.IsNullOrEmpty(appSession.IpAddress) ? (object)DBNull.Value : appSession.IpAddress });
            _inputParameters.Add(new Parameter { Name = "@LoginId", Type = DbType.String, Value = string.IsNullOrEmpty(appSession.LoginId) ? (object)DBNull.Value : appSession.LoginId });
             return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
           
        }

        public IEnumerable<UserLog> GetAll(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT * FROM  Security.UserLog Where CompanyID=@CompanyID", _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select UserLog.ConvertToModel(row);
            return null;
        }

        public IEnumerable<UserLog> GetAllByUserId(string companyId, string userId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userId });

            var dt = _dbContext.GetDataTable("SELECT * FROM  Security.UserLog Where CompanyID=@CompanyID AND UserId =@UserId", _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select UserLog.ConvertToModel(row);
            return null;
        }

        public IEnumerable<UserLog> GetAllByScreenCode(string companyId, string screenCode)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@ScreenCode", Type = DbType.String, Value = screenCode });

            var dt = _dbContext.GetDataTable("SELECT * FROM  Security.UserLog Where CompanyID=@CompanyID AND ScreenCode =@ScreenCode", _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select UserLog.ConvertToModel(row);
            return null;
        }

        public IEnumerable<UserLog> GetAllByDate(string companyId, string fromDate, string todate)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@FromDate", Type = DbType.Date, Value = fromDate });
            _inputParameters.Add(new Parameter { Name = "@ToDate", Type = DbType.Date, Value = todate });

            var dt = _dbContext.GetDataTable("SELECT * FROM  Security.UserLog Where CompanyID=@CompanyID AND CAST(CAST(VisitedDate AS VARCHAR(12)) AS smalldatetime) BETWEEN @FromDate AND @ToDate", _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select UserLog.ConvertToModel(row);
            return null;
        }


        public IEnumerable<UserLog> GetAllOperations(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });

            var dt = _dbContext.GetDataTable("select distinct Operation,CompanyID,UserId='',ScreenCode='',VisitedDate='',Method='',Remarks='',IPAddress='',LoginId='' from Security.UserLog Where CompanyID=@CompanyID", _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select UserLog.ConvertToModel(row);
            return null;
        }


        //update user activity to get number of online users
        public void UpdateUsersActivity(AppSession appSession)
        {
            _query = "Update Security.UserLoginInformation Set UpdatedUserActivityTime=GetDate() where UserId=@UserId and IpAddress=@IpAddress and SlNo=(select Max(SlNo) from Security.UserLoginInformation where UserId=@UserId and IpAddress=@IpAddress)";
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = string.IsNullOrEmpty(appSession.UserId) ? (object)DBNull.Value : appSession.UserId });
            _inputParameters.Add(new Parameter { Name = "@IPAddress", Type = DbType.String, Value = string.IsNullOrEmpty(appSession.IpAddress) ? (object)DBNull.Value : appSession.IpAddress });
            _dbContext.ExecuteQuery(_query, _inputParameters);
        }
    }
}
