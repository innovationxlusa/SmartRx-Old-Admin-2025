using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Common
{
    public class Thana
    {
        public string CompanyID { get; set; }
        public string ThanaID { get; set; }
        public string ThanaName { get; set; }
        public string DistrictID { get; set; }
        public virtual District District { get; set; }

        public static Thana ConvertToModel(DataRow row, District district = null)
        {
            var model = new Thana();
            model.CompanyID = Convert.ToString(row["CompanyID"]);
            model.ThanaID = Convert.ToString(row["ThanaID"]);
            model.ThanaName = Convert.ToString(row["ThanaName"]);
            model.DistrictID = Convert.ToString(row["DistrictID"]);
            model.District = district;
            return model;
        }
    }
}
