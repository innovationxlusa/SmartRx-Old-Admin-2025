using System.Collections.Generic;
using Project.Core.Models.Utilities.Email;
using Utility.Models;

namespace Project.Core.BLL.Utilities.Email.Interfaces
{
    public interface IEmailTemplateManager
    {
        Message Create(EmailTemplate emailTemplate, AppSession appSession);
        Message Delete(string companyId, int templateId,AppSession appSession);
        IEnumerable<EmailTemplate> GetAll(string companyId);
        IEnumerable<EmailTemplate> GetAll(string companyId, int templateType);
        EmailTemplate Get(string companyId, string templateId);
        string ProcessTemplateBody(string body,string companyId,string employeeId,object obj = null);
    }
}
