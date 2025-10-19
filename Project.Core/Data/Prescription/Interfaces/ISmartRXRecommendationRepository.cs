using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.Data.Prescription.Interfaces
{
    public interface ISmartRXRecommendationRepository
    {
        int CreateMasterEntry(SmartRX model, AppSession appSession);
        int CreateMedicineEntry(SmartRXMedicines model, AppSession appSession);
        int CreateLabEntry(SmartRXLab model, AppSession appSession);
        int CreateAdvice(SmartRX model, AppSession appSession);
        bool IsAdviceExists(string companyId, string advice);
        IEnumerable<SmartRX> GetAllAdviceByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllMedicineByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllLabInvestigationByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllPendingRX(string companyId, AppSession session);
        SmartRX Get(string companyId, string userId, string prescriptionId);
        IEnumerable<SmartRXMedicines> GetMedicines(string companyId, string userId, string prescriptionId);
        IEnumerable<SmartRXLab> GetLab(string companyId, string userId, string prescriptionId);
        int DeleteMedicineEntry(string companyId, string userId, string prescriptionId);
        int DeleteLabEntry(string companyId, string userId, string prescriptionId);
        int UpdateUploadedPrescription(string companyId, string userId, string prescriptionId, AppSession session);
        IEnumerable<SmartRX> GetAllProcessedRX(string companyId, AppSession session);
        int CreateVitalEntry(Vitals model, AppSession appSession);
        int DeleteVitals(string companyId, string userId, string prescriptionId);
        Vitals GetVitalDetails(string companyId, string vital);
        IEnumerable<Vitals> GetVitals(string companyId, string userId, string prescriptionId);
    }
}
