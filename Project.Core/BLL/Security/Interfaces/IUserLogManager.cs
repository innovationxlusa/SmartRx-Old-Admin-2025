using System.Collections.Generic;
using Project.Core.Models.Security;

namespace Project.Core.BLL.Security.Interfaces
{
    public interface IUserLogManager
    {
        int Create(string companyId, string userId, string screenCode, string operation, string method, string remarks, string ipAddress, string loginId);
        IEnumerable<UserLog> GetAll(string companyId);
        IEnumerable<UserLog> GetAllByUserId(string companyId,string userId);
        IEnumerable<UserLog> GetAllByScreenCode(string companyId, string screenCode);
        IEnumerable<UserLog> GetAllByDate(string companyId, string fromDate,string todate);
        IEnumerable<UserLog> GetAllOperation(string companyId);
    }
}
