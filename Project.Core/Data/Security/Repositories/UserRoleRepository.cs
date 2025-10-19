using System.Net;
using System.Web;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Utility.Data.Repositories;
using Utility.Models;


namespace Project.Core.Data.Security.Repositories
{
	public class UserRoleRepository : DataCommon, IUserRoleRepository
	{

		public UserRoleRepository(DbContext dbContext)
		{
			_dbContext = dbContext;
		}

		public void Create(UserRole userRole, AppSession appSession)
		{
            _query = "INSERT INTO Security.UserRoles (CompanyID,RoleName,RoleDescription,IsSelfService,SetDate, UserId) VALUES (@CompanyID,@RoleName,@RoleDescription,@IsSelfService,GetDate(),@UserId)";

			_inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = userRole.CompanyID });
			_inputParameters.Add(new Parameter { Name = "@RoleName", Type = DbType.String, Value = userRole.RoleName });
			_inputParameters.Add(new Parameter { Name = "@RoleDescription", Type = DbType.String, Value = string.IsNullOrEmpty(userRole.RoleDescription) ? (object)DBNull.Value : userRole.RoleDescription });
			_inputParameters.Add(new Parameter { Name = "@IsSelfService", Type = DbType.Boolean, Value = userRole.IsSelfService });
			_inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });

			_dbContext.ExecuteQuery(_query, _inputParameters);
		}

		public void Update(UserRole userRole, AppSession appSession)
		{
			_query = "UPDATE [Security].UserRoles SET CompanyID=@CompanyID,RoleName=@RoleName,RoleDescription =@RoleDescription,IsSelfService=@IsSelfService WHERE RoleID=@RoleID";

			_inputParameters.Clear();
			_inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = userRole.CompanyID });
			_inputParameters.Add(new Parameter { Name = "@RoleName", Type = DbType.String, Value = userRole.RoleName });
			_inputParameters.Add(new Parameter { Name = "@RoleDescription", Type = DbType.String, Value = string.IsNullOrEmpty(userRole.RoleDescription) ? (object)DBNull.Value : userRole.RoleDescription });
			_inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });
			_inputParameters.Add(new Parameter { Name = "@IsSelfService", Type = DbType.Boolean, Value = userRole.IsSelfService });
			_inputParameters.Add(new Parameter { Name = "@RoleID", Type = DbType.Int32, Value = userRole.RoleId });

			_dbContext.ExecuteQuery(_query, _inputParameters);
		}

		public string Delete(string companyId, int userRole)
		{
            try
            {
                _query = "Delete from Security.UserRoles where CompanyID=@CompanyID AND RoleID=@RoleID";
                _inputParameters.Clear();
                _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
                _inputParameters.Add(new Parameter { Name = "@RoleID", Type = DbType.Int32, Value = userRole });
                _dbContext.ExecuteQuery(_query, _inputParameters);
                return "User Role Deleted Successfully";
            }
            catch
            {
                return "This role already in use";
            }			

		}

        public UserRole Get(string companyId, int userRole)
		{
            _query = "SELECT * FROM Security.UserRoles WHERE CompanyID=@CompanyID AND RoleID=@RoleID";

			_inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@RoleID", Type = DbType.Int32, Value = userRole });
			var dt = _dbContext.GetDataTable(_query, _inputParameters);

			return UserRole.ConvertToUserRole(dt.Rows[0]);
		}

		public UserRole GetRoleByUserId(string userId)
		{
			_query = "SELECT * FROM [Security].UserRoles WHERE RoleID= (Select RoleId from Settings.Users Where UserId =@UserId)";

			_inputParameters.Clear();
			_inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userId });
			var dt = _dbContext.GetDataTable(_query, _inputParameters);

			return UserRole.ConvertToUserRole(dt.Rows[0]);
		}


		public UserRole GetByName(string CompanyID, string roleName)
		{
			_query = "SELECT * FROM [Security].UserRoles WHERE RoleName=@RoleName AND CompanyID=@CompanyID";

			_inputParameters.Clear();
			_inputParameters.Add(new Parameter { Name = "@RoleName", Type = DbType.String, Value = roleName });
			_inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = CompanyID });
			var dt = _dbContext.GetDataTable(_query, _inputParameters);
			if (dt.Rows.Count > 0)
				return UserRole.ConvertToUserRole(dt.Rows[0]);
			return null;
		}
        
		public IEnumerable<UserRole> GetAll(string companyId)
		{
			_inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "CompanyID", Type = DbType.String, Value = companyId });
			var dt = _dbContext.GetDataTable("SELECT * FROM [Security].UserRoles WHERE CompanyID=@CompanyID", _inputParameters);

			return from DataRow row in dt.Rows select UserRole.ConvertToUserRole(row);
		}

		public IEnumerable<Module> GetPermittedModules(string appClientId)
		{
			_inputParameters.Clear();
			_inputParameters.Add(new Parameter { Name = "@AppClientId", Type = DbType.String, Value = appClientId });
            var dt = _dbContext.GetDataTable("Select ModuleID,ModuleName From Security.Modules", _inputParameters);
			return from DataRow row in dt.Rows select Module.ConvertToModule(row);
		}

		public IEnumerable<SubModule> GetPermittedSubModules(string appClientId)
		{
			_inputParameters.Clear();
			_inputParameters.Add(new Parameter { Name = "@AppClientId", Type = DbType.String, Value = appClientId });
            var dt = _dbContext.GetDataTable("Select ModuleId+SubModuleId SubModuleId,SubModuleName,ModuleId From Security.SubModules", _inputParameters);
			return from DataRow row in dt.Rows select SubModule.ConvertToSubModule(row);
		}

		public IEnumerable<Screen> GetUserRoleWiseScreens(string appClientId, int roleId, string companyId, string moduleId, string subModuleId)
		{
			_inputParameters.Clear();
			_inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = appClientId });
			_inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = roleId });
            _inputParameters.Add(new Parameter { Name = "@ModuleId", Type = DbType.String, Value = string.IsNullOrEmpty(moduleId) ? "%" : moduleId });
            _inputParameters.Add(new Parameter { Name = "@SubModuleId", Type = DbType.String, Value = string.IsNullOrEmpty(subModuleId) ? "%" : subModuleId });
			
			var dt = _dbContext.GetData("[Security].[GetScreenPermissions]", _inputParameters);

			return from DataRow row in dt.Rows select Screen.ConvertToScreen(row);
		}

		public int SaveUserRoleWiseScreenPermission(int roleId, string companyId, string accessRight, string screenCode, AppSession session)
		{
			_inputParameters.Clear();
			const string query = "INSERT INTO Security.RoleWiseScreenPermission (RoleId, CompanyID, ScreenCode, AccessRight, SetDate, UserId) VALUES  (@RoleId, @CompanyId, @ScreenCode, @AccessRight, GetDate(), @UserId)";

			_inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = roleId });
			_inputParameters.Add(new Parameter { Name = "@CompanyId", Type = DbType.String, Value = companyId });
			_inputParameters.Add(new Parameter { Name = "@ScreenCode", Type = DbType.String, Value = screenCode });
			_inputParameters.Add(new Parameter { Name = "@AccessRight", Type = DbType.String, Value = accessRight });
			_inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = session.UserId });


			return _dbContext.ExecuteQuery(query, _inputParameters);

		}


		public int UpdateUserRoleWiseScreenPermission(int roleId, string companyId, string accessRight, string screenCode, AppSession session)
		{
			_inputParameters.Clear();
			const string query = "UPDATE Security.RoleWiseScreenPermission SET AccessRight=@AccessRight WHERE RoleId=@RoleId AND ScreenCode=@ScreenCode AND CompanyID=@CompanyId ";

			_inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = roleId });
			_inputParameters.Add(new Parameter { Name = "@CompanyId", Type = DbType.String, Value = companyId });
			_inputParameters.Add(new Parameter { Name = "@ScreenCode", Type = DbType.String, Value = screenCode });
			_inputParameters.Add(new Parameter { Name = "@AccessRight", Type = DbType.String, Value = accessRight });
			_inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = session.UserId });


			return _dbContext.ExecuteQuery(query, _inputParameters);

		}


		public int PerformAudit(string CompanyID, int roleId, string screenCode, string modifiedUser, string aduitFlag)
		{
			const string whereClause = "  WHERE RoleId=@RoleId AND ScreenCode=@ScreenCode AND CompanyID=@CompanyId ";
			_inputParameters.Clear();
			_inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = roleId });
			_inputParameters.Add(new Parameter { Name = "@CompanyId", Type = DbType.String, Value = CompanyID });
			_inputParameters.Add(new Parameter { Name = "@ScreenCode", Type = DbType.String, Value = screenCode });

			return new AuditEntryRepository(_dbContext).InsertsIntoAuditTable("Security.RoleWiseScreenPermission", "Security.RoleWiseScreenPermission_ChangeLog", whereClause, _inputParameters, modifiedUser, aduitFlag);
		}

		public int PerformAuditRole(string CompanyID, int roleId, string modifiedUser, string aduitFlag)
		{
			const string whereClause = " WHERE RoleId=@RoleId AND CompanyID=@CompanyID ";
			_inputParameters.Clear();
			_inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = roleId });
			_inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = CompanyID });


			return new AuditEntryRepository(_dbContext).InsertsIntoAuditTable("Security.UserRoles", "Security.UserRoles_ChangeLog", whereClause, _inputParameters, modifiedUser, aduitFlag);
		}


		public IEnumerable<RoleWiseScreenPermission> GetRoleWiseScreenPermissions(int roleId)
		{

			var condition = string.Empty;
		    var session = CurrentSession.GetCurrentSession();
            bool isOnlySelftServiceRole = new UserRoleRepository(_dbContext).IsOnlySelfServiceUserRole(session.CompanyID, roleId);

            _query = "Exec [Configuration].[UserPermittedScreen] @RoleId";

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = roleId });

            var dt = _dbContext.GetDataTable(_query.ToString(), _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select RoleWiseScreenPermission.ConvertToRoleWiseScreenPermission(row);
            return null;

			//return _dbContext._connection.Query<RoleWiseScreenPermission>(_query, new { RoleId = roleId});
		}


		public ScreenPermission GetRoleWiseScreenPermission(int roleId, string screenCode)
		{
			_query = "Select ScreenCode,AccessRight from Security.RoleWiseScreenPermission R Where R.RoleId=@RoleId AND R.ScreenCode = @ScreenCode";
			_inputParameters.Clear();
			_inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.String, Value = roleId });
			_inputParameters.Add(new Parameter { Name = "@ScreenCode", Type = DbType.String, Value = screenCode });
			var dt = _dbContext.GetDataTable(_query, _inputParameters);
			return dt.Rows.Count > 0 ? RoleWiseScreenPermission.ConvertToScreenPermission(dt.Rows[0]) : null;
		}

		public bool IsOnlySelfServiceRole(int roleId)
		{
			_query = @"IF EXISTS(select * from Security.RoleWiseScreenPermission RWSP INNER JOIN Security.Screen S ON RWSP.ScreenCode = S.ScreenCode 
						WHERE S.IsSelfServiceScreen = 0 AND RWSP.AccessRight != '0000' AND RWSP.RoleId = @RoleId) SELECT 0 ELSE  SELECT 1";
			_inputParameters.Clear();
			_inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.String, Value = roleId });
			var val = _dbContext.GetSingleString(_query, _inputParameters);
			return val != "0";
		}

        public bool IsOnlySelfServiceUserRole(string CompanyID,int roleId)
        {
            _query = "select IsSelfService from Security.UserRoles where CompanyID=@CompanyID and RoleId=@RoleId";
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = CompanyID });
            _inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.String, Value = roleId });
            return  Convert.ToBoolean(_dbContext.GetSingleString(_query, _inputParameters));
        }

	}
}
