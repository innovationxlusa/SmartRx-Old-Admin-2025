using System;
using System.Data;

namespace Project.Core.Models.Security
{
    public class UserLog
    {
        public string CompanyID { get; set; }
        public string UserId { get; set; }
        public string ScreenCode { get; set; }
        public string VisitedDate { get; set; }
        public string Operation { get; set; }
        public string Method { get; set; }
        public string Remarks { get; set; }
        public string IPAddress { get; set; }
        public string LoginId { get; set; }

        public static UserLog ConvertToModel(DataRow row)
        {
            var model = new UserLog();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.UserId = Convert.ToString(row["UserId"]);
            model.ScreenCode = Convert.ToString(row["ScreenCode"]);
            model.VisitedDate = Convert.ToString(row["VisitedDate"]);
            model.Operation = Convert.ToString(row["Operation"]);
            model.Method = Convert.ToString(row["Method"]);
            model.Remarks = Convert.ToString(row["Remarks"]);
            model.IPAddress = Convert.ToString(row["IPAddress"]);
            model.LoginId = Convert.ToString(row["LoginId"]);

            return model;
        }
    }
}
