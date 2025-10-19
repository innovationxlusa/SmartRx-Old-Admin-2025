using Project.Core.Models.Security;

using System.Collections.Generic;
using Utility.Models;

namespace Project.Core.Data.Security.Interfaces
{
    public interface IModuleRepository
    {
        void Create(Module module, AppSession appSession);
        void Update(Module module, AppSession appSession);
        void Delete(string moduleId);
        IEnumerable<Module> GetAll();
    }
}
