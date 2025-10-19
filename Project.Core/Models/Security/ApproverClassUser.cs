using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Security
{
    public class ApproverClassUser
    {
        public int RoleId { get; set; }
        public int? ClassId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string UserFullName { get; set; }
        public DateTime? ApproverSetupDate { get; set; }
        public bool IsChecked { get; set; }

        public static ApproverClassUser ConvertToApproverClassUser(DataRow row)
        {
            return new ApproverClassUser
            {
                RoleId = Convert.ToInt32(row["RoleID"]),
                ClassId = row["ClassId"]==DBNull.Value? (int?)null: Convert.ToInt32(row["ClassId"]),
                UserId = Convert.ToString(row["UserId"]),
                UserName = Convert.ToString(row["UserName"]),
                UserFullName = Convert.ToString(row["UserFullName"]),
                ApproverSetupDate = row["ApproverSetupDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["ApproverSetupDate"]),
                IsChecked = Convert.ToBoolean(row["IsChecked"])

            };
        }
    }
}
