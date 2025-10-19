using System;
using System.Data;

namespace Project.Core.Models.Common
{
    public class ReportExportType
    {
        public string CompanyID { get; set; }
        public int ExportTypeID { get; set; }
        public string ExportTypeName { get; set; }
        
        public static ReportExportType ConvertToModel(DataRow row)
        {
            var model = new ReportExportType();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.ExportTypeID = Convert.ToInt32(row["ExportTypeID"]);
            model.ExportTypeName = Convert.ToString(row["ExportTypeName"]);
            return model;
        }
    }
}


