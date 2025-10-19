using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.BLL.Prescription.Interfaces
{
    public interface IDiagonosticTestManager
    {
        Message Create(Diagonostic model, AppSession appSession);
        Message Delete(string companyId, string testId);
        IEnumerable<Diagonostic> GetAll(string companyId);
        Diagonostic Get(string companyId, string doctorId);
    }
}
