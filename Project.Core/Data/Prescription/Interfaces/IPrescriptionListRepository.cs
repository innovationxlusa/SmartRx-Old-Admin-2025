using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.Data.Prescription.Interfaces
{
    public interface IPrescriptionListRepository
    {
        int Update(PrescriptionList model, AppSession appSession);
        IEnumerable<PrescriptionList> GetAll(string companyId, string fromDate, string toDate, string status);
        PrescriptionList Get(string companyId, string userId, string prescriptionId);
        int Delete(string companyId, string userId, string prescriptionId);
    }
}
