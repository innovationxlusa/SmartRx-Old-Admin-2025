using System.Linq;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using System.Data;


namespace Project.Core.Data.Security.Repositories
{
    public class ApplicationPolicyRepository : DataCommon, IApplicationPolicyRepository
    {
        public ApplicationPolicyRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public ApplicationPolicy Get(string clientId)
        {

            const string query = @"SELECT ap.ClientID, ap.IsCreateClientAdmin, ap.IsCreateCompany, ap.IsEmployeeIDMendatory , ap.IsUseHRSecurityModule, ap.ResetPassword, ap.SetDate, ap.UserId, ap.UseEmailAsUserName from Security.ApplicationPolicy ap Where ap.ClientID=@ClientID";

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@ClientID", Type = DbType.String, Value = clientId });
            var data= _dbContext.GetDataTable(query, _inputParameters);
            return ApplicationPolicy.ConvertToModel(data.Rows[0]);
            //return _dbContext._connection.Query<ApplicationPolicy>(
              //   query,
                // new { ClientID = clientId }).FirstOrDefault();
        }
    }
}
