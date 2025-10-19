using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Common
{
    public class DashboardChart
    {
        public string Text { get; set; }
        public int Data1 { get; set; }
        public int Data2 { get; set; }

        public static DashboardChart ConvertToModel(DataRow row)
        {
            var model = new DashboardChart();
            model.Text = Convert.ToString(row["Text"]);
            model.Data1 = Convert.ToInt32(row["Data1"]);
            model.Data2 = Convert.ToInt32(row["Data2"]);
            return model;
        }
    }
}
