using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Common
{
    public class DashboardData
    {
        public string AvailableForEntry { get; set; }
        public string TotalSent { get; set; }
        public string TotalApprovedAgainstEntry { get; set; }
        public string TotalLocked { get; set; }
        public string TotalApproved { get; set; }
        public string AvailableForApproval { get; set; }
        public string AllFiles { get; set; }
        public string TotalRejected { get; set; }
        public string AvailableForRecommendation { get; set; }
        public string TotalRecommended { get; set; }


public static DashboardData ConvertToModel(DataRow row)
        {
            var model = new DashboardData();
            model.AvailableForEntry = Convert.ToString(row["AvailableForEntry"]);
            model.TotalSent = Convert.ToString(row["TotalSent"]);
            model.TotalApprovedAgainstEntry = Convert.ToString(row["TotalApprovedAgainstEntry"]);
            model.TotalLocked = Convert.ToString(row["TotalLocked"]);
            model.TotalApproved = Convert.ToString(row["TotalApproved"]);
            model.AvailableForApproval = Convert.ToString(row["AvailableForApproval"]);
            model.AllFiles = Convert.ToString(row["AllFiles"]);
            model.TotalRejected = Convert.ToString(row["TotalRejected"]);
            model.AvailableForRecommendation = Convert.ToString(row["AvailableForRecommendation"]);
            model.TotalRecommended = Convert.ToString(row["TotalRecommended"]);
            return model;
        }
    }
}
