using Project.Core.Models.Security;
using System.Collections.Generic;

namespace Project.Core.BLL.Security.Interfaces
{
    public interface IClientCompanyManager
    {
        ClientCompany Get(string companyId);
        IEnumerable<ClientCompany> GetAll();
        IEnumerable<ClientCompany> GetAll(string appClientId);
    }
}
