using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.Data.Prescription.Interfaces
{
    public interface ISmartRXRepository
    {
        int CreateMasterEntry(SmartRX model, AppSession appSession);
        int CreateMedicineEntry(SmartRXMedicines model, AppSession appSession);
        int CreateLabEntry(SmartRXLab model, AppSession appSession);
        int CreateAdvice(SmartRX model, AppSession appSession);
        bool IsAdviceExists(string companyId, string advice);
        IEnumerable<SmartRX> GetAllAdviceByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllMedicineByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllLabInvestigationByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllChemberByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllDoctorsByText(string companyId, string chemberId, string text);
        Chember GetChemberDetails(string companyId, string chemberId);
        Vitals GetVitalDetails(string companyId, string vital);
        Doctor GetDoctorDetails(string companyId, string doctorId);
        int UpdateUploadedPrescription(string companyId, string userId, string prescriptionId, AppSession session);
        int ReportPrescription(string companyId, string userId, string prescriptionId, string reportReason, string reportDetails, AppSession session);
        int UpdateMasterEntry(SmartRX model, AppSession appSession);
        int DeleteMedicineEntry(string companyId, string userId, string prescriptionId);
        int DeleteLabEntry(string companyId, string userId, string prescriptionId);
        int CreateVitalEntry(Vitals model, AppSession appSession);
        int DeleteVitals(string companyId, string userId, string prescriptionId);
    }
}
