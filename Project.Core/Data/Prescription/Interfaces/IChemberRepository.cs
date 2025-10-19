using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.Data.Prescription.Interfaces
{
    public interface IChemberRepository
    {
        int Create(Chember model, AppSession appSession);
        int Update(Chember model, AppSession appSession);
        int Delete(string companyId, string chemberId);
        Chember Get(string companyId, string chemberId);
        IEnumerable<Chember> GetAll(string companyId);
        string GetNewID(string companyId);
        Chember GetByName(string companyId, string chemberName);
    }
}
