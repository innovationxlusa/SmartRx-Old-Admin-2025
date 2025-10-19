using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Project.Core.Data.Common.Repositories;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Common;
using Project.Core.Models.Security;
using Utility.Data.Repositories;
using Utility.Models;


namespace Project.Core.Data.Security.Repositories
{
    public class UserRepository : DataCommon, IUserRepository
    {
        public UserRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<User> GetByUserAccessLevel(string logedinUserAccessLevel)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@logedinUserAccessLevel", Type = DbType.String, Value = logedinUserAccessLevel });

            _query = "SELECT  U.UserId,  U.AccessLevel, U.UserName, U.UserFullName, U.Password, U.RoleId,U.EmployeeID, U.IsActive, U.IsLockedOut,U.ChangePassword,IsNull( Ud.EmailAddress,'') Email FROM  Security.Users U left Join Security.UserDetails Ud on U.UserId=Ud.UserId Where SUBSTRING(U.AccessLevel,1,4)=SUBSTRING(@logedinUserAccessLevel,1,4)";

            var dt = _dbContext.GetDataTable(_query, _inputParameters);

            return (from DataRow row in dt.Rows let userRole = new UserRoleRepository(_dbContext).Get(Convert.ToString(row["CompanyID"]), Convert.ToInt32(row["RoleId"])) select User.ConvertToUser(row, userRole)).ToList();
        }

        public IEnumerable<User> GetAll(bool isActiveOnly)
        {
            var active = isActiveOnly ? "true" : "false";
            var userRoleRepository = new UserRoleRepository(_dbContext);

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@IsActive", Type = DbType.Boolean, Value = active });

            var dt = _dbContext.GetDataTable("SELECT  UserId, AccessLevel, UserName, UserFullName, Password, PasswordSalt, RoleId,SelfServiceCategoryId,EmployeeID, IsActive, IsLockedOut, BranchCode, EntryUserName FROM  Security.Users Where IsActive=@IsActive", _inputParameters);

            return (from DataRow row in dt.Rows let userRole = userRoleRepository.Get(Convert.ToString(row["CompanyID"]), Convert.ToInt32(row["RoleId"])) select User.ConvertToUser(row, userRole)).ToList();
        }

        public IEnumerable<User> GetAll(string companyId)
        {
            var userRoleRepository = new UserRoleRepository(_dbContext);

            _query = "SELECT '0101' CompanyID,u.UserId, u.AccessLevel, u.UserName, u.UserFullName, u.Password, u.RoleId,u.EmployeeID, u.IsActive, u.IsLockedOut,ud.EmailAddress Email,ur.RoleName FROM  Security.Users u " +
                     "Inner Join Security.UserDetails ud on ud.UserId=u.UserId " +
                     "Inner Join Security.UserRoles ur on ur.RoleId=u.RoleId ";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);

