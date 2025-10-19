using Project.Core.Models.Security;
using System.Collections.Generic;
using Utility.Models;

namespace Project.Core.BLL.Security.Interfaces
{
    public interface IModuleManager
    {
        Message Create(Module module, AppSession appSession);
        Message Update(Module module, AppSession appSession);
        Message Delete(string moduleId);
        IEnumerable<Module> GetAll();
        //Module Get();
    }
}
