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
    public class DiagonosticTestManager: BllCommon, IDiagonosticTestManager
    {
        private readonly IDiagonosticTestRepository _repository;
        private readonly IUserLogRepository _iUserLogRepository;
        private readonly IUserRoleRepository _iUserRoleRepository;

        public DiagonosticTestManager()
        {
            _repository = new DiagonosticTestRepository(_dbContext);
            _iUserLogRepository = new UserLogRepository(_dbContext);
            _iUserRoleRepository = new UserRoleRepository(_dbContext);
        }

        public Message Create(Diagonostic model, AppSession appSession)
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

                    if (string.IsNullOrEmpty(model.TestID))
                    {
                        model.TestID = _repository.GetNewID(model.CompanyID);
                    }

                    var affectedRow = 0;

                    object info = null;
                    info = _repository.Get(model.CompanyID, model.TestID);

                    if (info != null)
                    {
                        affectedRow = _repository.Update(model, appSession);
                        if (affectedRow > 0)
                        {
                            message = SetMessages.SetSuccessMessage("Information Updated Successfully.");
                            _iUserLogRepository.Create((int)ScreenList.DiagonosticTestSetup, "Update", "Create", "Update Test Information, Test Id :" + model.TestID, CurrentSession.GetCurrentSession());
                        }
                        else
                        {
                            message = SetMessages.SetErrorMessage("Process Failed.");
                        }
                    }
                    else
                    {
                        affectedRow = _repository.Create(model, appSession);
                        if (affectedRow > 0)
                        {
                            message = SetMessages.SetSuccessMessage("Information Saved Successfully.");
                            _iUserLogRepository.Create((int)ScreenList.MedicineSetup, "Create", "Create", "Create Test Information, Test Id :" + model.TestID, CurrentSession.GetCurrentSession());
                        }
                        else
                        {
                            message = SetMessages.SetErrorMessage("Process Failed.");
                        }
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

        public Message Delete(string companyId, string testId)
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

                    var affectedRow = _repository.Delete(companyId, testId);
                    if (affectedRow > 0)
                    {
                        message = SetMessages.SetSuccessMessage("Information deleted successfully.");
                        _iUserLogRepository.Create((int)ScreenList.DiagonosticTestSetup, "Delete", "Delete", "Delete Test Information, Test Id :" + testId, CurrentSession.GetCurrentSession());
                    }
                    else
                    {
                        message = SetMessages.SetErrorMessage("Delete operation failed.");
                    }
                    ts.Complete();
                }
                catch (Exception exception)
                {
                    message = SetMessages.SetErrorMessage(exception.Message.Substring(0, 50)
                        == "The DELETE statement conflicted with the REFERENCE"
                        ? "You can't delete this information because it's already used."
                        : "Delete operation failed.");
                }
                finally
                {
                    _dbContext.Close();
                }
                return message;

            }
        }

        public IEnumerable<Diagonostic> GetAll(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAll(companyId);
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

        public Diagonostic Get(string companyId, string doctorId)
        {
            try
            {
                _dbContext.Open();
                return _repository.Get(companyId, doctorId);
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
