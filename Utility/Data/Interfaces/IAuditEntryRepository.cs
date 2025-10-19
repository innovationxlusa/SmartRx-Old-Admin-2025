using System.Collections.Generic;
using Project.Core.Data;

namespace Utility.Data.Interfaces
{
    public interface IAuditEntryRepository
    {
        int InsertsIntoAuditTable(string sourceTable, string auditTable, string whereClause,
            List<Parameter> inputParameters, string newColumn = null);
    }
}
