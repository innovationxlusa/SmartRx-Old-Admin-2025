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
    public class ClientCompanyManager : BllCommon, IClientCompanyManager
    {
        private readonly IClientCompanyRepository _iClientCompanyRepository;


        public ClientCompanyManager()
        {
            _iClientCompanyRepository = new ClientCompanyRepository(_dbContext);
        }

        public ClientCompany Get(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _iClientCompanyRepository.Get(companyId);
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

        public IEnumerable<ClientCompany> GetAll()
        {
            try
            {
                _dbContext.Open();
                return _iClientCompanyRepository.GetAll();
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

        public IEnumerable<ClientCompany> GetAll(string appClientId)
        {
            try
            {
                _dbContext.Open();
                return _iClientCompanyRepository.GetAll(appClientId);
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
