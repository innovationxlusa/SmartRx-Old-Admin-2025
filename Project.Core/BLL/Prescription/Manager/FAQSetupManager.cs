using Project.Core.BLL.Prescription.Interfaces;
using Project.Core.Data.Prescription.Interfaces;
using Project.Core.Data.Prescription.Repositories;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using Project.Core.Models.Prescription;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Utility.BLL;
using Utility.Models;

namespace Project.Core.BLL.Prescription.Manager
{
    public class FAQSetupManager: BllCommon, IFAQSetupManager
    {
        private readonly IFAQSetupRepository _repository;
        private readonly IUserLogRepository _iUserLogRepository;
        private readonly IUserRoleRepository _iUserRoleRepository;

        public FAQSetupManager()
        {
            _repository = new FAQSetupRepository(_dbContext);
            _iUserLogRepository = new UserLogRepository(_dbContext);
            _iUserRoleRepository = new UserRoleRepository(_dbContext);
        }

        public Message Create(IEnumerable<FAQ> model, string questionType, string selectedId, AppSession appSession)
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

                    var affectedRow = 0;

                    foreach (var obj in model)
                    {
                        var isUpdated = 0;
                        obj.QuestionType = questionType;
                        obj.SelectedID = selectedId;
                        isUpdated = _repository.Update(obj, appSession);
                        if (isUpdated > 0)
                        {
                            affectedRow = affectedRow + 1;
                        }
                    }
                    
                    if (affectedRow > 0)
                    {
                        message = SetMessages.SetSuccessMessage("Information Updated Successfully.");
                        _iUserLogRepository.Create((int)ScreenList.FAQSetup, "Update", "Create", "Update FAQ, Type :" + questionType, CurrentSession.GetCurrentSession());
                    }
                    else
                    {
                        message = SetMessages.SetErrorMessage("Process Failed.");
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

        public IEnumerable<FAQ> GetAll(string questionType, string selectedId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAll(questionType, selectedId);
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

        public IEnumerable<FAQ> GetList(string type, string filter)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetList(type, filter);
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
