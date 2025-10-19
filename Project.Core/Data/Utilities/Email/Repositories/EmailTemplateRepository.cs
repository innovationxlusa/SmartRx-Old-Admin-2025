using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Project.Core.Data.Utilities.Email.Interfaces;
using Project.Core.Models.Utilities.Email;
using Utility.Models;

namespace Project.Core.Data.Utilities.Email.Repositories
{
    public class EmailTemplateRepository:DataCommon,IEmailTemplateRepository
    {
        public EmailTemplateRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int Create(EmailTemplate emailTemplate, AppSession appSession)
        {
            var query = new StringBuilder();
            query.Append("INSERT INTO Settings.EmailTemplate(companyId,TemplateId,TemplateName,Subject,TemplateFor,TemplateBody,IsUseKeyword,IsSystemRequired,SetDate,UserId)");
            query.Append("VALUES( @CompanyID,@TemplateId,@TemplateName,@Subject,@TemplateFor,@TemplateBody,@IsUseKeyword,@IsSystemRequired,GETDATE(),@UserId)");
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = emailTemplate.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@TemplateId", Type = DbType.Int32, Value = emailTemplate.TemplateID });
            _inputParameters.Add(new Parameter { Name = "@TemplateName", Type = DbType.String, Value = emailTemplate.TemplateName });
            _inputParameters.Add(new Parameter { Name = "@Subject", Type = DbType.String, Value = emailTemplate.EmailSubject });
            _inputParameters.Add(new Parameter { Name = "@TemplateFor", Type = DbType.Int32, Value = emailTemplate.TemplateID });
            _inputParameters.Add(new Parameter { Name = "@TemplateBody", Type = DbType.String, Value = string.IsNullOrEmpty(emailTemplate.TemplateID) ? (object)DBNull.Value : emailTemplate.TemplateID });
            _inputParameters.Add(new Parameter { Name = "@IsUseKeyword", Type = DbType.Boolean, Value = emailTemplate.EmailBody });
            _inputParameters.Add(new Parameter { Name = "@IsSystemRequired", Type = DbType.Boolean, Value = emailTemplate.IsSystemRequired });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Update(EmailTemplate emailTemplate, AppSession appSession)
        {
            var query = new StringBuilder();

            query.Append(" UPDATE Settings.EmailTemplate SET");
            query.Append(" TemplateName =@TemplateName,Subject=@Subject,");
            query.Append(" TemplateFor=@TemplateFor,");
            query.Append(" TemplateBody=@TemplateBody,");
            query.Append(" IsUseKeyword=@IsUseKeyword,");
            query.Append(" SetDate=GETDATE(),");
            query.Append(" UserId=@UserId");
            query.Append(" Where CompanyID =@CompanyID AND TemplateId=@TemplateId");

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = emailTemplate.CompanyID });
            _inputParameters.Add(new Parameter { Name = "@TemplateId", Type = DbType.Int32, Value = emailTemplate.TemplateID });
            _inputParameters.Add(new Parameter { Name = "@TemplateName", Type = DbType.String, Value = emailTemplate.TemplateName });
            _inputParameters.Add(new Parameter { Name = "@Subject", Type = DbType.String, Value = emailTemplate.EmailBody });
            _inputParameters.Add(new Parameter { Name = "@TemplateFor", Type = DbType.Int32, Value = emailTemplate.TemplateID });
            _inputParameters.Add(new Parameter { Name = "@TemplateBody", Type = DbType.String, Value = string.IsNullOrEmpty(emailTemplate.EmailBody) ? (object)DBNull.Value : emailTemplate.EmailBody });
            _inputParameters.Add(new Parameter { Name = "@IsSystemRequired", Type = DbType.Boolean, Value = emailTemplate.IsSystemRequired });
            _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = appSession.UserId });
            return _dbContext.ExecuteQuery(query.ToString(), _inputParameters);
        }

        public int Delete(string companyId, int templateId)
        {
            _query = "DELETE FROM Settings.EmailTemplate Where CompanyID =@CompanyID AND TemplateId=@TemplateId ";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@TemplateId", Type = DbType.Int32, Value = templateId });
            return _dbContext.ExecuteQuery(_query, _inputParameters);
           
        }

        public IEnumerable<EmailTemplate> GetAll(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT * FROM  Settings.EmailTemplate Where CompanyID =@CompanyID ", _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select EmailTemplate.ConvertToModel(row);
            return null;
        }

        public IEnumerable<EmailTemplate> GetAll(string companyId, int templateType)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@TemplateFor", Type = DbType.Int32, Value = templateType });

            var dt = _dbContext.GetDataTable("SELECT * FROM  Settings.EmailTemplate Where CompanyID =@CompanyID AND TemplateFor=@TemplateFor", _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select EmailTemplate.ConvertToModel(row);
            return null;
        }

        public EmailTemplate Get(string companyId, string templateId)
        {
            _query = "SELECT * FROM  Configuration.EmailTemplate Where CompanyID=@CompanyID AND TemplateID=@TemplateID ";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@TemplateID", Type = DbType.String, Value = templateId });

            var dt = _dbContext.GetDataTable(_query, _inputParameters);
            if (dt.Rows.Count > 0)
                return EmailTemplate.ConvertToModel(dt.Rows[0]);
            return null;
        }

        public int GetNewTemplateId(string companyId)
        {
            _query = "SELECT Max(TemplateId) +1 TemplateId FROM  Settings.EmailTemplate Where CompanyID=@CompanyID";

            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var value = _dbContext.GetSingleString(_query, _inputParameters);
            if (!string.IsNullOrEmpty(value))
                return Convert.ToInt32(value);
            return 1;
        }
    }
}
