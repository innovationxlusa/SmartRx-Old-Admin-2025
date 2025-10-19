using Project.Core.Models.Security;
using System.Collections.Generic;
using Utility.Models;

namespace Project.Core.BLL.Security.Interfaces
{
    public interface ISubModuleManager
    {
        Message Create(SubModule subModule, AppSession appSession);
        Message Update(SubModule subModule, AppSession appSession);
        Message Delete(string subModuleId);
        SubModule Get(string subModuleId);
        IEnumerable<SubModule> GetAll(string moduleId);
        IEnumerable<SubModule> GetAllWithScreens(string moduleId);
    }
}
