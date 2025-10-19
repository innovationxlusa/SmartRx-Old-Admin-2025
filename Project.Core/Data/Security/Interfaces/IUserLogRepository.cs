using System.Collections.Generic;
using Project.Core.Models.Security;
using Utility.Models;

namespace Project.Core.Data.Security.Interfaces
{
    public interface IUserLogRepository
    {
        int Create(string companyId,string userId,string screenCode,string operation,string method, string remarks,string ipAddress,string loginId);
        int Create(int screenCode, string operation, string method, string remarks,AppSession appSession);
        IEnumerable<UserLog> GetAll(string companyId);
        IEnumerable<UserLog> GetAllByUserId(string companyId,string userId);
        IEnumerable<UserLog> GetAllByScreenCode(string companyId, string screenCode);
        IEnumerable<UserLog> GetAllByDate(string companyId, string fromDate,string todate);
        IEnumerable<UserLog> GetAllOperations(string companyId);

        void UpdateUsersActivity(AppSession session);
    }
}
