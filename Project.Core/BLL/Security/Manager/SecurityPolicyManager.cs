using System;
using System.Transactions;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Models.Security;
using Utility.BLL;
using Utility.Models;
using Project.Core.Data.Security.Repositories;

namespace Project.Core.BLL.Security.Manager
{
    public class SecurityPolicyManager : BllCommon, ISecurityPolicyManager
    {
        private readonly ISecurityPolicyRepository _iSecurityPolicyRepository;
        private readonly IUserLogRepository _iUserLogRepository;
        private readonly IUserRoleRepository _iUserRoleRepository;

        public SecurityPolicyManager()
        {
            _iSecurityPolicyRepository = new SecurityPolicyRepository(_dbContext);
            _iUserLogRepository = new UserLogRepository(_dbContext);
            _iUserRoleRepository = new UserRoleRepository(_dbContext);
        }

        public Message CreateOrUpdate(SecurityPolicy securityPolicy, AppSession appSession)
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

                    var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(appSession.RoleId, "0" + (int)ScreenList.SecurityPolicySetup);
                    if (permission == null)
                    {
                        return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                    }
                    var info = _iSecurityPolicyRepository.Get(securityPolicy.CompanyID);

                    if (info != null)
                    {
                        if (permission.CanModify)
                        {
                            var affectedRow = _iSecurityPolicyRepository.Update(securityPolicy, appSession);
                            _iUserLogRepository.Create((int)ScreenList.SecurityPolicySetup, "CreateOrUpdate", "Update", string.Empty, appSession);
                            _iSecurityPolicyRepository.PerformAudit(securityPolicy.CompanyID, appSession.UserId, AuditStatus.Update);
                            message = affectedRow > 0 ? SetMessages.SetSuccessMessage("Security Policy Updated Successfully.") : SetMessages.SetInformationMessage("Security Policy Information Update Failed.");
                        }
                        else
                        {
                            return SetMessages.SetInformationMessage("You don't have modify permission on this screen.");
                        }
                    }
                    else
                    {
                        if (permission.CanAdd)
                        {
                            _iSecurityPolicyRepository.Create(securityPolicy, appSession);
                            _iUserLogRepository.Create((int)ScreenList.SecurityPolicySetup, "CreateOrUpdate", "Create", string.Empty, appSession);
                            message = SetMessages.SetSuccessMessage("Security Policy Created Successfully.");
                        }
                        else
                        {
                            return SetMessages.SetInformationMessage("You don't have add permission on this screen.");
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

        public SecurityPolicy Get(string companyId)
        {
            return _iSecurityPolicyRepository.Get(companyId);
        }
    }
}