            return (from DataRow row in dt.Rows select User.ConvertToUser(row, null)).ToList();
        }

        public IEnumerable<User> GetAllByRole(string companyId, int roleId)
        {
            var userRoleRepository = new UserRoleRepository(_dbContext);

            _query = "SELECT '0101' CompanyID,u.UserId, u.AccessLevel, u.UserName, u.UserFullName, u.Password, u.RoleId,u.EmployeeID, u.IsActive, u.IsLockedOut,ud.EmailAddress Email,ur.RoleName FROM  Security.Users u " +
                     "Inner Join Security.UserDetails ud on ud.UserId=u.UserId " +
                     "Inner Join Security.UserRoles ur on ur.RoleId=u.RoleId Where u.RoleId=@RoleId ";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = roleId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);

            return (from DataRow row in dt.Rows select User.ConvertToUser(row, null)).ToList();
        }

        public User Get(string userId)
        {
            var userRoleRepository = new UserRoleRepository(_dbContext);

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userId });

            var dt = _dbContext.GetDataTable("SELECT  UserId, AccessLevel, UserName, UserFullName, Password, PasswordSalt, RoleId,SelfServiceCategoryId,EmployeeID, IsActive, IsLockedOut, BranchCode, EntryUserName FROM  Security.Users Where UserId=@UserId", _inputParameters);

            return (from DataRow row in dt.Rows let userRole = userRoleRepository.Get(Convert.ToString(row["CompanyID"]), Convert.ToInt32(row["RoleId"])) select User.ConvertToUser(row, userRole)).FirstOrDefault();
        }

        public User GetByUserName(string userName)
        {
            var userRoleRepository = new UserRoleRepository(_dbContext);

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = userName });

            _query = "SELECT  '0101' CompanyID,u.UserId, u.AccessLevel, u.UserName, u.UserFullName, u.Password, u.RoleId, u.EmployeeID, u.IsActive, u.IsLockedOut, u.CreatedBy, u.ChangePassword, ud.EmailAddress Email FROM  Security.Users u LEFT JOIN Security.UserDetails ud ON u.UserId=ud.UserId  Where u.UserName=@UserName";

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows let userRole = userRoleRepository.Get(Convert.ToString(row["CompanyID"]), Convert.ToInt32(row["RoleId"])) select User.ConvertToUser(row, userRole)).FirstOrDefault();
            return null;
        }

        public IEnumerable<User> GetAll(int roleId, bool isActiveOnly)
        {
            return null;
        }

        public bool IsDuplicateUserName(string userName)
        {
            var user = GetByUserName(userName);
            return user != null;
        }

        public User IsDuplicateEmployeeId(string companyId, string employeeId)
        {
            var userRoleRepository = new UserRoleRepository(_dbContext);
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@EmployeeID", Type = DbType.String, Value = employeeId });
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT *FROM Security.Users WHERE EmployeeID =@EmployeeID  AND SUBSTRING(AccessLevel,1,8) = @CompanyID", _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows let userRole = userRoleRepository.Get(Convert.ToString(row["CompanyID"]), Convert.ToInt32(row["RoleId"])) select User.ConvertToUser(row, userRole)).FirstOrDefault();
            return null;
        }

        public User GetEmailID(string userName)
        {
            var exists = false;

            _query = "SELECT u.*, ud.EmailAddress Email FROM Security.UserDetails ud INNER JOIN Security.Users u ON ud.UserId = u.UserId Where u.UserName=@UserName";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = userName });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows 
                        select User.ConvertToUser(row,null)).FirstOrDefault();
            return null;
        }

        /// Appclientid 0000 means this user would be system user       
        public void CreateNewUser(User user, AppSession session, string appClientId = "0000")
        {
            _query = "[Configuration].[CreateUserInfo]";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = session.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@AccessLevel", Type = DbType.String, Value = string.IsNullOrEmpty(user.AccessLevel) ? "010100010000" : user.AccessLevel });
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = user.UserName });
            _inputParameters.Add(new Parameter { Name = "@EmailAddress", Type = DbType.String, Value = string.IsNullOrEmpty(user.Email) ? (object)DBNull.Value : user.Email });
            _inputParameters.Add(new Parameter { Name = "@UserFullName", Type = DbType.String, Value = user.UserFullName });
            _inputParameters.Add(new Parameter { Name = "@Password", Type = DbType.String, Value = user.Password });
            _inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = user.RoleID });
            _inputParameters.Add(new Parameter { Name = "@IsActive", Type = DbType.Boolean, Value = user.IsActive });
            _inputParameters.Add(new Parameter { Name = "@IsLockedOut", Type = DbType.Boolean, Value = user.IsLockedOut });
            _inputParameters.Add(new Parameter { Name = "@EntryUserId", Type = DbType.String, Value = session.UserId });
            _inputParameters.Add(new Parameter { Name = "@EmployeeId", Type = DbType.String, Value = string.IsNullOrEmpty(user.EmployeeID) ? (object)DBNull.Value : user.EmployeeID });

            _dbContext.ExecuteStoreProcedure(_query, _inputParameters);
        }

        public void UpdateUser(User user, AppSession session)
        {
            _query = "Update Security.Users Set RoleId=@RoleId, UserFullName=@UserFullName,EmployeeID=@EmployeeID ,SetDate=GetDate() Where UserId=@UserId Update Security.UserDetails Set EmailAddress=@EmailAddress, SetDate=GetDate() Where UserId=@UserId";

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = user.UserId });
            _inputParameters.Add(new Parameter { Name = "@EmailAddress", Type = DbType.String, Value = string.IsNullOrEmpty(user.Email) ? (object)DBNull.Value : user.Email });
            _inputParameters.Add(new Parameter { Name = "@UserFullName", Type = DbType.String, Value = user.UserFullName });
            _inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = user.RoleID });
            _inputParameters.Add(new Parameter { Name = "@EntryUserId", Type = DbType.String, Value = session.UserId });
            _inputParameters.Add(new Parameter { Name = "@EmployeeID", Type = DbType.String, Value = string.IsNullOrEmpty(user.EmployeeID) ? (object)DBNull.Value : user.EmployeeID });

            _dbContext.ExecuteQuery(_query, _inputParameters);
        }

        public void ChangePassword(string userName, string password, bool isPasswordChanged)
        {
            _query = "UPDATE Security.Users SET  [Password]=@Password, ChangePassword=@ChangePassword Where UserName=@UserName";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@Password", Type = DbType.String, Value = password });
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = userName });
            _inputParameters.Add(new Parameter { Name = "@ChangePassword", Type = DbType.Boolean, Value = isPasswordChanged });

            _dbContext.ExecuteQuery(_query, _inputParameters);
        }

        public void SetVerificationCode(string userName, string verificationCode)
        {
            var query = new StringBuilder();
            query.Append("IF EXISTS(Select * From [Security].[PasswordVerificationCode] Where UserName=@UserName) ");
            query.Append("Update [Security].[PasswordVerificationCode] Set VerificationCode=@VerificationCode,SetDate=GETDATE() Where UserName=@UserName ");
            query.Append("ELSE ");
            query.Append("Insert Into [Security].[PasswordVerificationCode] VALUES (@UserName,@VerificationCode,GETDATE())");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = userName });
            _inputParameters.Add(new Parameter { Name = "@VerificationCode", Type = DbType.String, Value = verificationCode });

            _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public void InsertPasswordChangeHistory(string userName, string verificationCode)
        {
            var query = new StringBuilder();
            query.Append("Insert Into [Security].[PasswordChangeHistory] VALUES (@UserName,@VerificationCode,GETDATE())");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = userName });
            _inputParameters.Add(new Parameter { Name = "@VerificationCode", Type = DbType.String, Value = verificationCode });

            _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public bool IsValidVerificationCode(string userName, string verificationCode)
        {
            _query = "Select * From [Security].[PasswordVerificationCode] Where UserName=@UserName AND VerificationCode=@VerificationCode AND DATEADD(MINUTE,5,SetDate) >= GETDATE()";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = userName });
            _inputParameters.Add(new Parameter { Name = "@VerificationCode", Type = DbType.String, Value = verificationCode });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
            {
                return true;
            }
            return false;
        }

        public bool IsEmailExists(string appClientId, string emailAddress)
        {
            var exists = false;

            _query = "SELECT Security.Users.UserId, Security.UserDetails.EmailAddress FROM   Security.UserDetails INNER JOIN Security.Users ON Security.UserDetails.UserId = Security.Users.UserId Where SUBSTRING(Security.Users.UserId,1,4)=@AppClientId and Security.UserDetails.EmailAddress=@EmailAddress";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@AppClientId", Type = DbType.String, Value = appClientId });
            _inputParameters.Add(new Parameter { Name = "@EmailAddress", Type = DbType.String, Value = emailAddress });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
            {
                exists = true;
            }


            return exists;
        }

        public bool IsEmailExists(string appClientId, string emailAddress, string userId)
        {
            var exists = false;

            _query = "SELECT Security.Users.UserId, Security.UserDetails.EmailAddress FROM   Security.UserDetails INNER JOIN Security.Users ON Security.UserDetails.UserId = Security.Users.UserId Where SUBSTRING(Security.Users.UserId,1,4)=@AppClientId and Security.UserDetails.EmailAddress=@EmailAddress AND Security.Users.UserId!=@UserId";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@AppClientId", Type = DbType.String, Value = appClientId });
            _inputParameters.Add(new Parameter { Name = "@EmailAddress", Type = DbType.String, Value = emailAddress });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
            {
                exists = true;
            }


            return exists;
        }

        public void ActiveOrInActiveUser(string userId, AppSession session)
        {
            _query = "Update Security.Users set IsActive=~IsActive where UserId=@UserId";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userId });
            _dbContext.ExecuteQuery(_query, _inputParameters);
        }

        public void LockOrUnLockUser(string userId, AppSession session)
        {
            _query = "Update Security.Users set IsLockedOut=~IsLockedOut where UserId=@UserId";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userId });
            _dbContext.ExecuteQuery(_query, _inputParameters);
        }

        public void ResetPassword(string userId, string password, AppSession session)
        {
            _query = "Update Security.Users set [Password]=@Password, ChangePassword='True' where UserId=@UserId";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userId });
            _inputParameters.Add(new Parameter { Name = "@Password", Type = DbType.String, Value = password });
            _dbContext.ExecuteQuery(_query, _inputParameters);
        }

        public void ResetPasswordWithUserName(string userName, string password, AppSession session)
        {
            _query = "Update Security.Users set [Password]=@Password where UserName=@UserName";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = userName });
            _inputParameters.Add(new Parameter { Name = "@Password", Type = DbType.String, Value = password });
            _dbContext.ExecuteQuery(_query, _inputParameters);
        }

        public int PerformAudit(string userId)
        {
            const string whereClause = " WHERE UserId=@UserId ";
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userId });
            return new AuditEntryRepository(_dbContext).InsertsIntoAuditTable("Security.Users", "Security.Users_ChangeLog", whereClause, _inputParameters);
        }



        # region Get Currently Logged In User Information

        public int GetCurrentlyLoggedInUser(string appClientId)
        {
            _query = "select Count(*) from Security.UserLoginInformation  where DATEDIFF(SECOND,UpdatedUserActivityTime,GETDATE())<61  and Substring(UserId,1,4)=@AppClientId AND LogoutTime IS NULL";
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@AppClientId", Type = DbType.String, Value = appClientId });
            return Convert.ToInt32(_dbContext.GetSingleString(_query, _inputParameters));
        }

        public IEnumerable<LoggedInUserInformation> GetAllLoggedInUser(string appClientId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@AppClientId", Type = DbType.String, Value = appClientId });
            var query = new StringBuilder();
            query.Append("select employee.UserId,employee.EmployeeID,logintime.LowestLoginTime LastLogInDate from (select Distinct u.EmployeeID,u.UserId from Security.UserLoginInformation  uli ");
            query.Append("inner join Security.Users u on u.UserId=uli.UserId  where DATEDIFF(MINUTE,uli.UpdatedUserActivityTime,GETDATE())<10  and Substring(uli.UserId,1,4)=@AppClientId AND uli.LogoutTime IS NULL and u.EmployeeID is not null ");
            query.Append("group by u.EmployeeID,u.UserId,LogInTime) employee left join ( select MIN(LoginTime) LowestLoginTime,UserId from Security.UserLoginInformation where Substring(UserId,1,4)=@AppClientId AND  DATEDIFF(MINUTE,UpdatedUserActivityTime,GETDATE())<10 AND");
            query.Append(" LogoutTime IS NULL  group by UserId)logintime on employee.UserId=logintime.UserId");

            var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);

            var session = CurrentSession.GetCurrentSession();
            return (from DataRow row in dt.Rows
                    select LoggedInUserInformation.ConvertToLoggedInUser(row));
        }

        #endregion



        #region User Login Information

        public int InsertLoginInformation(UserLoginInformation info)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO Security.UserLoginInformation(SlNo, UserId, UserName, LoginTime,UpdatedUserActivityTime,LogoutTime,IpAddress,MachineName ");
            query.Append(" )VALUES( @SlNo,@UserId,@UserName,@LoginTime,GetDate(),@LogoutTime,@IpAddress,@MachineName)");

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@SlNo", Type = DbType.Int64, Value = info.SlNo });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = info.UserId });
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = info.UserName });
            _inputParameters.Add(new Parameter { Name = "@LoginTime", Type = DbType.DateTime, Value = string.IsNullOrEmpty(info.LoginTime.ToString()) ? (object)DBNull.Value : info.LoginTime });
            _inputParameters.Add(new Parameter { Name = "@LogoutTime", Type = DbType.DateTime, Value = string.IsNullOrEmpty(info.LogoutTime.ToString()) ? (object)DBNull.Value : info.LogoutTime });
            _inputParameters.Add(new Parameter { Name = "@IpAddress", Type = DbType.String, Value = string.IsNullOrEmpty(info.IpAddress) ? (object)DBNull.Value : info.IpAddress });
            _inputParameters.Add(new Parameter { Name = "@MachineName", Type = DbType.String, Value = string.IsNullOrEmpty(info.MachineName) ? (object)DBNull.Value : info.MachineName });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);


        }

        public int CurrentLogInHistory(UserLoginInformation info)
        {

            var query = new StringBuilder();
            query.Append("Select Count(SlNo) From Security.UserLoginInformation");
            query.Append(" Where UserId = @UserId And IpAddress = @IpAddress And LogoutTime Is Null");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = info.UserId });
            _inputParameters.Add(new Parameter { Name = "@IpAddress", Type = DbType.String, Value = string.IsNullOrEmpty(info.IpAddress) ? (object)DBNull.Value : info.IpAddress });
            //_inputParameters.Add(new Parameter { Name = "@MachineName", Type = DbType.String, Value = string.IsNullOrEmpty(info.MachineName) ? (object)DBNull.Value : info.MachineName });


            return Convert.ToInt32(_dbContext.GetSingleString(query.ToString(), _inputParameters));


        }

        public int UpdateLoginInformation(UserLoginInformation info)
        {

            var query = new StringBuilder();
            query.Append("Update Security.UserLoginInformation SET UserName = @UserName,LogoutTime=@LogoutTime,IpAddress=@IpAddress,MachineName=@MachineName ");
            query.Append(" WHERE SlNo=@SlNo");

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@SlNo", Type = DbType.Int64, Value = info.SlNo });
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = info.UserName });
            _inputParameters.Add(new Parameter { Name = "@LoginTime", Type = DbType.DateTime, Value = string.IsNullOrEmpty(info.LoginTime.ToString()) ? (object)DBNull.Value : info.LoginTime });
            _inputParameters.Add(new Parameter { Name = "@LogoutTime", Type = DbType.DateTime, Value = string.IsNullOrEmpty(info.LogoutTime.ToString()) ? (object)DBNull.Value : info.LogoutTime });
            _inputParameters.Add(new Parameter { Name = "@IpAddress", Type = DbType.String, Value = string.IsNullOrEmpty(info.IpAddress) ? (object)DBNull.Value : info.IpAddress });
            _inputParameters.Add(new Parameter { Name = "@MachineName", Type = DbType.String, Value = string.IsNullOrEmpty(info.MachineName) ? (object)DBNull.Value : info.MachineName });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int UpdateCurrentlyLoggedinInformation(UserLoginInformation info)
        {

            var query = new StringBuilder();
            query.Append("Update Security.UserLoginInformation SET LogoutTime=@LogoutTime");
            query.Append(" WHERE UserId=@UserId And IpAddress = @IpAddress");

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = info.UserId });
            _inputParameters.Add(new Parameter { Name = "@LogoutTime", Type = DbType.DateTime, Value = string.IsNullOrEmpty(info.LogoutTime.ToString()) ? (object)DBNull.Value : info.LogoutTime });
            _inputParameters.Add(new Parameter { Name = "@IpAddress", Type = DbType.String, Value = string.IsNullOrEmpty(info.IpAddress) ? (object)DBNull.Value : info.IpAddress });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public Int64 GetNewLoginSl()
        {
            _query = "SELECT Max(SlNo) +1  FROM  Security.UserLoginInformation ";

            var value = _dbContext.GetSingleString(_query, _inputParameters);
            if (!string.IsNullOrEmpty(value))
                return Convert.ToInt64(value);
            return 1;
        }

        #endregion

        #region Wrong Login Information

        public int InsertWrongLoginInformation(WrongLoginInformation info)
        {

            var query = new StringBuilder();
            query.Append("INSERT INTO Security.WrongLoginInformation(UserName, LoginTime,IpAddress,MachineName,WrongLoginCounter ");
            query.Append(" )VALUES(@UserName,@LoginTime,@IpAddress,@MachineName,@WrongLoginCounter)");

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = info.UserName });
            _inputParameters.Add(new Parameter { Name = "@LoginTime", Type = DbType.DateTime, Value = string.IsNullOrEmpty(info.LoginTime.ToString()) ? (object)DBNull.Value : info.LoginTime });
            _inputParameters.Add(new Parameter { Name = "@IpAddress", Type = DbType.String, Value = string.IsNullOrEmpty(info.IpAddress) ? (object)DBNull.Value : info.IpAddress });
            _inputParameters.Add(new Parameter { Name = "@MachineName", Type = DbType.String, Value = string.IsNullOrEmpty(info.MachineName) ? (object)DBNull.Value : info.MachineName });
            _inputParameters.Add(new Parameter { Name = "@WrongLoginCounter", Type = DbType.Int32, Value = info.WrongLoginCounter });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);


        }

        #endregion




        public int GetTotalUserCoutByAppClientId(string appClientId)
        {
            _query = "select Count(*) from  Security.Users where Substring(AccessLevel,1,4)=@AppClientId";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@AppClientId", Type = DbType.String, Value = appClientId });
            return Convert.ToInt32(_dbContext.GetSingleString(_query, _inputParameters));
        }


        public void UserActivityTime(AppSession session)
        {
            _query = "update Security.UserLoginInformation set UpdatedUserActivityTime=GetDate() where UserId=@UserId and IpAddress=@IpAddress and LogoutTime is Null";
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = session.UserId });
            _inputParameters.Add(new Parameter { Name = "@IpAddress", Type = DbType.String, Value = session.IpAddress });
            _dbContext.ExecuteQuery(_query, _inputParameters);
        }
    }
}
