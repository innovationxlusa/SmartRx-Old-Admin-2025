using System.Collections.Generic;
using System.Net.Mail;
using Project.Core.Models.Utilities.Email;
using SmtpClient = System.Net.Mail.SmtpClient;
using Project.Core.Models.Common;

namespace Project.Core.BLL.Utilities.Email.Interfaces
{
    public interface IEmailManager
    {
        bool SendEmail(string companyId, string receiverEmail, string subject, string body, SmtpServerType senderEmailType, string attachmentFilePath = "", string attachmentFilePath2 = "", bool encryptionRequired = false, string pass = null);
        bool SendEmail(string senderEmail, string receiverEmail, string subject, string body, Smtp smtpServer, string attachmentFilePath = "", bool encryptionRequired = false, string pass = null);
        bool SendEmail(IEnumerable<MailMessage> messages, SmtpClient smpClient);

    }
}
