using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.BLL;

namespace Project.Core.Data.Security.Repositories
{
    public class ApplicationClientWiseProcessRepository : DataCommon, IApplicationClientWiseProcessRepository
    {
        public ApplicationClientWiseProcessRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<ApplicationClientWiseProcess> GetAllByAppClientId(string appClientId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = appClientId });
            var dt = _dbContext.GetDataTable("SELECT * FROM  Security.ApplicationClientWiseProcess  WHERE AppClientId=@CompanyID", _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select ApplicationClientWiseProcess.ConvertToModel(row);
            return null;
        }
    }
}
