using System;
using System.Data;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Utility.Interfaces;
using Utility.BLL;
using Utility.Models;
using Project.Core.Data.Security.Repositories;
using Utility.Data.Repositories;


namespace Project.Core.BLL.Security.Manager
{
    public class SecurityCommonReportManager:BllCommon,ISecurityCommonReportManager
    {
        private readonly ICommonReportRepository _iCommonReportRepository;
        private readonly IDateTimeRepository _iDateTimeRepository;

        public SecurityCommonReportManager()
        {
            _iCommonReportRepository = new CommonReportRepository(_dbContext);
            _iDateTimeRepository = new DateTimeRepository(_dbContext);
        }

        public DataTable GetUsersActivity(string companyId, string fromDate, string toDate, string userName, string moduleId, string subModuleId, string screenCode, string operation, AppSession appSession)
        {
            DataTable result;
            try
            {
                _dbContext.Open();

                result = _iCommonReportRepository.GetUserActivityDetails(companyId, fromDate,toDate,userName,moduleId,subModuleId,screenCode,operation,appSession);

            }
            catch (Exception ex)
            {
                result = null;
            }
            finally
            {
                _dbContext.Close();
            }
            return result;
        }


        public DataTable GetWrongLogInInformation(string companyId, string userName, string fromDate, string toDate, bool isWrongLogIn, AppSession session)
        {
            DataTable result;
            try
            {
                _dbContext.Open();

                result = _iCommonReportRepository.GetUserWrongLogInInfo(companyId, userName, fromDate, toDate, isWrongLogIn, session);

            }
            catch (Exception ex)
            {
                result = null;
            }
            finally
            {
                _dbContext.Close();
            }
            return result;
        }


        public DataTable GetUserList(string companyId, int roleId, AppSession session)
        {
            DataTable result;
            try
            {
                _dbContext.Open();

                result = _iCommonReportRepository.GetUserList(companyId, roleId, session);

            }
            catch (Exception ex)
            {
                result = null;
            }
            finally
            {
                _dbContext.Close();
            }
            return result;
        }
    }
    }

