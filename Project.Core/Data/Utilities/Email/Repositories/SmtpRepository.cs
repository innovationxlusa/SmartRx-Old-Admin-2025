using System;
using System.Data;
using System.Text;
using Project.Core.Data.Utilities.Email.Interfaces;
using Project.Core.Models.Utilities.Email;
using Utility.Models;
using Project.Core.Models.Common;

namespace Project.Core.Data.Utilities.Email.Repositories
{
    public class SmtpRepository:DataCommon,ISmtpRepository
    {
        public SmtpRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Create(Smtp smtp, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO Settings.SmtpClient(companyId,Server,Port,UseDefaultCredentials,UserName,Password,EnableSsl,Timeout,SetDate,UserId)");
            query.Append("VALUES( @CompanyID,@Server,@Port,@UseDefaultCredentials,@UserName,@Password,@EnableSsl,@Timeout,GETDATE(),@UserId)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = smtp.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@Server", Type = DbType.String, Value = smtp.Server });
            _inputParameters.Add(new Parameter { Name = "@Port", Type = DbType.Int32, Value = smtp.Port });
            _inputParameters.Add(new Parameter { Name = "@UseDefaultCredentials", Type = DbType.Boolean, Value = smtp.UseDefaultCredentials });
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = string.IsNullOrEmpty(smtp.UserName) ? (object)DBNull.Value : smtp.UserName });
            _inputParameters.Add(new Parameter { Name = "@Password", Type = DbType.String, Value = string.IsNullOrEmpty(smtp.Password) ? (object)DBNull.Value : smtp.Password });
            _inputParameters.Add(new Parameter { Name = "@EnableSsl", Type = DbType.Boolean, Value = smtp.EnableSsl });
            _inputParameters.Add(new Parameter { Name = "@Timeout", Type = DbType.Int32, Value = smtp.Timeout });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Update(Smtp smtp, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("UPDATE Settings.SmtpClient SET Server = @Server,Port = @Port,UseDefaultCredentials = @UseDefaultCredentials,");
            query.Append("UserName = @UserName,Password = @Password,EnableSsl = @EnableSsl,Timeout = @Timeout,");
            query.Append("SetDate=GETDATE(),UserId=@UserId ");
            query.Append("Where CompanyID=@CompanyID");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = smtp.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@Server", Type = DbType.String, Value = smtp.Server });
            _inputParameters.Add(new Parameter { Name = "@Port", Type = DbType.Int32, Value = smtp.Port });
            _inputParameters.Add(new Parameter { Name = "@UseDefaultCredentials", Type = DbType.Boolean, Value = smtp.UseDefaultCredentials });
            _inputParameters.Add(new Parameter { Name = "@UserName", Type = DbType.String, Value = string.IsNullOrEmpty(smtp.UserName) ? (object)DBNull.Value : smtp.UserName });
            _inputParameters.Add(new Parameter { Name = "@Password", Type = DbType.String, Value = string.IsNullOrEmpty(smtp.Password) ? (object)DBNull.Value : smtp.Password });
            _inputParameters.Add(new Parameter { Name = "@EnableSsl", Type = DbType.Boolean, Value = smtp.EnableSsl });
            _inputParameters.Add(new Parameter { Name = "@Timeout", Type = DbType.Int32, Value = smtp.Timeout });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public Smtp Get(string companyId, SmtpServerType senderEmailType)
        {
            _query = "SELECT * FROM  Configuration.SmtpClient Where CompanyID=@CompanyID AND SenderEmailType=@SenderEmailType";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@SenderEmailType", Type = DbType.String, Value = string.IsNullOrEmpty(Convert.ToString(senderEmailType)) ? SmtpServerType.CommonHR : senderEmailType });
            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return Smtp.SetSmtpInformation(dt.Rows[0]);
            return null;
        }
    }
}
