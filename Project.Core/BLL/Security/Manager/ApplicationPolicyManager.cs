using Project.Core.BLL.Security.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using Project.Core.Models.Security;
using System;
using Utility.BLL;

namespace Project.Core.BLL.Security.Manager
{
    public class ApplicationPolicyManager : BllCommon, IApplicationPolicyManager
    {
        private readonly IApplicationPolicyRepository _iApplicationPolicyRepository;

        public ApplicationPolicyManager()
        {
            _iApplicationPolicyRepository = new ApplicationPolicyRepository(_dbContext);
        }


        public ApplicationPolicy Get(string clientId)
        {
            try
            {
                _dbContext.Open();
                return _iApplicationPolicyRepository.Get(clientId);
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
