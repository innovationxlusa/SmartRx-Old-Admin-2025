using System.Data;
using System.Linq;
using System.Text;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using Utility.Data.Repositories;
using Utility.Models;

namespace Project.Core.Data.Security.Repositories
{
    public class SecurityPolicyRepository : DataCommon, ISecurityPolicyRepository
    {
        public SecurityPolicyRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }


        public int Create(SecurityPolicy securityPolicy, AppSession appSession)
        {

            var query = new StringBuilder();

            query.Append(" INSERT INTO Security.SecurityPolicy");
            query.Append(" (companyId, MaximumWrongLoginTry, MinimumPasswordLength, PasswordAttemptWindow, ");
            query.Append(" UserOnlineTimeWindow, IsAlphaNumericPasswordRequired, IsPasswordSaltRequired, IspasswordStrengthRequired,");
            query.Append(" IsUniqueEmailRequired, IsEmployeeIdRequired, SetDate, UserId) VALUES");
            query.Append(" (@CompanyID, @MaximumWrongLoginTry, @MinimumPasswordLength, @PasswordAttemptWindow, @UserOnlineTimeWindow, @IsAlphaNumericPasswordRequired, ");
            query.Append(" @IsPasswordSaltRequired, @IspasswordStrengthRequired, @IsUniqueEmailRequired, @IsEmployeeIdRequired, GetDate(), @UserId)");

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = securityPolicy.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@MaximumWrongLoginTry", Type = DbType.String, Value = securityPolicy.MaximumWrongLoginTry });
            _inputParameters.Add(new Parameter { Name = "@MinimumPasswordLength", Type = DbType.String, Value = securityPolicy.MinimumPasswordLength });
            _inputParameters.Add(new Parameter { Name = "@PasswordAttemptWindow", Type = DbType.String, Value = securityPolicy.PasswordAttemptWindow });
            _inputParameters.Add(new Parameter { Name = "@UserOnlineTimeWindow", Type = DbType.String, Value = securityPolicy.UserOnlineTimeWindow });
            _inputParameters.Add(new Parameter { Name = "@IsAlphaNumericPasswordRequired", Type = DbType.String, Value = securityPolicy.IsAlphaNumericPasswordRequired });
            _inputParameters.Add(new Parameter { Name = "@IsPasswordSaltRequired", Type = DbType.String, Value = securityPolicy.IsPasswordSaltRequired });
            _inputParameters.Add(new Parameter { Name = "@IspasswordStrengthRequired", Type = DbType.String, Value = securityPolicy.IspasswordStrengthRequired });
            _inputParameters.Add(new Parameter { Name = "@IsUniqueEmailRequired", Type = DbType.String, Value = securityPolicy.IsUniqueEmailRequired });
            _inputParameters.Add(new Parameter { Name = "@IsEmployeeIdRequired", Type = DbType.String, Value = securityPolicy.IsEmployeeIdRequired });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);

        }

        public int Update(SecurityPolicy securityPolicy, AppSession appSession)
        {
            var query = new StringBuilder();

            query.Append(" UPDATE Security.SecurityPolicy SET  MaximumWrongLoginTry =@MaximumWrongLoginTry,");
            query.Append(" MinimumPasswordLength =@MinimumPasswordLength, PasswordAttemptWindow =@PasswordAttemptWindow,");
            query.Append(" UserOnlineTimeWindow =@UserOnlineTimeWindow, IsAlphaNumericPasswordRequired =@IsAlphaNumericPasswordRequired,");
            query.Append(" IsPasswordSaltRequired =@IsPasswordSaltRequired, IspasswordStrengthRequired =@IspasswordStrengthRequired,");
            query.Append(" IsUniqueEmailRequired =@IsUniqueEmailRequired, IsEmployeeIdRequired =@IsEmployeeIdRequired, ");
            query.Append(" SetDate =GetDate(), UserId =@UserId Where CompanyID=@CompanyID ");
            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = securityPolicy.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@MaximumWrongLoginTry", Type = DbType.String, Value = securityPolicy.MaximumWrongLoginTry });
            _inputParameters.Add(new Parameter { Name = "@MinimumPasswordLength", Type = DbType.String, Value = securityPolicy.MinimumPasswordLength });
            _inputParameters.Add(new Parameter { Name = "@PasswordAttemptWindow", Type = DbType.String, Value = securityPolicy.PasswordAttemptWindow });
            _inputParameters.Add(new Parameter { Name = "@UserOnlineTimeWindow", Type = DbType.String, Value = securityPolicy.UserOnlineTimeWindow });
            _inputParameters.Add(new Parameter { Name = "@IsAlphaNumericPasswordRequired", Type = DbType.String, Value = securityPolicy.IsAlphaNumericPasswordRequired });
            _inputParameters.Add(new Parameter { Name = "@IsPasswordSaltRequired", Type = DbType.String, Value = securityPolicy.IsPasswordSaltRequired });
            _inputParameters.Add(new Parameter { Name = "@IspasswordStrengthRequired", Type = DbType.String, Value = securityPolicy.IspasswordStrengthRequired });
            _inputParameters.Add(new Parameter { Name = "@IsUniqueEmailRequired", Type = DbType.String, Value = securityPolicy.IsUniqueEmailRequired });
            _inputParameters.Add(new Parameter { Name = "@IsEmployeeIdRequired", Type = DbType.String, Value = securityPolicy.IsEmployeeIdRequired });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });

            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);

        }


        public SecurityPolicy Get(string companyId)
        {
            var query = @"SELECT SecurityPolicyID, CompanyID, MaximumWrongLoginTry, MinimumPasswordLength, PasswordAttemptWindow, UserOnlineTimeWindow,  IsAlphaNumericPasswordRequired, IsPasswordSaltRequired, IspasswordStrengthRequired, IsUniqueEmailRequired, SetDate, UserId, IsEmployeeIdRequired FROM Security.SecurityPolicy Where CompanyID=@CompanyID";

            _inputParameters.Clear();

            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dataTable = _dbContext.GetDataTable(query.ToString(), _inputParameters);
            return SecurityPolicy.ConvertToModel(dataTable.Rows[0]);

            //return _dbContext._connection.Query<SecurityPolicy>(
            //    query,
            //    new { CompanyID = companyId }
            //    ).FirstOrDefault();
        }


        public int PerformAudit(string companyId, string modifiedUser, string aduitFlag)
        {
            const string whereClause = "  Where CompanyID=@CompanyID";
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            return new AuditEntryRepository(_dbContext).InsertsIntoAuditTable("Security.SecurityPolicy", "Security.SecurityPolicy_ChangeLog", whereClause, _inputParameters, modifiedUser, aduitFlag);
        }

    }
}
