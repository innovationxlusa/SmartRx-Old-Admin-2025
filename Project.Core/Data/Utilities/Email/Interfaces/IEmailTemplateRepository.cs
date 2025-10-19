using System.Collections.Generic;
using Project.Core.Models.Utilities.Email;
using Utility.Models;

namespace Project.Core.Data.Utilities.Email.Interfaces
{
    public interface IEmailTemplateRepository
    {
        int Create(EmailTemplate emailTemplate, AppSession appSession);
        int Update(EmailTemplate emailTemplate, AppSession appSession);
        int Delete(string companyId, int templateId);
        IEnumerable<EmailTemplate> GetAll(string companyId);
        IEnumerable<EmailTemplate> GetAll(string companyId,int templateType);
        EmailTemplate Get(string companyId, string templateId);
        int GetNewTemplateId(string companyId);
    }
}
