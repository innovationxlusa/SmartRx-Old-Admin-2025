using Project.Core.Data.Security.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Data.Security.Repositories
{
    public class QueryExecutionRepository : DataCommon, IQueryExecutionRepository
    {
        public QueryExecutionRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int ExecuteQuery(string query)
        {
            _inputParameters.Clear();
            return _dbContext.ExecuteQuery(query, _inputParameters);
        }

        public DataTable GetData(string query)
        {
            _inputParameters.Clear();
            return _dbContext.GetDataTable(query, _inputParameters);
        }
    }
}
