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
    public class PrescriptionListManager: BllCommon, IPrescriptionListManager
    {
        private readonly IPrescriptionListRepository _repository;
        private readonly IUserLogRepository _iUserLogRepository;
        private readonly IUserRoleRepository _iUserRoleRepository;

        public PrescriptionListManager()
        {
            _repository = new PrescriptionListRepository(_dbContext);
            _iUserLogRepository = new UserLogRepository(_dbContext);
            _iUserRoleRepository = new UserRoleRepository(_dbContext);
        }

        public Message Create(PrescriptionList model, AppSession appSession)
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

                    affectedRow = _repository.Update(model, appSession);
                    if (affectedRow > 0)
                    {
                        message = SetMessages.SetSuccessMessage("Information Updated Successfully.");
                        _iUserLogRepository.Create((int)ScreenList.PrescriptionList, "Update", "Create", "Update Prescription List Information, Prescription Id :" + model.PrescriptionID, CurrentSession.GetCurrentSession());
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
        
        public IEnumerable<PrescriptionList> GetAll(string companyId, string fromDate, string toDate, string status)
        {
            try
            {
                _dbContext.Open();
                return _repository.GetAll(companyId, fromDate, toDate, status);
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
        
        public PrescriptionList Get(string companyId, string userId, string prescriptionId)
        {
            try
            {
                _dbContext.Open();
                return _repository.Get(companyId, userId, prescriptionId);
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
