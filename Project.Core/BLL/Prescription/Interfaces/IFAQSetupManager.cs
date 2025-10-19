using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.BLL.Prescription.Interfaces
{
    public interface IFAQSetupManager
    {
        Message Create(IEnumerable<FAQ> model, string questionType, string selectedId, AppSession appSession);
        IEnumerable<FAQ> GetAll(string questionType, string selectedId);
        IEnumerable<FAQ> GetList(string type, string filter);
    }
}
