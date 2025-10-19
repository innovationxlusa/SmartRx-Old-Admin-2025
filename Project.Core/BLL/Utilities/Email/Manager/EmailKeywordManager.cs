using System;
using System.Collections.Generic;
using Project.Core.BLL.Utilities.Email.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Utilities.Email.Interfaces;
using Project.Core.Models.Utilities.Email;
using Utility.BLL;
using Project.Core.Data.Utilities.Email.Repositories;

namespace Project.Core.BLL.Utilities.Email.Manager
{
    public class EmailKeywordManager :BllCommon, IEmailKeywordManager
    {
        private readonly IEmailKeywordRepository _iEmailKeywordRepository;

        public EmailKeywordManager()
        {
            _iEmailKeywordRepository = new EmailKeywordRepository(_dbContext);
        }

        public IEnumerable<EmailKeyword> GetAll()
        {
            try
            {
                _dbContext.Open();
                return _iEmailKeywordRepository.GetAll();
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<EmailKeyword> GetAll(int keywordFor)
        {
            try
            {
                _dbContext.Open();
                return _iEmailKeywordRepository.GetAll(keywordFor);
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _dbContext.Close();
            }
        }
    }
}
