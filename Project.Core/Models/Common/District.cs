using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Common
{
    public class District
    {
        public string CompanyID { get; set; }
        public string DistrictID { get; set; }
        public string DistrictName { get; set; }
        public string DivisionID { get; set; }


        public static District ConvertToModel(DataRow row)
        {
            var model = new District();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.DistrictID = Convert.ToString(row["DistrictID"]);
            model.DistrictName = Convert.ToString(row["DistrictName"]);
            model.DivisionID = Convert.ToString(row["DivisionID"]);
            return model;
        }
    }
}
