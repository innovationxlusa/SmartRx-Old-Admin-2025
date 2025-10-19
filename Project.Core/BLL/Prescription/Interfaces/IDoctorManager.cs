using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.BLL.Prescription.Interfaces
{
    public interface IDoctorManager
    {
        Message Create(Doctor model, AppSession appSession);
        IEnumerable<Doctor> GetAll(string companyId);
        IEnumerable<Doctor> GetAllByPrescriptionID(string companyId, string prescriptionId);
        Doctor Get(string companyId, string doctorId);
        Message Delete(string companyId, string doctorId);
    }
}
