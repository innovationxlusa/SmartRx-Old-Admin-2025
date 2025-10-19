using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Common
{
    public class CommonSearch
    {
        public string CompanyID { get; set; }
        public string EmployeeID { get; set; }
        public string AreaID { get; set; }
        public string DivisionID { get; set; }
        public string DepartmentID { get; set; }
        public string UnitID { get; set; }
        public string SectionID { get; set; }
        public string DesignationID { get; set; }
        public string JobStatusDescription { get; set; }
        public string JobLevelID { get; set; }
        public string JobGradeID { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string ApprovalStatus { get; set; }
        public string ApproverID { get; set; }
        public string ReasonID { get; set; }
        public int Year { get; set; }
    }
}
