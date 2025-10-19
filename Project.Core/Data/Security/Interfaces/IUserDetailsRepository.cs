using System.Collections.Generic;
using Project.Core.Models.Security;
using Utility.Models;

namespace Project.Core.Data.Security.Interfaces
{
    public interface IUserDetailsRepository
    {
        int Create(UserDetails userDetails, AppSession appSession);
        int Update(UserDetails userDetails, AppSession appSession);
        int UpdateUserDetailsForChangePassword(UserDetails userDetails);
        int UpdateUserDetailsForLogout(UserDetails userDetails);
        int UpdateUserDetailsForLogin(UserDetails userDetails);
        int PerformAudit(string userId);
        int CheckLoginStatus(string userId);
        UserDetails Get(string userId);

        IEnumerable<User> GetUserByCompanyID(string companyId);
    }
}
