using Project.Core.Models.Security;

namespace Project.Core.BLL.Security.Interfaces
{
    public interface IApplicationPolicyManager
    {
        ApplicationPolicy Get(string clientId);
    }
}
