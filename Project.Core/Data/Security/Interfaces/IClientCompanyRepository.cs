
using Project.Core.Models.Security;
using System.Collections.Generic;

namespace Project.Core.Data.Security.Interfaces
{
    public interface IClientCompanyRepository
    {
        ClientCompany Get(string companyId);
        IEnumerable<ClientCompany> GetAll();
        IEnumerable<ClientCompany> GetAll(string applicationClientId);
    }
}
