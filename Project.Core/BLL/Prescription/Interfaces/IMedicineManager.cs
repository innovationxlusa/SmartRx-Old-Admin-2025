using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Utility.Models;

namespace Project.Core.BLL.Prescription.Interfaces
{
    public interface IMedicineManager
    {
        Message Create(Medicine model, AppSession appSession);
        Message Delete(string companyId, string productId);
        IEnumerable<Medicine> GetAll(string companyId, string catrgoryId);
        Medicine Get(string companyId, string productId);
        DataTable GetAllForExport(string companyId);
        IEnumerable<Manufacturar> GetAllManufacturar(string companyId);
        IEnumerable<Generic> GetAllGeneric(string companyId);
        IEnumerable<MedicineCategory> GetAllCategory(string companyId);
        Message MedicineUpload(string companyId, HttpPostedFileBase browsedFile, AppSession appSession);
    }
}
