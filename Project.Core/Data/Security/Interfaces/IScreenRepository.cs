using Project.Core.Models.Security;
using System.Collections.Generic;
using System.Data;
using Utility.Models;

namespace Project.Core.Data.Security.Interfaces
{
    public interface IScreenRepository
    {
        void Create(Screen screen, AppSession appSession);
        void Update(Screen screen, AppSession appSession);
        void Delete(Screen screen, AppSession appSession);
        IEnumerable<Screen> GetAll();
        IEnumerable<Screen> GetAll(string subModeleId);
        DataTable RoleWiseScreenPermission(int roleId, string companyId);
        DataTable RoleWiseScreenPermission(string companyId);
        IEnumerable<Screen> GetAll(string moduleId, string subModuleId);
        IEnumerable<Screen> PermittedSelfserviceScreens(string appClientId,int selfServiceCategoryId);
        IEnumerable<Screen> GetSelfServiceScreens();
        bool IsSelfServiceScreen(string code);
        bool CheckSelfServiceScreenAccess(string companyId, string employeeId, string userId);

        string GetModuleAndSubModuleIdByScreenCode(string ScreenCode);
    }
}
