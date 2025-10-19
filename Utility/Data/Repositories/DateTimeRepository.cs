using System;
using Project.Core.Data;
using Project.Core.Data.Utility.Interfaces;

namespace Utility.Data.Repositories
{
    public class DateTimeRepository : DataCommon, IDateTimeRepository
    {
        public DateTimeRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public DateTime GetServerDate()
        {
            const string sqlQuery = " SELECT GETDATE() ServerDate ";
            string serverDate = _dbContext.GetSingleString(sqlQuery);
            return Convert.ToDateTime(serverDate);
        }

        public string GetServerDateAsString()
        {
            const string sqlQuery = " SELECT GETDATE() ServerDate ";
            string serverDate = _dbContext.GetSingleString(sqlQuery);
            return Convert.ToDateTime(serverDate).ToString("dd-MMM-yyyy");
        }
    }
}
