using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Data.Prescription.Interfaces
{
    public interface IFileManagementRepository
    {
        IEnumerable<FileManagement> GetAllApprovedFiles(string companyId);
    }
}
