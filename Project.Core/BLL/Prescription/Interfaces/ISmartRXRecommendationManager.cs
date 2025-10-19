using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.BLL.Prescription.Interfaces
{
    public interface ISmartRXRecommendationManager
    {
        Message Create(SmartRX model, IEnumerable<SmartRXMedicines> details, IEnumerable<SmartRXLab> lab, IEnumerable<Vitals> vitals, AppSession appSession);
        IEnumerable<SmartRX> GetAllMedicineByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllAdviceByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllLabInvestigationByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllPendingRX(string companyId, AppSession session);
        SmartRX Get(string companyId, string userId, string prescriptionId);
        IEnumerable<SmartRXMedicines> GetMedicines(string companyId, string userId, string prescriptionId);
        IEnumerable<SmartRXLab> GetLab(string companyId, string userId, string prescriptionId);
        IEnumerable<SmartRX> GetAllProcessedRX(string companyId, AppSession session);
        Vitals GetVitalDetails(string companyId, string vital);
        IEnumerable<Vitals> GetVitals(string companyId, string userId, string prescriptionId);
    }
}
