using System.Collections.Generic;
using System.Security.AccessControl;
using Project.Core.Data;
using Utility.Data.Interfaces;
using Utility.Models;

namespace Utility.Data.Repositories
{
    public class AuditEntryRepository : DataCommon, IAuditEntryRepository
    {
        public AuditEntryRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int InsertsIntoAuditTable(string sourceTable, string auditTable, string whereClause, List<Parameter> inputParameters, string newColumn = null)
        {
            string sqlAuditQuery;
            if (string.IsNullOrEmpty(newColumn))
            {
                sqlAuditQuery = "INSERT INTO " + auditTable + " SELECT * FROM " + sourceTable + " " + whereClause +"";
            }
            else
            {
                sqlAuditQuery = "INSERT INTO " + auditTable + " SELECT *,'" + newColumn  + "' FROM " + sourceTable + " " + whereClause + "";
            }

            int noOfRowsEffected = _dbContext.ExecuteQuery(sqlAuditQuery, inputParameters);
            return noOfRowsEffected;
        }

        public int InsertsIntoAuditTable(string sourceTable, string auditTable, string whereClause, List<Parameter> inputParameters, string aduitUser,string auditStatus)
        {
            var sqlAuditQuery = "INSERT INTO " + auditTable + " SELECT *,'" + aduitUser + "','" + auditStatus + "', GetDate() FROM " + sourceTable + " " + whereClause + "";
            int noOfRowsEffected = _dbContext.ExecuteQuery(sqlAuditQuery, inputParameters);
            return noOfRowsEffected;
        }

    }
}
