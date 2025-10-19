using System.Collections.Generic;
using Project.Core.Models.Utilities.Email;

namespace Project.Core.Data.Utilities.Email.Interfaces
{
    public interface IEmailKeywordRepository
    {
        IEnumerable<EmailKeyword> GetAll();
        IEnumerable<EmailKeyword> GetAll(int keywordFor);
    }
}
