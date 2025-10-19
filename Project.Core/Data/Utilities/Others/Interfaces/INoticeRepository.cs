using System.Collections.Generic;
using Project.Core.Models.Utilities.Others;
using Utility.Models;

namespace Project.Core.Data.Utilities.Others.Interfaces
{
    public interface INoticeRepository
    {
        int Create(Notice notice, AppSession appSession);
        int Update(Notice notice, AppSession appSession);
        int Delete(string companyId, int sl);
        int GetNewSl(string companyId);
        Notice Get(string companyId, int sl);
        IEnumerable<Notice> GetAll(string companyId);
        IEnumerable<Notice> GetAll(string companyId, string fromPublishedDate, string toPublisheDate);
    }
}
