using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Utility.Models;

namespace Project.Core.Data.Security.Repositories
{
    public class SubModuleRepository : DataCommon, ISubModuleRepository
    {
        public SubModuleRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void Create(SubModule subModule, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public void Update(SubModule subModule, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public void Delete(string subModuleId)
        {
            throw new NotImplementedException();
        }

        public SubModule Get(string subModuleId)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<SubModule> GetAll(string moduleId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@ModuleId", Type = DbType.String, Value = moduleId });

            var dt = _dbContext.GetDataTable("select SubModuleId, ModuleId, SubModuleName, NextScreenCode  from [Security].SubModules Where ModuleId=@ModuleId", _inputParameters);

            return from DataRow row in dt.Rows select SubModule.ConvertToSubModule(row);
        }
    }
}
