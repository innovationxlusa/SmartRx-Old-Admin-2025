using Project.Core.Models.Security;
using System.Collections.Generic;
using Utility.Models;

namespace Project.Core.BLL.Security.Interfaces
{
    public interface IUserRoleManager
    {
        Message Create(UserRole userRole, AppSession appSession);
        Message Update(UserRole userRole, AppSession appSession);
        Message Delete(string companyId, int userRole);
        IEnumerable<UserRole> GetAll(string companyId);
        UserRole Get(string companyId, int userRole);
        UserRole GetByName(string companyId, string roleName);
        IEnumerable<Module> GetPermittedModules(string appClientId);
        IEnumerable<SubModule> GetPermittedSubModules(string appClientId);

        IEnumerable<Screen> GetUserRoleWiseScreens(string appClientId, int roleId, string companyId,
            string moduleId = "*", string subModuleId = "*");

        Message SaveUserRoleWiseScreenPermission(int roleId, string companyId, bool create, bool read, bool update, bool delete,
            string screenCode, AppSession session);

        IEnumerable<RoleWiseScreenPermission> GetRoleWiseScreenPermissions(int roleId);
        ScreenPermission GetRoleWiseScreenPermission(int roleId, ScreenList screen);
        ScreenPermission GetRoleWiseScreenPermission(AppSession session, ScreenList screen);
        bool IsOnlySelfServiceRole(int roleId);
    }
}
