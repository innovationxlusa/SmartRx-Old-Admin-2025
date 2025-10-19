using System.Text;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Utility.Models;

namespace Project.Core.Data.Security.Repositories
{
    public class ScreenRepository : DataCommon, IScreenRepository
    {
        public ScreenRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void Create(Screen screen, AppSession appSession)
        {
            _query = "INSERT INTO [Security].Screen (ScreenCode, ScreenName, SubModuleId, Scope, URL, ParentScreenCode, Description, IsRequiredForApproval, IsFinancialScreen, SetDate, UserId) VALUES  ((select RIGHT('00000'+Convert(varchar,Isnull(Max(Convert(Integer, Right(ScreenCode,5))),0)+1),5) from [Security].Screen),@ScreenName, @SubModuleId, @Scope, @URL, @ParentScreenCode, @Description, @IsRequiredForApproval, @IsFinancialScreen, GetDate(), @UserId)";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@ScreenName", Type = DbType.String, Value = screen.ScreenName });
            _inputParameters.Add(new Parameter { Name = "@SubModuleId", Type = DbType.String, Value = screen.SubModuleId });
            _inputParameters.Add(new Parameter { Name = "@Scope", Type = DbType.Int32, Value = screen.Scope });
            _inputParameters.Add(new Parameter { Name = "@URL", Type = DbType.String, Value = screen.URL });
            _inputParameters.Add(new Parameter { Name = "@ParentScreenCode", Type = DbType.String, Value = screen.ParentScreenCode });
            _inputParameters.Add(new Parameter { Name = "@Description", Type = DbType.String, Value = screen.Description });
            _inputParameters.Add(new Parameter { Name = "@IsRequiredForApproval", Type = DbType.Boolean, Value = screen.IsRequiredForApproval });
            _inputParameters.Add(new Parameter { Name = "@IsFinancialScreen", Type = DbType.Boolean, Value = screen.IsFinancialScreen });
            //_inputParameters.Add(new Parameter { Name = "@Manager", Type = DbType.String, Value = screen.Manager });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });

            _dbContext.ExecuteQuery(_query, _inputParameters);
        }

        public void Update(Screen screen, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public void Delete(Screen screen, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Screen> GetAll()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Screen> GetAll(string subModeleId)
        {
            _inputParameters.Clear();
           
            _inputParameters.Add(new Parameter { Name = "@SubModuleId", Type = DbType.String, Value = subModeleId });

            var dt = _dbContext.GetDataTable("SELECT ScreenCode, ScreenName, SubModuleId, Scope, URL, ParentScreenCode, Description, IsRequiredForApproval, IsFinancialScreen,IsSelfServiceScreen, Manager FROM  [Security].Screen Where SubModuleId=@SubModuleId", _inputParameters);

            return from DataRow row in dt.Rows select Screen.ConvertToScreen(row);
        }


        public IEnumerable<Screen> GetAll(int roleId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = roleId });

            var dt = _dbContext.GetDataTable("SELECT S.ScreenCode, S.ScreenName, S.SubModuleId, S.URL, SUBSTRING(ISNULL(Rsp.AccessRight,'0000'),1,1) [Create],SUBSTRING(ISNULL(Rsp.AccessRight,'0000'),2,1)  [Read],SUBSTRING(ISNULL(Rsp.AccessRight,'0000'),3,1)  [Update],SUBSTRING(ISNULL(Rsp.AccessRight,'0000'),4,1)  [Delete] FROM   Security.Screen S INNER JOIN Security.RoleWiseScreenPermission Rsp ON S.ScreenCode = Rsp.ScreenCode Where Rsp.AccessRight!='0000'  And Rsp.RoleId=@RoleId", _inputParameters);

            return from DataRow row in dt.Rows select Screen.ConvertToScreen(row);
        }

        public DataTable RoleWiseScreenPermission(int roleId, string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@RoleId", Type = DbType.Int32, Value = roleId });
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });

            const string query = @" SELECT 
                                    ur.RoleName
                                    ,m.ModuleName
                                    ,sm.SubModuleName 
                                    ,rws.ScreenCode
                                    ,s.ScreenName
                                    ,CASE WHEN SUBSTRING(rws.AccessRight,1,1)='1' THEN N'✓' ELSE N'✕' END [Create] 
                                    ,CASE WHEN SUBSTRING(rws.AccessRight,2,1)='1' THEN N'✓' ELSE N'✕' END  [Read] 
                                    ,CASE WHEN SUBSTRING(rws.AccessRight,3,1)='1' THEN N'✓' ELSE N'✕' END  [Update]
                                    ,CASE WHEN SUBSTRING(rws.AccessRight,4,1)='1' THEN N'✓' ELSE N'✕' END  [Delete]
                                    FROM
                                    Security.RoleWiseScreenPermission rws
                                    INNER JOIN Security.UserRoles ur on rws.RoleId=ur.RoleID
                                    INNER JOIN Security.Screen s on rws.ScreenCode=s.ScreenCode
                                    INNER JOIN Security.SubModules sm on s.ModuleId=sm.ModuleId AND s.SubModuleId=sm.SubModuleId
                                    INNER JOIN Security.Modules m on sm.ModuleId=m.ModuleId
                                    WHERE rws.CompanyID=@CompanyID AND rws.RoleId=@RoleId
                                    ORDER BY ur.RoleName, m.ModuleName, sm.SubModuleName, s.ScreenName";

