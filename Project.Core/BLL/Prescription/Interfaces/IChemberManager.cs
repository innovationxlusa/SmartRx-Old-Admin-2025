using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.BLL.Prescription.Interfaces
{
    public interface IChemberManager
    {
        Message Create(Chember model, AppSession appSession);
        IEnumerable<Chember> GetAll(string companyId);
        Chember Get(string companyId, string doctorId);
        Message Delete(string companyId, string chemberId);
    }
}
