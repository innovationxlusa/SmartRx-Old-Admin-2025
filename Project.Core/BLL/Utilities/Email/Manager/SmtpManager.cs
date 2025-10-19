using System;
using System.Transactions;
using Project.Core.BLL.Utilities.Email.Interfaces;
using Project.Core.Data.Utilities.Email.Interfaces;
using Project.Core.Data.Utilities.Email.Repositories;
using Project.Core.Models.Utilities.Email;
using Utility.BLL;
using Utility.Models;
using Project.Core.Models.Common;

namespace Project.Core.BLL.Utilities.Email.Manager
{
    public class SmtpManager  : BllCommon,ISmtpManager
    {

        private readonly ISmtpRepository _iSmtpRepository;

        public SmtpManager()
        {
            _iSmtpRepository = new SmtpRepository(_dbContext);
        }

        public Message Create(Smtp smtp, AppSession appSession)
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

                    var info = _iSmtpRepository.Get(smtp.CompanyID, SmtpServerType.CommonHR);

                    if (info != null)
                    {
                        var affectedRow = _iSmtpRepository.Update(smtp, appSession);

                        message = affectedRow > 0
                                    ? SetMessages.SetSuccessMessage("Information Update Successfully.")
                                    : SetMessages.SetSuccessMessage("Information Update Failed.");
                    }
                    else
                    {
                        _iSmtpRepository.Create(smtp, appSession);
                        message = SetMessages.SetSuccessMessage("Information Create Successfully.");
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

        public Smtp Get(string companyId, SmtpServerType senderEmailType)
        {
            try
            {
                _dbContext.Open();
                return _iSmtpRepository.Get(companyId, senderEmailType);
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
