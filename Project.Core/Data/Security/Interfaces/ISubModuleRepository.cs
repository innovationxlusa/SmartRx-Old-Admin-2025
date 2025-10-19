using Project.Core.Models.Security;
using System.Collections.Generic;
using Utility.Models;

namespace Project.Core.Data.Security.Interfaces
{
    public interface ISubModuleRepository
    {
        void Create(SubModule subModule, AppSession appSession);
        void Update(SubModule subModule, AppSession appSession);
        void Delete(string subModuleId);
        SubModule Get(string subModuleId);
        IEnumerable<SubModule> GetAll(string moduleId);
    }
}
