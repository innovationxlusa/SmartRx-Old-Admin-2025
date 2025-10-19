using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.Data.Prescription.Interfaces
{
    public interface IDiagonosticTestRepository
    {
        int Create(Diagonostic model, AppSession appSession);
        int Update(Diagonostic model, AppSession appSession);
        Diagonostic Get(string companyId, string testId);
        IEnumerable<Diagonostic> GetAll(string companyId);
        string GetNewID(string companyId);
        int Delete(string companyId, string testId);
    }
}
