using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using Utility.Models;

namespace Project.Core.Data.Security.Repositories
{
    public class ModuleRepository : DataCommon, IModuleRepository
    {
        public ModuleRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void Create(Module module, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public void Update(Module module, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public void Delete(string moduleId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Module> GetAll()
        {
            var dt = _dbContext.GetDataTable("select ModuleId,ModuleName, NextScreenCode from [Security].Modules");

            foreach (DataRow row in dt.Rows)
            {
                yield return Module.ConvertToModule(row);
            }
        }
    }
}
