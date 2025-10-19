using System.Data;
using Utility.Models;

namespace Project.Core.Data.Security.Interfaces
{
    public interface ICommonReportRepository
    {
        DataTable GetUserActivityDetails(string companyId, string fromDate, string toDate, string userName, string moduleId, string subModuleId, string screenCode, string operation, AppSession appSession);

        DataTable GetUserWrongLogInInfo(string companyId, string userName, string fromDate, string toDate, bool isWrongLogin, AppSession session);

        DataTable GetUserList(string companyId, int roleId, AppSession session);
    }
}
