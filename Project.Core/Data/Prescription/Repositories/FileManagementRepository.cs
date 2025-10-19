using Project.Core.Data.Prescription.Interfaces;
using Project.Core.Models.Prescription;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Data.Prescription.Repositories
{
    public class FileManagementRepository: DataCommon, IFileManagementRepository
    {
        public FileManagementRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<FileManagement> GetAllApprovedFiles(string companyId)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@CompanyID", Type = DbType.String, Value = companyId });
            var dt = _dbContext.GetDataTable("Select CompanyID,UserID,PrescriptionID,FilePath,ISNULL(ChemberName,'') + case when Address1 IS NOT NULL Then ', ' + ISNULL(Address1,'') else '' End + case when Address2 IS NOT NULL Then ', ' + ISNULL(Address2,'') else '' End  Chember,PrescriptionDate,EntryDate,ApprovalDate From [Prescription].[SmartRXMaster] Where IsApproved=1 AND PrescriptionDate IS NOT NULL ORDER BY ApprovalDate DESC", _inputParameters);
            if (dt.Rows.Count > 0)
                return (
                    from DataRow row in dt.Rows select FileManagement.ConvertToModel(row));
            return null;
        }
    }
}
