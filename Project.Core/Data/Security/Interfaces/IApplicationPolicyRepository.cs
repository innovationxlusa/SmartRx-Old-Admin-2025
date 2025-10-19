using Project.Core.Models.Security;

namespace Project.Core.Data.Security.Interfaces
{
    public interface IApplicationPolicyRepository
    {
        ApplicationPolicy Get(string clientId);
    }
}
