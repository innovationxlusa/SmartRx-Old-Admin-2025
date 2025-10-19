using System.Collections.Generic;
using System.Data;
using System.Linq;
using Project.Core.Data.Utilities.Email.Interfaces;
using Project.Core.Models.Utilities.Email;

namespace Project.Core.Data.Utilities.Email.Repositories
{
    public class EmailKeywordRepository :DataCommon,IEmailKeywordRepository
    {
        public EmailKeywordRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<EmailKeyword> GetAll()
        {
            _inputParameters.Clear();
            var dt = _dbContext.GetDataTable("SELECT * FROM  Settings.EmailKeyword", _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select EmailKeyword.ConvertToModel(row);
            return null;
        }

        public IEnumerable<EmailKeyword> GetAll(int keywordFor)
        {
            _inputParameters.Clear();
            _inputParameters.Add(new Parameter { Name = "@KeywordFor", Type = DbType.Int32, Value = keywordFor });
            var dt = _dbContext.GetDataTable("SELECT * FROM  Settings.EmailKeyword WHERE KeywordFor =@KeywordFor ", _inputParameters);
            if (dt.Rows.Count > 0)
                return from DataRow row in dt.Rows select EmailKeyword.ConvertToModel(row);
            return null;
        }
    }
}