            return _dbContext.GetDataTable(query, _inputParameters);
        }

        public DataTable RoleWiseScreenPermission(string companyId)
        {
            _inputParameters.Clear();            
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });

            const string query = @" SELECT 
                                    ur.RoleName
                                    ,m.ModuleName
                                    ,sm.SubModuleName 
                                    ,rws.ScreenCode
                                    ,s.ScreenName
                                    ,CASE WHEN SUBSTRING(rws.AccessRight,1,1)='1' THEN N'✓' ELSE N'✕' END [Create] 
                                    ,CASE WHEN SUBSTRING(rws.AccessRight,2,1)='1' THEN N'✓' ELSE N'✕' END  [Read] 
                                    ,CASE WHEN SUBSTRING(rws.AccessRight,3,1)='1' THEN N'✓' ELSE N'✕' END  [Update]
                                    ,CASE WHEN SUBSTRING(rws.AccessRight,4,1)='1' THEN N'✓' ELSE N'✕' END  [Delete]
                                    FROM
                                    Security.RoleWiseScreenPermission rws
                                    INNER JOIN Security.UserRoles ur on rws.RoleId=ur.RoleID
                                    INNER JOIN Security.Screen s on rws.ScreenCode=s.ScreenCode
                                    INNER JOIN Security.SubModules sm on s.ModuleId=sm.ModuleId AND s.SubModuleId=sm.SubModuleId
                                    INNER JOIN Security.Modules m on sm.ModuleId=m.ModuleId
                                    WHERE rws.CompanyID= @CompanyID
                                    ORDER BY ur.RoleName, m.ModuleName, sm.SubModuleName, s.ScreenName";

            return _dbContext.GetDataTable(query, _inputParameters);
        }


        public IEnumerable<Screen> GetAll(string moduleId, string subModuleId)
        {
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@SubModuleId", Type = DbType.String, Value = subModuleId });
            _inputParameters.Add(new Parameter { Name = "@ModuleId", Type = DbType.String, Value = moduleId });
            var dt = _dbContext.GetDataTable("SELECT ScreenCode, ScreenName, SubModuleId, Scope, URL, ParentScreenCode, Description, IsRequiredForApproval, IsFinancialScreen,IsSelfServiceScreen, Manager FROM  [Security].Screen Where ModuleId=@ModuleId and SubModuleId like @SubModuleId", _inputParameters);

            return from DataRow row in dt.Rows select Screen.ConvertToScreen(row);
        }

        public IEnumerable<Screen> PermittedSelfserviceScreens(string appClientId,int selfServiceCategoryId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@AppClientId", Type = DbType.String, Value = appClientId });
            _inputParameters.Add(new Parameter { Name = "@SelfServiceCategoryId", Type = DbType.String, Value = selfServiceCategoryId });
            var dt = _dbContext.GetDataTable("SELECT s.ScreenCode, ScreenName, SubModuleId, Scope, URL, ParentScreenCode, Description, IsRequiredForApproval, IsFinancialScreen,IsSelfServiceScreen, Manager FROM  [Security].Screen s inner join Security.SelfServiceCategoryWiseScreen sscs on sscs.ScreenCode=s.ScreenCode where sscs.AppClientId=@AppClientId and sscs.CategoryId=@SelfServiceCategoryId", _inputParameters);
            return from DataRow row in dt.Rows select Screen.ConvertToScreen(row);
        }


        public IEnumerable<Screen> GetSelfServiceScreens()
        {
            _inputParameters.Clear();

            var dt = _dbContext.GetDataTable("SELECT ScreenCode, ScreenName, SubModuleId, Scope, URL, ParentScreenCode, Description, IsRequiredForApproval, IsFinancialScreen,IsSelfServiceScreen, Manager FROM  [Security].Screen Where IsSelfServiceScreen=1", _inputParameters);

            return from DataRow row in dt.Rows select Screen.ConvertToScreen(row);
        }

         public Screen Get(string screenCode)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@ScreenCode", Type = DbType.String, Value = screenCode });
            var dt = _dbContext.GetDataTable("SELECT ScreenCode, ScreenName, SubModuleId, Scope, URL, ParentScreenCode, Description, IsRequiredForApproval, IsFinancialScreen,IsSelfServiceScreen, Manager FROM  [Security].Screen Where ScreenCode=@ScreenCode", _inputParameters);
             if (dt.Rows.Count>0)
                return  Screen.ConvertToScreen(dt.Rows[0]);
             return null;
        }


         public bool IsSelfServiceScreen(string code)
         {
             _inputParameters.Clear();
             _inputParameters.Add(new Parameter { Name = "@ScreenCode", Type = DbType.String, Value = code });
             return Convert.ToBoolean(_dbContext.GetSingleString("if exists(select * from Security.Screen where ScreenCode=@ScreenCode and IsSelfServiceScreen=1) begin select 'True' end else Select 'False'", _inputParameters));
            
         }


         public bool CheckSelfServiceScreenAccess(string companyId, string employeeId, string userEmployeeId)
         {
              _inputParameters.Clear();
              _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
              _inputParameters.Add(new Parameter { Name = "@EmployeeID", Type = DbType.String, Value = employeeId });
              _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userEmployeeId });
              var dt = _dbContext.GetDataTable("Declare @Access  bit exec [Employee].[SP_ForAccessSelfServiceScreen] @CompanyID,@EmployeeID,@UserId,@Access output select @Access", _inputParameters);
              return Convert.ToBoolean(dt.Rows[0][0]);
         }


         public string GetModuleAndSubModuleIdByScreenCode(string screenCode)
         {
             _inputParameters.Clear();
             _inputParameters.Add(new Parameter { Name = "@ScreenCode", Type = DbType.String, Value = screenCode });
             return _dbContext.GetSingleString("select ModuleId+SubModuleId from Security.Screen where ScreenCode=@ScreenCode", _inputParameters);
         }
    }
}
