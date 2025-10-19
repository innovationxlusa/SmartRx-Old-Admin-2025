using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.BLL.Prescription.Interfaces
{
    public interface IPrescriptionListManager
    {
        Message Create(PrescriptionList model, AppSession appSession);
        IEnumerable<PrescriptionList> GetAll(string companyId, string fromDate, string toDate, string status);
        PrescriptionList Get(string companyId, string userId, string prescriptionId);
    }
}
