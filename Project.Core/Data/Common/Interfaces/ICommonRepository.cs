using System.Collections.Generic;
using System.Data;
using Project.Core.Models.Common;
using Project.Core.Models.Prescription;

namespace Project.Core.Data.Common.Interfaces
{
    public interface ICommonRepository
    {
        IEnumerable<ReportExportType> GetAll(string companyId);
        IEnumerable<ReportGroupBy> GetAllReportGroupBy(string companyId, string operationType);
        string GetExportFilePath(string companyId, string pathFor);
        IEnumerable<District> GetAllDistrict(string companyId);
        IEnumerable<Thana> GetAllThana(string companyId, string districtId);
        IEnumerable<Doctor> GetAllDepartment(string companyId);
        IEnumerable<Doctor> GetAllScetion(string companyId, string departmentId);
        IEnumerable<Vitals> GetAllVitals(string companyId);
        IEnumerable<Diagonostic> GetAllLabInvestigation(string companyId);
        IEnumerable<Diagonostic> GetAllLabInvestigationCenter(string companyId);
    }
}
