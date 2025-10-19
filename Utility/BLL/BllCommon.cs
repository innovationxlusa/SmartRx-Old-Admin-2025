using Project.Core.Data;
using Utility.Models;

namespace Utility.BLL
{
    public class BllCommon
    {
        public DbContext _dbContext;
        public Message _vmReturn;

        public BllCommon()
        {
            _vmReturn = new Models.Message();
            _dbContext = new DbContext(AppDbConnection.ConnectionString, "System.Data.SqlClient");
        }
    }
}
