using System.Collections.Generic;
using System.Web;
using Project.Core.Models.Utilities.Others;
using Utility.Models;

namespace Project.Core.BLL.Utilities.Others.Interfaces
{
    public interface INoticeManager
    {
        Message Create(Notice notice,HttpPostedFileBase file, AppSession appSession);
        Message Delete(string companyId, int sl);
        Notice Get(string companyId, int sl);
        IEnumerable<Notice> GetAll(string companyId);
        IEnumerable<Notice> GetAll(string companyId, string fromPublishedDate, string toPublisheDate);
    }
}
