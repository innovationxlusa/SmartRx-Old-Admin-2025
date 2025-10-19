using System.Collections.Generic;
using Project.Core.Models.Common;
using System.Web.Mvc;

namespace Project.Core.BLL.Common.Interfaces
{
   public interface ICommonManager
    {
       IEnumerable<ReportExportType> GetAll(string companyId);
       IEnumerable<ReportGroupBy> GetAllReportGroupBy(string companyId, string operationType);
        IEnumerable<SelectListItem> GetAllDistrict(string companyId);
        IEnumerable<SelectListItem> GetAllThana(string companyId, string districtId);
        IEnumerable<SelectListItem> GetAllGeneric(string companyId);
        IEnumerable<SelectListItem> GetAllManufacturar(string companyId);
        IEnumerable<SelectListItem> GetAllCategory(string companyId);
        IEnumerable<SelectListItem> GetAllDepartment(string companyId);
        IEnumerable<SelectListItem> GetAllScetion(string companyId, string departmentId);
        IEnumerable<SelectListItem> GetAllVitals(string companyId);
        IEnumerable<SelectListItem> GetAllLabInvestigation(string companyId);
        IEnumerable<SelectListItem> GetAllLabInvestigationCenter(string companyId);
    }
}
