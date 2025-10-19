using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using Project.Core.BLL.Common.Interfaces;
using Project.Core.Data.Common.Interfaces;
using Project.Core.Data.Common.Repositories;
using Utility.BLL;
using Utility.Models;
using Project.Core.Models.Common;

namespace Project.Core.BLL.Common.Manager
{
    public class DashboardManager:BllCommon,IDashboardManager
    {
        public readonly IDashboardRepository _iDashboardRepository;
        public DashboardManager()
        {
            _iDashboardRepository = new DashboardRepository(_dbContext);
        }

        public IEnumerable<UploadedPrescriptions> GetUploadedPrescriptions(AppSession session)
        {
            try
            {
                _dbContext.Open();
                return _iDashboardRepository.GetUploadedPrescriptions(session);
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

        public IEnumerable<UploadedPrescriptions> GetUploadedPrescriptionsForModification(AppSession session)
        {
            try
            {
                _dbContext.Open();
                return _iDashboardRepository.GetUploadedPrescriptionsForModification(session);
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

        public DashboardData GetDashboardData(AppSession session)
        {
            try
            {
                _dbContext.Open();
                return _iDashboardRepository.GetDashboardData(session);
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

        public IEnumerable<DashboardChart> GetDashboardChartData(string type)
        {
            try
            {
                _dbContext.Open();
                return _iDashboardRepository.GetDashboardChartData(type);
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
