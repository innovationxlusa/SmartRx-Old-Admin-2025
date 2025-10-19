using Project.Core.BLL.Security.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using System;
using System.Collections.Generic;
using Utility.BLL;
using Utility.Models;

namespace Project.Core.BLL.Security.Manager
{
    public class ModuleManager : BllCommon, IModuleManager
    {

        private readonly IModuleRepository _iModuleRepository;


        public ModuleManager()
        {
            _iModuleRepository = new ModuleRepository(_dbContext);
        }

        public Message Create(Models.Security.Module module, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public Message Update(Models.Security.Module module, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public Message Delete(string moduleId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Models.Security.Module> GetAll()
        {
            return _iModuleRepository.GetAll();
        }
    }
}
