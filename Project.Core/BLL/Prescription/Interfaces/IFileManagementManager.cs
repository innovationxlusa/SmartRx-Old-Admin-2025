using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.BLL.Prescription.Interfaces
{
    public interface IFileManagementManager
    {
        IEnumerable<FileManagement> GetAllApprovedFiles(string companyId);
    }
}
