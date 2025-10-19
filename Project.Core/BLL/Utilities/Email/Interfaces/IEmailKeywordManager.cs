using System.Collections.Generic;
using Project.Core.Models.Utilities.Email;

namespace Project.Core.BLL.Utilities.Email.Interfaces
{
    public interface IEmailKeywordManager
    {
        IEnumerable<EmailKeyword> GetAll();
        IEnumerable<EmailKeyword> GetAll(int keywordFor);
    }
}
