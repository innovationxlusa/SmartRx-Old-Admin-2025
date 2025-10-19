using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Script.Serialization;
using Project.Core.BLL.Common.Interfaces;
using Project.Core.Data.Common.Interfaces;
using Project.Core.Data.Common.Repositories;
using Project.Core.Models.Common;
using Utility.BLL;
using System.Web.Mvc;
using System.Linq;
using Project.Core.Data.Prescription.Interfaces;
using Project.Core.Data.Prescription.Repositories;

namespace Project.Core.BLL.Common.Manager
{
    public class CommonManager:BllCommon,ICommonManager
    {

        private readonly ICommonRepository _iCommonRepository;
        private readonly IMedicineRepository _iMedicineRepository;

        public CommonManager()
        {
            _iCommonRepository = new CommonRepository(_dbContext);
            _iMedicineRepository = new MedicineRepository(_dbContext);
        }

        public IEnumerable<ReportExportType> GetAll(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _iCommonRepository.GetAll(companyId);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }
        
        public IEnumerable<ReportGroupBy> GetAllReportGroupBy(string companyId, string operationType)
        {
            try
            {
                _dbContext.Open();
                return _iCommonRepository.GetAllReportGroupBy(companyId, operationType);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public string GetExportFilePath(string companyId, string pathFor)
        {
            try
            {
                _dbContext.Open();
                return _iCommonRepository.GetExportFilePath(companyId, pathFor);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }

        private string ConvertDataTableToJson(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0) return null;
            var serializer = new JavaScriptSerializer();
            serializer.MaxJsonLength = Int32.MaxValue;
            var rows = new List<Dictionary<string, object>>();
            foreach (DataRow dr in dt.Rows)
            {
                var row = new Dictionary<string, object>();
                foreach (DataColumn col in dt.Columns)
                {
                    row.Add(col.ColumnName, dr[col]);
                }
                rows.Add(row);
            }
            return serializer.Serialize(rows);
        }

        public IEnumerable<SelectListItem> GetAllDistrict(string companyId)
        {
            var list = _iCommonRepository.GetAllDistrict(companyId);
            var type = new List<SelectListItem>();
            if (list != null)
            {
                type = list.Select(o => new SelectListItem
                {
                    Value = o.DistrictName,
                    Text = o.DistrictName
                }).ToList();
            }
            return type;
        }

        public IEnumerable<SelectListItem> GetAllThana(string companyId, string districtId)
        {
            var list = _iCommonRepository.GetAllThana(companyId, districtId);
            var type = new List<SelectListItem>();
            if (list != null)
            {
                type = list.Select(o => new SelectListItem
                {
                    Value = o.ThanaName,
                    Text = o.ThanaName
                }).ToList();
            }
            return type;
        }

        public IEnumerable<SelectListItem> GetAllCategory(string companyId)
        {
            var list = _iMedicineRepository.GetAllCategory(companyId);
            var type = new List<SelectListItem>();
            if (list != null)
            {
                type = list.Select(o => new SelectListItem
                {
                    Value = o.CategoryID,
                    Text = o.CategoryName
                }).ToList();
            }
            return type;
        }

        public IEnumerable<SelectListItem> GetAllManufacturar(string companyId)
        {
            var list = _iMedicineRepository.GetAllManufacturar(companyId);
            var type = new List<SelectListItem>();
            if (list != null)
            {
                type = list.Select(o => new SelectListItem
                {
                    Value = o.ManufacturerID,
                    Text = o.ManufacturarName
                }).ToList();
            }
            return type;
        }

        public IEnumerable<SelectListItem> GetAllGeneric(string companyId)
        {
            var list = _iMedicineRepository.GetAllGeneric(companyId);
            var type = new List<SelectListItem>();
            if (list != null)
            {
                type = list.Select(o => new SelectListItem
                {
                    Value = o.GenericID,
                    Text = o.GenericName
                }).ToList();
            }
            return type;
        }

        public IEnumerable<SelectListItem> GetAllDepartment(string companyId)
        {
            var list = _iCommonRepository.GetAllDepartment(companyId);
            var type = new List<SelectListItem>();
            if (list != null)
            {
                type = list.Select(o => new SelectListItem
                {
                    Value = o.DepartmentID,
                    Text = o.DepartmentName
                }).ToList();
            }
            return type;
        }

        public IEnumerable<SelectListItem> GetAllScetion(string companyId, string departmentId)
        {
            var list = _iCommonRepository.GetAllScetion(companyId, departmentId);
            var type = new List<SelectListItem>();
            if (list != null)
            {
                type = list.Select(o => new SelectListItem
                {
                    Value = o.ScetionID,
                    Text = o.ScetionName
                }).ToList();
            }
            return type;
        }

        public IEnumerable<SelectListItem> GetAllVitals(string companyId)
        {
            var list = _iCommonRepository.GetAllVitals(companyId);
            var type = new List<SelectListItem>();
            if (list != null)
            {
                type = list.Select(o => new SelectListItem
                {
                    Value = o.VitalName,
                    Text = o.VitalName
                }).ToList();
            }
            return type;
        }

        public IEnumerable<SelectListItem> GetAllLabInvestigation(string companyId)
        {
            var list = _iCommonRepository.GetAllLabInvestigation(companyId);
            var type = new List<SelectListItem>();
            if (list != null)
            {
                type = list.Select(o => new SelectListItem
                {
                    Value = o.TestID,
                    Text = o.TestName
                }).ToList();
            }
            return type;
        }

        public IEnumerable<SelectListItem> GetAllLabInvestigationCenter(string companyId)
        {
            var list = _iCommonRepository.GetAllLabInvestigationCenter(companyId);
            var type = new List<SelectListItem>();
            if (list != null)
            {
                type = list.Select(o => new SelectListItem
                {
                    Value = o.CenterID,
                    Text = o.CenterName
                }).ToList();
            }
            return type;
        }
    }
}
