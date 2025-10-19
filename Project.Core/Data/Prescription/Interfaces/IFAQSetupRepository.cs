using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.Data.Prescription.Interfaces
{
    public interface IFAQSetupRepository
    {
        int Create(FAQ model, AppSession appSession);
        int Update(FAQ model, AppSession appSession);
        IEnumerable<FAQ> GetAll(string questionType, string selectedId);
        IEnumerable<FAQ> GetList(string type, string filter);
    }
}
