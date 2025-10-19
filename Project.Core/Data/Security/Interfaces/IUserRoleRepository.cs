using Project.Core.Models.Security;
using System.Collections.Generic;
using Utility.Models;

namespace Project.Core.Data.Security.Interfaces
{
    public interface IUserRoleRepository
    {
        void Create(UserRole userRole, AppSession appSession);
        void Update(UserRole userRole, AppSession appSession);
        string Delete(string companyId, int userRole);
        IEnumerable<UserRole> GetAll(string companyId);
        UserRole Get(string companyId, int userRole);
        UserRole GetRoleByUserId(string userId);
        UserRole GetByName(string companyId, string roleName);
        IEnumerable<Module> GetPermittedModules(string appClientId);
        IEnumerable<SubModule> GetPermittedSubModules(string appClientId);
        IEnumerable<Screen> GetUserRoleWiseScreens(string appClientId, int roleId, string companyId,string moduleId = "*", string subModuleId = "*");
        int PerformAuditRole(string companyId, int roleId, string modifiedUser, string aduitFlag);

        int SaveUserRoleWiseScreenPermission(int roleId, string companyId, string accessRight, string screenCode,AppSession session);
        int UpdateUserRoleWiseScreenPermission(int roleId, string companyId, string accessRight, string screenCode, AppSession session);
        int PerformAudit(string companyId, int roleId, string screenCode, string modifiedUser, string aduitFlag);

        IEnumerable<RoleWiseScreenPermission> GetRoleWiseScreenPermissions(int roleId);
        ScreenPermission GetRoleWiseScreenPermission(int roleId, string screenCode);
        bool IsOnlySelfServiceRole(int roleId);
        bool IsOnlySelfServiceUserRole(string companyId, int roleId);
    }
}
