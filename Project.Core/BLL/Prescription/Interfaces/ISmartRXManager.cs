using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.BLL.Prescription.Interfaces
{
    public interface ISmartRXManager
    {
        Message Create(SmartRX model, IEnumerable<SmartRXMedicines> details, IEnumerable<SmartRXLab> lab, IEnumerable<Vitals> vitals, AppSession appSession);
        IEnumerable<SmartRX> GetAllMedicineByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllAdviceByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllLabInvestigationByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllChemberByText(string companyId, string text);
        IEnumerable<SmartRX> GetAllDoctorsByText(string companyId, string chemberId, string text);
        Chember GetChemberDetails(string companyId, string chemberId);
        Doctor GetDoctorDetails(string companyId, string doctorId);
        int ReportPrescription(string companyId, string userId, string prescriptionId, string reportReason, string reportDetails, AppSession session);
        Message Update(SmartRX model, IEnumerable<SmartRXMedicines> details, IEnumerable<SmartRXLab> lab, AppSession appSession);
        Vitals GetVitalDetails(string companyId, string vital);
    }
}
