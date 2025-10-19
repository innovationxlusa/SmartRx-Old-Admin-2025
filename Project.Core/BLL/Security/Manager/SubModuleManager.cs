using Project.Core.BLL.Security.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using Utility.BLL;
using Utility.Models;

namespace Project.Core.BLL.Security.Manager
{
    public class SubModuleManager : BllCommon, ISubModuleManager
    {
        private readonly ISubModuleRepository _iSubModuelRepository;
        private readonly IScreenRepository _iScreenRepository;

        public SubModuleManager()
        {
            _iSubModuelRepository = new SubModuleRepository(_dbContext);
            _iScreenRepository = new ScreenRepository(_dbContext);
        }

        public Message Create(SubModule subModule, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public Message Update(SubModule subModule, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public Message Delete(string subModuleId)
        {
            throw new NotImplementedException();
        }

        public SubModule Get(string subModuleId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<SubModule> GetAll(string moduleId)
        {
            return _iSubModuelRepository.GetAll(moduleId);
        }

        public IEnumerable<SubModule> GetAllWithScreens(string moduleId)
        {
            var subModules = _iSubModuelRepository.GetAll(moduleId).ToList();
            foreach (var v in subModules)
            {
                v.Screens = _iScreenRepository.GetAll(v.SubModuleId).ToList();
            }

            return subModules;
        }
    }
}
