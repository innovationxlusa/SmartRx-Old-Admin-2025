using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utility.Models;

namespace Project.Core.BLL.Security.Interfaces
{
    public interface IQueryExecutionManager
    {
        Message ExecuteQuery(string query, AppSession appSession);
        DataTable GetData(string query);
    }
}
