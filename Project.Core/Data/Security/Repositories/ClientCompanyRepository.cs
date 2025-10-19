using System.Linq;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using System.Collections.Generic;
using System.Data;

namespace Project.Core.Data.Security.Repositories
{
    public class ClientCompanyRepository : DataCommon, IClientCompanyRepository
    {
        public ClientCompanyRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public ClientCompany Get(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT * FROM Configuration.GroupCompanies Where CompanyID=@CompanyID", _inputParameters);
            return (from DataRow row in dt.Rows select ClientCompany.ConvertToClientCompany(row)).FirstOrDefault();
        }

        public IEnumerable<ClientCompany> GetAll()
        {
            var dt = _dbContext.GetDataTable("SELECT * FROM Configuration.GroupCompanies");
            return from DataRow row in dt.Rows select ClientCompany.ConvertToClientCompany(row);
        }

        public IEnumerable<ClientCompany> GetAll(string clientId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "CompanyID", Type = DbType.String, Value = clientId });
            var dt = _dbContext.GetDataTable("SELECT * FROM Configuration.GroupCompanies WHERE CompanyID=@CompanyID", _inputParameters);

            return from DataRow row in dt.Rows select ClientCompany.ConvertToClientCompany(row);
        }
    }
}
