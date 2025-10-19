using System;
using System.Collections.Generic;
using System.Transactions;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using Project.Core.Models.Security;
using Utility.BLL;
using Utility.Models;

namespace Project.Core.BLL.Security.Manager
{
    public class UserRoleManager : BllCommon, IUserRoleManager
    {
        private readonly IUserRoleRepository _iUserRoleRepository;
        private readonly IUserLogRepository _iUserLogRepository;
        private readonly IScreenRepository _iScreenRepository;

        public UserRoleManager()
        {
            _iUserRoleRepository = new UserRoleRepository(_dbContext);
            _iUserLogRepository=new UserLogRepository(_dbContext);
            _iScreenRepository = new ScreenRepository(_dbContext);
        }

        public Message Create(UserRole userRole, AppSession appSession)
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

                    var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(appSession.RoleId, "0" + (int)ScreenList.UserRoleSetup);
                    if (permission == null)
                    {
                        return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                    }
var role = _iUserRoleRepository.GetByName(userRole.CompanyID, userRole.RoleName);
                    if (role == null)
                    {
                        if (permission.CanAdd)
                        {
                            _iUserRoleRepository.Create(userRole, appSession);
                            message = SetMessages.SetSuccessMessage();
                            _iUserLogRepository.Create((int) ScreenList.UserRoleSetup, "Create", "Create", "Create new User Role", appSession);
                        }
                        else
                        {
                            return SetMessages.SetInformationMessage("You don't have add permission on this screen.");
                        }


                    }
                    else
                    {
                        message = SetMessages.SetInformationMessage("Role name already exist.");
                    }
                    ts.Complete();
                }
                catch (Exception ex) {
                    message = SetMessages.SetErrorMessage();
                }
                finally { _dbContext.Close(); }
                return message;
            }
        }

        public Message Update(UserRole userRole, AppSession appSession)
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


                    var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(appSession.RoleId, "0" + (int)ScreenList.UserRoleSetup);
                    if (permission == null)
                    {
                        return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                    }
                    if (!permission.CanModify)
                    {
                        return SetMessages.SetInformationMessage("You don't have modify permission on this screen."); 
                    }

                    var role = _iUserRoleRepository.GetByName(userRole.CompanyID, userRole.RoleName);
                    if (role == null)
                    {
                        _iUserRoleRepository.Update(userRole, appSession);
                        _iUserLogRepository.Create((int) ScreenList.UserRoleSetup, "Update", "Update", "Update User Role, Role Id:" + userRole.RoleId, appSession);
                        message = SetMessages.SetSuccessMessage();
                    }
                    else
                    {
                        if (role.RoleId == userRole.RoleId)
                        {
                            _iUserRoleRepository.Update(userRole, appSession);
                            message = SetMessages.SetSuccessMessage();
                            _iUserLogRepository.Create((int) ScreenList.UserRoleSetup, "Update", "Update", "Update User Role, Role Id:" + userRole.RoleId, appSession);
                            //_iUserRoleRepository.PerformAuditRole(userRole.CompanyID, userRole.RoleId, appSession.UserId, AuditStatus.Update);
                        }
                        else
                        { message = SetMessages.SetInformationMessage("Role name already exist."); }
                    }

                    ts.Complete();
                }
                catch (Exception ex) {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally { _dbContext.Close(); }
                return message;
            }
        }

        public Message Delete(string companyId, int userRole)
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

                    var appSession = CurrentSession.GetCurrentSession();
                    var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(appSession.RoleId, "0" + (int)ScreenList.UserRoleSetup);
                    if (permission == null)
                    {
                        return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                    }
                    if (!permission.CanDelete)
                    {
                        return SetMessages.SetInformationMessage("You don't have delete permission on this screen.");
                    }

                    var msg = _iUserRoleRepository.Delete(companyId,userRole);
                    if (!string.IsNullOrEmpty(msg))
                    {
                        message = SetMessages.SetSuccessMessage("Role has been deleted.");
                        _iUserLogRepository.Create((int) ScreenList.UserSetup, "Delete", "Delete", "Delete User Role, Role Id:" + userRole, appSession);
                        
                    }
                    else
                    { message = SetMessages.SetErrorMessage(msg); }
                    ts.Complete();
                }
                catch (Exception ex) {
                    message = SetMessages.SetErrorMessage(ex.Message);
                }
                finally { _dbContext.Close(); }
                return message;
            }
        }

        public IEnumerable<UserRole> GetAll(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _iUserRoleRepository.GetAll(companyId);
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

        public UserRole Get(string companyId, int userRole)
        {
            try
            {
                _dbContext.Open();
                return _iUserRoleRepository.Get(companyId,userRole);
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

        public UserRole GetByName(string CompanyID, string roleName)
        {
            try
            {
                _dbContext.Open();
                return _iUserRoleRepository.GetByName(CompanyID,roleName);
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

        public IEnumerable<Module> GetPermittedModules(string appClientId)
        {
            return _iUserRoleRepository.GetPermittedModules(appClientId);
        }

        public IEnumerable<SubModule> GetPermittedSubModules(string appClientId)
        {
            return _iUserRoleRepository.GetPermittedSubModules(appClientId);
        }

        public IEnumerable<Screen> GetUserRoleWiseScreens(string appClientId, int roleId, string companyId, string moduleId = "*",
            string subModuleId = "*")
        {
            try
            {
                _dbContext.Open();
                return _iUserRoleRepository.GetUserRoleWiseScreens(appClientId, roleId, companyId, moduleId, subModuleId);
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


        public Message SaveUserRoleWiseScreenPermission(int roleId, string companyId, bool create, bool read, bool update, bool delete, string screenCode, AppSession session)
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

                    var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(session.RoleId, "0" + (int)ScreenList.UserRoleSetup);
                    if (permission == null)
                    {
                        return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                    }
                   
                    var creatorUserRole = _iUserRoleRepository.Get(session.CompanyID,session.RoleId);

                    var info = _iUserRoleRepository.GetRoleWiseScreenPermission(roleId, screenCode);
                    var affectedRow = 0;
                    if (info != null)
                    {
                        if (permission.CanModify)
                        {
                            affectedRow = _iUserRoleRepository.UpdateUserRoleWiseScreenPermission(roleId, companyId, MakePermission(create, read, update, delete), screenCode, session);
                            _iUserLogRepository.Create((int) ScreenList.RoleWiseScreenPermission, "SaveUserRoleWiseScreenPermission", "Update", "Update Screen Permission to Role:" + roleId + ", Screen Code:" + screenCode + ", Permission :" + MakePermission(create, read, update, delete), session);

                            message = affectedRow > 0 ? SetMessages.SetSuccessMessage("Screen Permission Information Update Successfully.") : SetMessages.SetInformationMessage("Screen Permission Information Update Failed.");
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
                            affectedRow = _iUserRoleRepository.SaveUserRoleWiseScreenPermission(roleId, companyId, MakePermission(create, read, update, delete), screenCode, session);
                            _iUserLogRepository.Create((int) ScreenList.RoleWiseScreenPermission, "SaveUserRoleWiseScreenPermission", "Create", "Given Screen Permission to Role:" + roleId + ", Screen Code:" + screenCode + ", Permission :" + MakePermission(create, read, update, delete), session);
                            message = affectedRow > 0 ? SetMessages.SetSuccessMessage("Screen Permission Information Saved Successfully.") : SetMessages.SetInformationMessage("Screen Permission Information Saved Failed.");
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

      
        private string MakePermission(bool create, bool read, bool update, bool delete)
        {
            return string.Format("{0}{1}{2}{3}", Convert.ToInt32(create), Convert.ToInt32(read), Convert.ToInt32(update), Convert.ToInt32(delete));
        }

        public IEnumerable<RoleWiseScreenPermission> GetRoleWiseScreenPermissions(int roleId)
        {
            try
            {
                _dbContext.Open();
                return _iUserRoleRepository.GetRoleWiseScreenPermissions(roleId);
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

        //Below method also update user's activity to get number of online users
        public ScreenPermission GetRoleWiseScreenPermission(int roleId, ScreenList screen)
        {
            ScreenPermission permission;
            try
            {
                var code = "0" + Convert.ToInt32(screen);
                if(code.Length > 7)
                {
                    code = code.Substring((code.Length - 7), 7);
                }
                _dbContext.Open();
                permission = _iUserRoleRepository.GetRoleWiseScreenPermission(roleId, code);
                var session = CurrentSession.GetCurrentSession();
                var moduleAndSubmoduleId = _iScreenRepository.GetModuleAndSubModuleIdByScreenCode(code);
                System.Web.HttpContext.Current.Session["SetModule"] = moduleAndSubmoduleId.Substring(0, 2);
                System.Web.HttpContext.Current.Session["SetdSubModule"] = moduleAndSubmoduleId.Substring(2, 2);
                if (permission == null)
                {
                    bool isSelfServiceScreen = _iScreenRepository.IsSelfServiceScreen(code);
                    if (!isSelfServiceScreen)
                    {
                        permission = new ScreenPermission();
                        _iUserLogRepository.Create((int)screen, "Trying to access this screen", "View", "", session);
                    }
                    else
                    {
                        _iUserLogRepository.Create((int)screen, "Access this screen from Self-Service Feature", "View", "", session);
                    }
                }
                else
                {
                    _iUserLogRepository.Create((int)screen, "Access this screen", "View", "", session);
                }
                _iUserLogRepository.UpdateUsersActivity(session);
            }
            catch (Exception ex)
            {
                return null;
            }
            finally
            {
                _dbContext.Close();
            }
            return permission;
        }

        public ScreenPermission GetRoleWiseScreenPermission(AppSession session, ScreenList screen)
        {
            ScreenPermission permission;
            try
            {
                var code = "0" + Convert.ToInt32(screen);
                _dbContext.Open();

                permission = _iUserRoleRepository.GetRoleWiseScreenPermission(session.RoleId, code);
               
                if (permission == null)
                {
                    permission = new ScreenPermission();
                    _iUserLogRepository.Create((int)screen, "Traying to access this screen", "View", "", session);
                }
                else
                {
                    _iUserLogRepository.Create((int)screen, "Access this screen", "View", "", session);
                    var moduleAndSubmoduleId = _iScreenRepository.GetModuleAndSubModuleIdByScreenCode(code);
                    System.Web.HttpContext.Current.Session["SetModule"] = moduleAndSubmoduleId.Substring(0, 2);
                    System.Web.HttpContext.Current.Session["SetdSubModule"] = moduleAndSubmoduleId.Substring(2, 2);
                }
                _iUserLogRepository.UpdateUsersActivity(session);
            }
            catch (Exception ex)
            {
                permission = new ScreenPermission();
            }
            finally
            {
                _dbContext.Close();
            }
            return permission;
        }

        public bool IsOnlySelfServiceRole(int roleId)
        {
            try
            {
                _dbContext.Open();
                return _iUserRoleRepository.IsOnlySelfServiceRole(roleId);
            }
            catch (Exception ex)
            {
                return true;
            }
            finally
            {
                _dbContext.Close();
            }
        }
    }
}
