using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.Data.Prescription.Interfaces
{
    public interface IMedicineRepository
    {
        int Create(Medicine model, AppSession appSession);
        int Update(Medicine model, AppSession appSession);
        Medicine Get(string companyId, string productId);
        IEnumerable<Medicine> GetAll(string companyId, string catrgoryId);
        string GetNewID(string companyId);
        int Delete(string companyId, string productId);
        DataTable GetAllForExport(string companyId);
        IEnumerable<Manufacturar> GetAllManufacturar(string companyId);
        IEnumerable<MedicineCategory> GetAllCategory(string companyId);
        IEnumerable<Generic> GetAllGeneric(string companyId);
        int DeleteAll(string companyId);
        int Upload(string manufacturer, string brand, string generic, string strength, string dosageDescription, string price, string dar, AppSession appSession);
    }
}
