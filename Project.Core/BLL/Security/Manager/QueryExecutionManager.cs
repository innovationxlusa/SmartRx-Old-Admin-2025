using Project.Core.BLL.Security.Interfaces;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Utility.BLL;
using Utility.Models;

namespace Project.Core.BLL.Security.Manager
{
    public class QueryExecutionManager : BllCommon, IQueryExecutionManager
    {
        private readonly IQueryExecutionRepository _repository;
        private readonly IUserLogRepository _iUserLogRepository;
        private readonly IUserRoleRepository _iUserRoleRepository;

        public QueryExecutionManager()
        {
            _repository = new QueryExecutionRepository(_dbContext);
            _iUserLogRepository = new UserLogRepository(_dbContext);
            _iUserRoleRepository = new UserRoleRepository(_dbContext);
        }

        public Message ExecuteQuery(string query, AppSession appSession)
        {
            var transactionOptions = new TransactionOptions
            {
                Timeout = new TimeSpan(0, 0, 9999)
            };

            using (var ts = new TransactionScope(TransactionScopeOption.RequiresNew, transactionOptions))
            {
                Message message;
                try
                {
                    _dbContext.Open();

                    var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(appSession.RoleId, "0" + (int)ScreenList.QueryExecution);

                    if (permission == null)
                    {
                        return SetMessages.SetNoPermissionMessage();
                    }

                    var affectedRow = _repository.ExecuteQuery(query);
                    if (affectedRow > 0)
                    {
                        message = SetMessages.SetSuccessMessage("Query Executed Successfully.");
                        _iUserLogRepository.Create((int)ScreenList.QueryExecution, "Create", "Create", "Execute Query :" + query, appSession);
                    }
                    else
                    {
                        message = SetMessages.SetInformationMessage("Query Execution Failed.");
                    }

                    ts.Complete();

                }
                catch (Exception ex)
                {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally
                {
                    _dbContext.Close();
                }
                return message;
            }
        }

        public DataTable GetData(string query)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetData(query);
            }
            catch (Exception ex)
            {
                throw new Exception("Information Retrival Failure.");
            }
            finally
            {
                _dbContext.Close();
            }
        }
    }
}
