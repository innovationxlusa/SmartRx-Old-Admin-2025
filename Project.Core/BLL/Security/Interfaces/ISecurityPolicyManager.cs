using System.Collections.Generic;
using Project.Core.Models.Security;
using Utility.Models;

namespace Project.Core.BLL.Security.Interfaces
{
    public interface ISecurityPolicyManager
    {
        Message CreateOrUpdate(SecurityPolicy securityPolicy, AppSession appSession);

        SecurityPolicy Get(string companyId);
    }
}
