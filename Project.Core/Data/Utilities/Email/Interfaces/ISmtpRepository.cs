using Project.Core.Models.Common;
using Project.Core.Models.Utilities.Email;
using Utility.Models;

namespace Project.Core.Data.Utilities.Email.Interfaces
{
    public interface ISmtpRepository
    {
        int Create(Smtp smtp, AppSession appSession);
        int Update(Smtp smtp, AppSession appSession);
        Smtp Get(string companyId, SmtpServerType senderEmailType);

    }
}
