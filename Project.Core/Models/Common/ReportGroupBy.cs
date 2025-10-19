using System;
using System.Data;

namespace Project.Core.Models.Common
{
    public class ReportGroupBy
    {
        public string CompanyID { get; set; }
        public int GroupByID { get; set; }
        public string GroupByName { get; set; }
        public string OperationType { get; set; }

        public static ReportGroupBy ConvertToModel(DataRow row)
        {
            var model = new ReportGroupBy();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.GroupByID = Convert.ToInt32(row["GroupByID"]);
            model.GroupByName = Convert.ToString(row["GroupByName"]);
            model.OperationType = Convert.ToString(row["OperationType"]);
            return model;
        }
    }
}


