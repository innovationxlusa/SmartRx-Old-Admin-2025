using Project.Core.BLL.Security.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using Utility.BLL;

namespace Project.Core.BLL.Security.Manager
{
    public class ApplicationClientWiseProcessManager:BllCommon,IApplicationClientWiseProcessManager
    {
        private readonly IApplicationClientWiseProcessRepository _iApplicationClientWiseProcessRepository;

        public ApplicationClientWiseProcessManager()
        {
            _iApplicationClientWiseProcessRepository = new ApplicationClientWiseProcessRepository(_dbContext);
        }

        public IEnumerable<ApplicationClientWiseProcess> GetAllByAppClientId(string appClientId)
        {
            try
            {
                _dbContext.Open();
                return _iApplicationClientWiseProcessRepository.GetAllByAppClientId(appClientId);
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _dbContext.Close();
            }
        }
           

    }
}
