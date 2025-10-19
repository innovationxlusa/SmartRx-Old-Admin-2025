using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.BLL.Security.Interfaces
{
    public interface ISecurityCommonReportManager
    {
        DataTable GetUsersActivity(string companyId, string fromDate, string toDate, string userName, string moduleId,
            string subModuleId, string screenCode, string operation, AppSession appSession);

        DataTable GetWrongLogInInformation(string companyId, string userName, string fromDate, string toDate, bool isWrongLogin, AppSession session);

        DataTable GetUserList(string companyId, int roleId, AppSession session);
    }
}
