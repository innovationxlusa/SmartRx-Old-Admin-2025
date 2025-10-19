
using Project.Core.Models.Security;
using Utility.Models;

namespace Project.Core.Data.Security.Interfaces
{
    public interface ISecurityPolicyRepository
    {
        int Create(SecurityPolicy securityPolicy, AppSession appSession);
        int Update(SecurityPolicy securityPolicy, AppSession appSession);
        int PerformAudit(string companyId, string modifiedUser, string aduitFlag);
        SecurityPolicy Get(string companyId);
    }
}
