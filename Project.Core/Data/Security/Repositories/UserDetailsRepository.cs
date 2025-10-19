using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using Utility.Data.Repositories;
using Utility.Models;

namespace Project.Core.Data.Security.Repositories
{
    public class UserDetailsRepository : DataCommon, IUserDetailsRepository
    {

        public UserDetailsRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Create(UserDetails userDetails, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO Security.UserDetails(UserId, LastLogInDate,LastPasswordChangedDate, LastLockOutDate,IsLoggedIn,FailedPasswordAttemptCount,FailedPasswordAttemptWindowStart,FailedPasswordAnswerAttemptCount,FailedPasswordAswerAttemptWindowStart,EmailAddress,CurrentTheme, SetDate, EntryUserId)");
            query.Append("VALUES( @UserId, @LastLogInDate,@LastPasswordChangedDate,@LastLockOutDate,@IsLoggedIn,@FailedPasswordAttemptCount,@FailedPasswordAttemptWindowStart,@FailedPasswordAnswerAttemptCount,@FailedPasswordAswerAttemptWindowStart,@EmailAddress,@CurrentTheme, GETDATE(), @EntryUserId)");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userDetails.UserId });
            _inputParameters.Add(new Parameter { Name = "@LastLogInDate", Type = DbType.DateTime, Value = userDetails.LastLogInDate ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@LastPasswordChangedDate", Type = DbType.DateTime, Value = userDetails.LastPasswordChangedDate ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@LastLockOutDate", Type = DbType.DateTime, Value = userDetails.LastLockOutDate ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@IsLoggedIn", Type = DbType.Boolean, Value = userDetails.IsLoggedIn ?? (object)DBNull.Value});
            _inputParameters.Add(new Parameter { Name = "@FailedPasswordAttemptCount", Type = DbType.String, Value = userDetails.FailedPasswordAttemptCount ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@FailedPasswordAttemptWindowStart", Type = DbType.DateTime, Value = userDetails.FailedPasswordAttemptWindowStart ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@FailedPasswordAnswerAttemptCount", Type = DbType.String, Value = userDetails.FailedPasswordAnswerAttemptCount ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@FailedPasswordAswerAttemptWindowStart", Type = DbType.DateTime, Value = userDetails.FailedPasswordAswerAttemptWindowStart ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@EmailAddress", Type = DbType.String, Value = userDetails.EmailAddress ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@CurrentTheme", Type = DbType.String, Value = userDetails.CurrentTheme ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@EntryUserId", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Update(UserDetails userDetails, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append(" UPDATE Security.UserDetails SET ");
            query.Append(" LastLogInDate=@LastLogInDate,");
            query.Append(" LastPasswordChangedDate=@LastPasswordChangedDate,");
            query.Append(" LastLockOutDate=@LastLockOutDate,");
            query.Append(" IsLoggedIn=@IsLoggedIn,");
            query.Append(" FailedPasswordAttemptCount=@FailedPasswordAttemptCount,");
            query.Append(" FailedPasswordAttemptWindowStart=@FailedPasswordAttemptWindowStart,");
            query.Append(" FailedPasswordAnswerAttemptCount=@FailedPasswordAnswerAttemptCount,");
            query.Append(" FailedPasswordAswerAttemptWindowStart=@FailedPasswordAswerAttemptWindowStart,");
            query.Append(" EmailAddress=@EmailAddress,");
            query.Append(" CurrentTheme=@CurrentTheme,");
            query.Append(" SetDate=GETDATE(),");
            query.Append(" EntryUserId=@EntryUserId");
            query.Append(" WHERE UserId=@UserId");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userDetails.UserId });
            _inputParameters.Add(new Parameter { Name = "@LastLogInDate", Type = DbType.DateTime, Value = userDetails.LastLogInDate ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@LastPasswordChangedDate", Type = DbType.DateTime, Value = userDetails.LastPasswordChangedDate ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@LastLockOutDate", Type = DbType.DateTime, Value = userDetails.LastLockOutDate ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@IsLoggedIn", Type = DbType.Boolean, Value = userDetails.IsLoggedIn ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@FailedPasswordAttemptCount", Type = DbType.String, Value = userDetails.FailedPasswordAttemptCount ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@FailedPasswordAttemptWindowStart", Type = DbType.DateTime, Value = userDetails.FailedPasswordAttemptWindowStart ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@FailedPasswordAnswerAttemptCount", Type = DbType.String, Value = userDetails.FailedPasswordAnswerAttemptCount ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@FailedPasswordAswerAttemptWindowStart", Type = DbType.DateTime, Value = userDetails.FailedPasswordAswerAttemptWindowStart ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@EmailAddress", Type = DbType.String, Value = userDetails.EmailAddress ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@CurrentTheme", Type = DbType.String, Value = userDetails.CurrentTheme ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@EntryUserId", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int UpdateUserDetailsForChangePassword(UserDetails userDetails)
        {
            var query = new StringBuilder();
            query.Append(" UPDATE Security.UserDetails SET ");
            query.Append(" LastPasswordChangedDate=@LastPasswordChangedDate");
            query.Append(" WHERE UserId=@UserId");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userDetails.UserId });
            _inputParameters.Add(new Parameter { Name = "@LastPasswordChangedDate", Type = DbType.DateTime, Value = userDetails.LastPasswordChangedDate ?? (object)DBNull.Value });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int UpdateUserDetailsForLogout(UserDetails userDetails)
        {
            var query = new StringBuilder();
            query.Append(" UPDATE Security.UserDetails SET ");
            query.Append(" IsLoggedIn=@IsLoggedIn");
            query.Append(" WHERE UserId=@UserId");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userDetails.UserId });
            _inputParameters.Add(new Parameter { Name = "@IsLoggedIn", Type = DbType.Boolean, Value = userDetails.IsLoggedIn ?? (object)DBNull.Value });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int UpdateUserDetailsForLogin(UserDetails userDetails)
        {
            var query = new StringBuilder();
            query.Append(" UPDATE Security.UserDetails SET ");
            query.Append(" LastLogInDate=@LastLogInDate,");
            query.Append(" IsLoggedIn=@IsLoggedIn");
            query.Append(" WHERE UserId=@UserId");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userDetails.UserId });
            _inputParameters.Add(new Parameter { Name = "@LastLogInDate", Type = DbType.DateTime, Value = userDetails.LastLogInDate ?? (object)DBNull.Value });
            _inputParameters.Add(new Parameter { Name = "@IsLoggedIn", Type = DbType.Boolean, Value = userDetails.IsLoggedIn ?? (object)DBNull.Value });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int PerformAudit(string userId)
        {
            const string whereClause = " WHERE UserId=@UserId ";
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userId });
            return new AuditEntryRepository(_dbContext).InsertsIntoAuditTable("Security.UserDetails", "Security.UserDetails_ChangeLog", whereClause, _inputParameters);
        }

