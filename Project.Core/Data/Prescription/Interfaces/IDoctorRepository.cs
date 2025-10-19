using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.Data.Prescription.Interfaces
{
    public interface IDoctorRepository
    {
        int Create(Doctor model, AppSession appSession);
        int Update(Doctor model, AppSession appSession);
        IEnumerable<Doctor> GetAllByPrescriptionID(string companyId, string prescriptionId);
        Doctor Get(string companyId, string doctorId);
        string GetNewID(string companyId);
        IEnumerable<Doctor> GetAll(string companyId);
        int Delete(string companyId, string doctorId);
        Doctor GetByName(string companyId, string doctorsName);
    }
}
