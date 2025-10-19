using Project.Core.Models.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.Data.Common.Interfaces
{
    public interface IDashboardRepository
    {
        IEnumerable<UploadedPrescriptions> GetUploadedPrescriptions(AppSession session);
        DashboardData GetDashboardData(AppSession session);
        IEnumerable<DashboardChart> GetDashboardChartData(string type);
        IEnumerable<UploadedPrescriptions> GetUploadedPrescriptionsForModification(AppSession session);
    }
}