        public UserDetails Get(string userId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userId });
            var dt = _dbContext.GetDataTable("SELECT  * FROM  Security.UserDetails Where UserId=@UserId", _inputParameters);
            return (from DataRow row in dt.Rows select UserDetails.ConvertToModel(row)).FirstOrDefault();
        }

        public int CheckLoginStatus(string userId)
        {
            var query = new StringBuilder();
            query.Append("SELECT  * FROM  Security.UserLoginInformation Where UserId=@UserId And LogoutTime Is Null");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userId });
            return Convert.ToInt32(_dbContext.GetSingleString(query.ToString(), _inputParameters));
        }

        public IEnumerable<User> GetUserByCompanyID(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("select e.CompanyID,u.UserId,u.RoleId,u.UserName,e.EmployeeID,e.EmployeeFullName EmployeeName,u.AccessLevel,u.Password,u.IsActive,u.IsLockedOut,u.ChangePassword, UserFullName=IsNull(u.UserFullName,e.EmployeeFullName) from Security.Users u inner join Employee.Employee e on u.EmployeeID=e.EmployeeID", _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows
                       let UserRole = new UserRoleRepository(_dbContext).Get(Convert.ToString(row["CompanyID"]), Convert.ToInt32(row["RoleId"]))
                       select User.ConvertToUser(row, UserRole);
            return null;
        }
    }
}
