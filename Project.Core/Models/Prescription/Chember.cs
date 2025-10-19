using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Prescription
{
    public class Chember
    {
        public string CompanyID { get; set; }
        public string ChemberID { get; set; }
        public string ChemberName { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Area { get; set; }
        public string District { get; set; }
        public string PostalCode { get; set; }
        public string ContactNo { get; set; }
        public string VisitingHours { get; set; }
        public string Remarks { get; set; }
        public bool IsActive { get; set; }

        public static Chember ConvertToModel(DataRow row)
        {
            var model = new Chember();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.ChemberID = Convert.ToString(row["ChemberID"]);
            model.ChemberName = Convert.ToString(row["ChemberName"]);
            model.Address1 = Convert.ToString(row["Address1"]);
            model.Address2 = Convert.ToString(row["Address2"]);
            model.Area = Convert.ToString(row["Area"]);
            model.District = Convert.ToString(row["District"]);
            model.PostalCode = Convert.ToString(row["PostalCode"]);
            model.ContactNo = Convert.ToString(row["ContactNo"]);
            model.VisitingHours = Convert.ToString(row["VisitingHours"]);
            model.IsActive = string.IsNullOrEmpty(Convert.ToString(row["IsActive"])) ? false : Convert.ToBoolean(row["IsActive"]);
            model.Remarks = Convert.ToString(row["Remarks"]);
            return model;
        }
    }
}
