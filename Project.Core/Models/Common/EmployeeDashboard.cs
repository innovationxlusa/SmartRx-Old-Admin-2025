using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Common
{
    public class EmployeeDashboard
    {
        public int Year { get; set; }
        public int ThisYearData { get; set; }
        public int LastYearData { get; set; }
        public int ThirdYearData { get; set; }
        public string DesignationName { get; set; }
        public int NumberOfEmployee { get; set; }
        public string ColumnName { get; set; }
        public int Count { get; set; }

        public static EmployeeDashboard ConvertToModel(DataRow row)
        {
            var model = new EmployeeDashboard();
            model.Year = Convert.ToInt32(row["Year"]);
            model.ThisYearData = Convert.ToInt32(row["ThisYearData"]);
            model.LastYearData = Convert.ToInt32(row["LastYearData"]);
            model.ThirdYearData = Convert.ToInt32(row["ThirdYearData"]);
            return model;
        }

        public static EmployeeDashboard ConvertToRetirementEmployee(DataRow row)
        {
            var model = new EmployeeDashboard();
            model.DesignationName = Convert.ToString(row["DesignationName"]);
            model.NumberOfEmployee = Convert.ToInt32(row["NumberOfEmployee"]);
            return model;
        }

        public static EmployeeDashboard ConvertToCommonData(DataRow row)
        {
            var model = new EmployeeDashboard();
            model.ColumnName = Convert.ToString(row["ColumnName"]);
            model.Count = Convert.ToInt32(row["Count"]);
            return model;
        }
    }
}
