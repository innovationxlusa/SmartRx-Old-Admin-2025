using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Security
{
    public class ApproverClass
    {
        public int ClassId { get; set; }
        public string ClassName { get; set; }       
        public virtual ClientCompany ClientCompany { get; set; }


        public static ApproverClass ConvertToApproverClass(DataRow row)
        {
            return new ApproverClass
            {
                ClassId = Convert.ToInt32(row["ClassId"]),
                ClassName = Convert.ToString(row["ClassName"]),
                ClientCompany = new ClientCompany {
                    CompanyID = Convert.ToString(row["CompanyID"]),
                    CompanyName = Convert.ToString(row["CompanyName"]),
                }
            };
        }
    }
}
