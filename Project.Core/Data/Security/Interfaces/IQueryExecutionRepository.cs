using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Core.Data.Security.Interfaces
{
    public interface IQueryExecutionRepository
    {
        int ExecuteQuery(string query);
        DataTable GetData(string query);
    }
}
