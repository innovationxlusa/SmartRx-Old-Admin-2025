using System;
using System.Collections.Generic;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using Utility.BLL;
using Project.Core.Data.Security.Repositories;

namespace Project.Core.BLL.Security.Manager
{
    public class UserLogManager : BllCommon, IUserLogManager
    {
        private readonly IUserLogRepository _iUserLogRepository;

        public UserLogManager()
        {
            _iUserLogRepository = new UserLogRepository(_dbContext);
        }


        public int Create(string companyId, string userId, string screenCode, string operation, string method, string remarks, string ipAddress,string loginId)
        {
            try
            {
                _dbContext.Open();
                return _iUserLogRepository.Create(companyId, userId, screenCode, operation, method, remarks, ipAddress, loginId);
            }
            catch (Exception ex) {
                return 0;
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<UserLog> GetAll(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _iUserLogRepository.GetAll(companyId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<UserLog> GetAllByUserId(string companyId, string userId)
        {
            try
            {
                _dbContext.Open();
                return _iUserLogRepository.GetAllByUserId(companyId,userId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<UserLog> GetAllByScreenCode(string companyId, string screenCode)
        {
            try
            {
                _dbContext.Open();
                return _iUserLogRepository.GetAllByScreenCode(companyId, screenCode);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<UserLog> GetAllByDate(string companyId, string fromDate, string todate)
        {
            try
            {
                _dbContext.Open();
                return _iUserLogRepository.GetAllByDate(companyId, fromDate, todate);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }
        public IEnumerable<UserLog> GetAllOperation(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _iUserLogRepository.GetAllOperations(companyId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }
    }
}
