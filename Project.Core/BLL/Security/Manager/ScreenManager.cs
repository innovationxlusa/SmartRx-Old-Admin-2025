using Project.Core.BLL.Security.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using Utility.BLL;
using Utility.Models;


namespace Project.Core.BLL.Security.Manager
{
    public class ScreenManager : BllCommon, IScreenManager
    {
        private readonly IScreenRepository _iScreenRepository;

        public ScreenManager()
        {
            _iScreenRepository = new ScreenRepository(_dbContext);
        }


        public Message Create(Screen screen, AppSession appSession)
        {
            Message message;
            try
            {
                _dbContext.Open();
                _iScreenRepository.Create(screen, appSession);
                message = SetMessages.SetSuccessMessage();
            }          
            catch 
            {
                message = SetMessages.SetErrorMessage();
            }
            finally
            {
                _dbContext.Close();
            }
            return message;
        }

        public Message Update(Screen screen, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public Message Delete(Screen screen, AppSession appSession)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Screen> GetAll()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Screen> GetAll(string subModeleId)
        {
            return _iScreenRepository.GetAll(subModeleId);
        }

        public DataTable RoleWiseScreenPermission(int roleId, string companyId)
        {
            if (roleId > 0)
            {
                return _iScreenRepository.RoleWiseScreenPermission(roleId, companyId);
            }
            else {
                return _iScreenRepository.RoleWiseScreenPermission(companyId);
            }
        }

        public IEnumerable<Screen> GetAll(string moduleId, string subModuleId)
        {
            return _iScreenRepository.GetAll(moduleId, subModuleId);
        }


        public IEnumerable<Screen> GetPermittedSelfServiceScreens(string appClientId,int selfServiceCategoryId)
        {
            try
            {
                _dbContext.Open();
                return _iScreenRepository.PermittedSelfserviceScreens(appClientId, selfServiceCategoryId);

            }
            catch (Exception exception)
            {

                throw new Exception(exception.Message);
            }
            finally
            {
                _dbContext.Close();
            }
            
        }


        public IEnumerable<Screen> GetAllSelfServiceScreens()
        {
            try
            {
                _dbContext.Open();
                return _iScreenRepository.GetSelfServiceScreens();
            }
            catch (Exception exception)
            {

                throw new Exception(exception.Message);
            }
            finally
            {
                _dbContext.Close();
            }
        }


        public bool CheckSelfServiceScreenAccess(string companyId, string employeeId, string userEmployeeId)
        {
            try
            {
                _dbContext.Open();
                return _iScreenRepository.CheckSelfServiceScreenAccess(companyId, employeeId, userEmployeeId);
            }
            catch (Exception exception)
            {

                throw new Exception(exception.Message);
            }
            finally
            {
                _dbContext.Close();
            }
        }
    }
}
