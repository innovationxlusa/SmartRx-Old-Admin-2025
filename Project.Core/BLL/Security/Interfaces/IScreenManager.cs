using Project.Core.Models.Security;
using System.Collections.Generic;
using System.Data;
using Utility.Models;

namespace Project.Core.BLL.Security.Interfaces
{
    public interface IScreenManager
    {
        Message Create(Screen screen, AppSession appSession);
        Message Update(Screen screen, AppSession appSession);
        Message Delete(Screen screen, AppSession appSession);
        IEnumerable<Screen> GetAll();
        IEnumerable<Screen> GetAll(string subModeleId);
        IEnumerable<Screen> GetAll(string moduleId, string subModuleId);
        DataTable RoleWiseScreenPermission(int roleId, string companyId);
        IEnumerable<Screen> GetPermittedSelfServiceScreens(string appClientId,int selfServiceCategoryId);

        IEnumerable<Screen> GetAllSelfServiceScreens();

        bool CheckSelfServiceScreenAccess(string companyId, string employeeId, string userEmployeeId);
    }
}
