using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Models.Security
{
    public class ApplicationClientWiseProcess
    {
        public string AppClientId { get; set; }
        public string ProcessName { get; set; }


        public static ApplicationClientWiseProcess ConvertToModel(DataRow row)
        {
            var model = new ApplicationClientWiseProcess();
            model.AppClientId = Convert.ToString(row["AppClientId"]);
            if (!string.IsNullOrEmpty(Convert.ToString(row["ProcessName"])))
                model.ProcessName = Convert.ToString(row["ProcessName"]);

            return model;
        }
    }


}
