using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Project.Core.Data.Common.Interfaces;
using Project.Core.Models.Common;
using System;
using Project.Core.Models.Prescription;

namespace Project.Core.Data.Common.Repositories
{
   public class CommonRepository :DataCommon,ICommonRepository
    {

       public CommonRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        
        
       public IEnumerable<ReportExportType> GetAll(string companyId)
       {
           _inputParameters.Clear();
           _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
           var dt = _dbContext.GetDataTable("SELECT * FROM  Security.ReportExportType Where CompanyID=@CompanyID ", _inputParameters);
           if (dt.Rows.Count > 0)
               return (from DataRow row in dt.Rows
                       select ReportExportType.ConvertToModel(row));
           return null;
       }

       public IEnumerable<ReportGroupBy> GetAllReportGroupBy(string companyId,string operationType)
       {
           _inputParameters.Clear();
           _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
           _inputParameters.Add(new Parameter { Name = "@OperationType", Type = DbType.String, Value = operationType });

           var dt = _dbContext.GetDataTable("SELECT * FROM  Security.ReportGroupBy Where CompanyID=@CompanyID AND OperationType=@OperationType", _inputParameters);
           if (dt.Rows.Count > 0)
               return (from DataRow row in dt.Rows
                       select ReportGroupBy.ConvertToModel(row));
           return null;
       }

       public DataTable GetRecentlyVisitedScreen(string companyId, string userid, int topCount)
       {
           _inputParameters.Clear();
           _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
           _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userid });
           var query = new StringBuilder();
           query.Append(" ;With RV AS(");
           query.Append(" SELECT TOP 1000 S.ScreenCode,S.ScreenName , ('/'+ SM.AreaName +'/'+ S.URL) URl ,VisitedDate FROM Security.UserLog UL ");
           query.Append(" INNER JOIN Security.Screen S ON UL.ScreenCode = S.ScreenCode");
           query.Append(" INNER JOIN Security.Modules M ON M.ModuleId = S.ModuleId");
           query.Append(" INNER JOIN Security.SubModules SM ON S.ModuleId = SM.ModuleId AND S.SubModuleId = SM.SubModuleId");
           query.Append(" WHERE UL.UserId = @UserId");
           query.Append(" ORDER BY VisitedDate DESC)");
           query.Append(" select distinct top "+topCount+" r.ScreenCode, r.ScreenName, r.URl from RV r"); 
           var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
           return dt.Rows.Count > 0 ? dt : null;
       }

       public DataTable GetRecentlyActivity(string companyId, string userid, int topCount)
       {
           _inputParameters.Clear();
           _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
           _inputParameters.Add(new Parameter { Name = "@UserId", Type = DbType.String, Value = userid });
           var query = new StringBuilder();
           query.Append(" SELECT top " + topCount + "  S.ScreenCode,S.ScreenName , ('/'+ SM.AreaName +'/'+ S.URL) URl ,convert(varchar(80),VisitedDate,109)VDate,UL.Remarks,");
           query.Append(" CASE WHEN UL.Operation = 'Create' THEN 'C'");
           query.Append(" WHEN UL.Operation = 'Update' THEN 'U'");
           query.Append(" WHEN UL.Operation = 'Delete' THEN 'D'");
           query.Append(" WHEN UL.Operation = 'Access this screen' THEN 'A'  END Operation");
           query.Append(" FROM  Security.UserLog UL  ");
           query.Append(" LEFT JOIN Security.Screen S ON UL.ScreenCode = S.ScreenCode");
           query.Append(" LEFT JOIN Security.Modules M ON M.ModuleId = S.ModuleId");
           query.Append(" LEFT JOIN Security.SubModules SM ON S.ModuleId = SM.ModuleId AND S.SubModuleId = SM.SubModuleId");
           query.Append(" WHERE UL.UserId = @UserId AND UL.Remarks IS NOT NULL");
           query.Append("  ORDER BY VisitedDate DESC");
           var dt = _dbContext.GetDataTable(query.ToString(), _inputParameters);
           return dt.Rows.Count > 0 ? dt : null;
       }
        
       public string GetExportFilePath(string companyId,string pathFor)
       {
           _inputParameters.Clear();
           _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
           _inputParameters.Add(new Parameter { Name = "@PathFor", Type = DbType.String, Value = pathFor });
          return _dbContext.GetSingleString("SELECT Path FROM  [Configuration].[FilePath]  Where CompanyID=@CompanyID AND PathFor=@PathFor ", _inputParameters);          
       }

        public IEnumerable<District> GetAllDistrict(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT * FROM  [Configuration].[District] Where CompanyID=@CompanyID Order By DistrictName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select District.ConvertToModel(row));
            return null;
        }

        public IEnumerable<Thana> GetAllThana(string companyId, string districtId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@DistrictID", Type = DbType.String, Value = string.IsNullOrEmpty(districtId) ? "%" : districtId });
            var dt = _dbContext.GetDataTable("SELECT * FROM  [Configuration].[Thana] Where CompanyID=@CompanyID AND ISNULL(DistrictID,'') Like @DistrictID Order By ThanaName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select Thana.ConvertToModel(row));
            return null;
        }

        public IEnumerable<Doctor> GetAllDepartment(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[DoctorsDepartments] Where CompanyID=@CompanyID Order By DepartmentName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select Doctor.ConvertToDepartment(row));
            return null;
        }

        public IEnumerable<Doctor> GetAllScetion(string companyId, string departmentId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            _inputParameters.Add(new Parameter { Name = "@DepartmentID", Type = DbType.String, Value = string.IsNullOrEmpty(departmentId) ? "%" : departmentId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[DoctorsDepartmentsSections] Where CompanyID=@CompanyID AND ISNULL(DepartmentID,'') Like @DepartmentID Order By ScetionName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select Doctor.ConvertToSection(row));
            return null;
        }

        public IEnumerable<Vitals> GetAllVitals(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[Vitals] Where CompanyID=@CompanyID AND IsActive=1 Order By VitalName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select Vitals.ConvertToModel(row));
            return null;
        }

        public IEnumerable<Diagonostic> GetAllLabInvestigation(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT * FROM [Prescription].[DiagonosticTestInfo] Where CompanyID=@CompanyID Order By TestName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select Diagonostic.ConvertToModel(row));
            return null;
        }

        public IEnumerable<Diagonostic> GetAllLabInvestigationCenter(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("SELECT CenterID,CenterName FROM [Prescription].[DiagonosticTestCenter] Where CompanyID=@CompanyID Order By CenterName ASC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (from DataRow row in dt.Rows
                        select Diagonostic.ConvertToTestCenter(row));
            return null;
        }
    }
}
