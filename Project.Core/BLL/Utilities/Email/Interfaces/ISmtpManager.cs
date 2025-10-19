using Project.Core.Models.Common;
using Project.Core.Models.Utilities.Email;
using Utility.Models;

namespace Project.Core.BLL.Utilities.Email.Interfaces
{
    public interface ISmtpManager
    {
        Message Create(Smtp smtp, AppSession appSession);
        Smtp Get(string companyId, SmtpServerType senderEmailType);
    }
}
