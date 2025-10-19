using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.Data;
using Project.Core.Data.Security.Interfaces;
using Project.Core.Data.Security.Repositories;
using Project.Core.Data.Utility.Interfaces;
using Project.Core.Models.Common;
using Project.Core.Models.Security;
using Utility.BLL;
using Utility.Models;
using System.Net.Mail;
using Project.Core.Data.Utilities.Email.Repositories;
using Project.Core.Models.Utilities.Email;
using Project.Core.BLL.Utilities.Email.Manager;
using System.Web;
using Project.Core.BLL.Utilities.Email.Interfaces;
using Project.Core.Data.Utilities.Email.Interfaces;
using Utility.Data.Repositories;

namespace Project.Core.BLL.Security.Manager
{
    public class UserManager : BllCommon, IUserManager
    {
        private readonly IUserRepository _iUserRepository;
        private readonly IUserDetailsRepository _iUserDetailsRepository;
        private readonly ISecurityPolicyRepository _iSecurityPolicyRepository;
        private readonly IApplicationPolicyRepository _iApplicationPolicyRepository;
        private readonly IEmailTemplateRepository _iEmailTemplateRepository;
        private readonly IEmailTemplateManager _iEmailTemplateManager;
        private readonly IEmailManager _iEmailManager;
        private readonly IDateTimeRepository _iDateTimeRepository;
        private readonly IUserLogRepository _iUserLogRepository;
        private readonly IUserRoleRepository _iUserRoleRepository;


        public UserManager()
        {
            _iUserRepository = new UserRepository(_dbContext);
            _iUserDetailsRepository = new UserDetailsRepository(_dbContext);
            _iSecurityPolicyRepository = new SecurityPolicyRepository(_dbContext);
            _iApplicationPolicyRepository = new ApplicationPolicyRepository(_dbContext);
            _iDateTimeRepository = new DateTimeRepository(_dbContext);
            _iUserRoleRepository = new UserRoleRepository(_dbContext);
            _iUserLogRepository = new UserLogRepository(_dbContext);

            _iEmailManager = new EmailManager();
            _iEmailTemplateRepository = new EmailTemplateRepository(_dbContext);
            _iEmailTemplateManager = new EmailTemplateManager();

        }


        public IEnumerable<User> GetByUserAccessLevel(string logedinUserAccessLevel)
        {
            return _iUserRepository.GetByUserAccessLevel(logedinUserAccessLevel);
        }

        public IEnumerable<User> GetAll(bool isActiveOnly)
        {
            throw new NotImplementedException();
        }

        public Message DoLogin(Login login, ref User user)
        {
            Message message;
            try
            {
                _dbContext.Open();
                user = _iUserRepository.GetByUserName(login.Username);
                if (user != null)
                {
                    if (!DataHashUtilities.ValidatePassword(login.Password, user.Password))
                    {
                        message = SetMessages.SetErrorMessage("Invalid username or password");
                        var session = new AppSession();
                        session.UserId = user.UserId;
                        session.UserFullName = user.UserFullName;
                        session.CompanyID = user.AccessLevel.Substring(0, 4);
                        session.IpAddress = HttpContext.Current.Request.UserHostAddress;
                        _iUserLogRepository.Create(0, "LogIn", "DoLogin", "Someone tried to access your account. IP Address :" + HttpContext.Current.Request.UserHostAddress, session);
                    }
                    else
                    {
                        message = SetMessages.SetSuccessMessage();
                    }
                    if (Convert.ToInt32(message.MessageType) == 3)
                    {

                    }
                    if (!user.IsActive || user.IsLockedOut)
                    {
                        message = SetMessages.SetErrorMessage("Either your account is in-active or locked");
                    }
                }
                else
                {
                    message = SetMessages.SetErrorMessage("Invalid username or password");
                }

            }
            catch (SqlException sqlException)
            {

                message = sqlException.Message.Length >= 100
                    ? SetMessages.SetErrorMessage(sqlException.Message.Substring(0, 100) == "A network-related or instance-specific error occurred while establishing a connection to SQL Server."
                    ? "Server connection failure ! Pleace check your server connection...."
                    : sqlException.Message)
                    : SetMessages.SetErrorMessage(sqlException.Message);

            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
            finally { _dbContext.Close(); }
            return message;
        }

        public User Get(string userId)
        {
            throw new NotImplementedException();
        }

        public User GetByUserName(string userName)
        {

            try
            {
                _dbContext.Open();
                return _iUserRepository.GetByUserName(userName);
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

        public User GetEmailID(string userName)
        {

            try
            {
                _dbContext.Open();
                return _iUserRepository.GetEmailID(userName);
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

        public IEnumerable<User> GetAllUsers(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _iUserRepository.GetAll(companyId);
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

        public IEnumerable<User> GetAllUsersByRole(string companyId, int roleId)
        {
            try
            {
                _dbContext.Open();
                return _iUserRepository.GetAllByRole(companyId, roleId);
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

        public IEnumerable<User> GetAll(int roleId, bool isActiveOnly)
        {
            throw new NotImplementedException();
        }

        public bool IsDuplicateUserName(string userName)
        {
            throw new NotImplementedException();
        }


        public Message CreateNewUser(User user, AppSession session, string appClientId = "0000")
        {
            Message message;
            try
            {
                var rawPassword = user.Password;
                var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(session.RoleId, "0" + (int)ScreenList.UserSetup);
                if (permission == null)
                {
                    return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                }
                if (!permission.CanAdd)
                {
                    return SetMessages.SetInformationMessage("You don't have add permission on this screen.");
                }


                //var creatorUserRole = _iUserRoleRepository.Get(session.RoleId);

                //var creationUserRole = _iUserRoleRepository.Get(user.UserRole.RoleId);
                //need to fix policy checking
                //message = ValidateSecurityPolicyForUserWhileInsert(user, appClientId);
                message = SetMessages.SetSuccessMessage();
                if (message.MessageType == MessageTypes.Success)
                {
                    var isUserExists = _iUserRepository.IsDuplicateUserName(user.UserName);
                    if (!isUserExists)
                    {
                        if (string.CompareOrdinal(user.Password, user.ConfirmPassword) == 0)
                        {
                            user.Password = DataHashUtilities.HashPassword(user.Password);
                            _dbContext.Open();                            
                            _iUserRepository.CreateNewUser(user, session, appClientId);
                            _iUserLogRepository.Create((int)ScreenList.UserSetup, "CreateNewUser", "Create", "New user created with user name :" + user.UserName, session);

                            message = SetMessages.SetSuccessMessage();

                            if (message.MessageType == MessageTypes.Success)
                            {

                                if (user.EmployeeID != null)
                                {
                                    var newUser = _iUserRepository.GetByUserName(user.UserName);
                                    var userDetails = _iUserDetailsRepository.Get(newUser.UserId);
                                    //var emailTemplate = _iEmailTemplateRepository.Get(session.CompanyID,
                                    //    (int) EmailTemplates.UserCreated);
                                    //if (emailTemplate != null)
                                    //{
                                    //    var body = _iEmailTemplateManager.ProcessTemplateBody(
                                    //        emailTemplate.TemplateBody,
                                    //        session.CompanyID, newUser.EmployeeID, new
                                    //        {
                                    //            DO_UserFullName = newUser.UserFullName,
                                    //            DO_UserName = newUser.UserName,
                                    //            DO_Password = rawPassword
                                    //        });
                                    //    _iEmailManager.SendEmail(session.CompanyID, newUser.Email,
                                    //        "New Account has been created", body);
                                    //}
                                }
                                else
                                {
                                    message = SetMessages.SetSuccessMessage("New Account has been created");
                                }



                            }
                        }
                        else
                        {
                            message = SetMessages.SetInformationMessage("Password and confirm password is not match");
                        }
                    }
                    else
                    {
                        message = SetMessages.SetInformationMessage("Duplicate username");
                    }
                }
            }
            catch
            {
                message = SetMessages.SetErrorMessage();
            }
            finally
            {
                _dbContext.Close();
            }
            return message;
        }

        public Message UpdateUser(User user, AppSession session, string appClientId = "0000")
        {
            Message message = new Message();
            try
            {

                var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(session.RoleId, "0" + (int)ScreenList.UserSetup);
                if (permission == null)
                {
                    return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                }
                if (!permission.CanModify)
                {
                    return SetMessages.SetInformationMessage("You don't have modify permission on this screen.");
                }

                //message = ValidateSecurityPolicyForUserWhileUpdate(user, appClientId);
                message = SetMessages.SetSuccessMessage();
                _dbContext.Open();
                if (message.MessageType == MessageTypes.Success)
                {
                    //_iUserRepository.PerformAudit(user.UserId);
                    _iUserRepository.UpdateUser(user, session);
                    _iUserLogRepository.Create((int)ScreenList.UserSetup, "UpdateUser", "Update", "Update user information for user:" + user.UserId, session);
                    message = SetMessages.SetSuccessMessage();


                    //if (message.MessageType == MessageTypes.Success)
                    //{
                    //    if (user.EmployeeID != null)
                    //    {
                    //        //var newUser = _iUserRepository.GetByUserName(user.UserName);
                    //        var userDetails = _iUserDetailsRepository.Get(user.UserId);
                    //        var emailTemplate = _iEmailTemplateRepository.Get(session.CompanyID,
                    //            (int) EmailTemplates.UserUpdated);
                    //        var body = _iEmailTemplateManager.ProcessTemplateBody(emailTemplate.TemplateBody,
                    //            session.CompanyID, user.EmployeeID, new
                    //            {
                    //                DO_UserFullName = user.UserFullName,
                    //                DO_UserName = user.UserName
                    //            });
                    //        _iEmailManager.SendEmail(session.CompanyID, user.Email, "Account has been modified", body);

                    //    }
                    //    else
                    //    {
                    //        message = SetMessages.SetUpdateMessage();
                    //    }



                    //}
                }

            }
            catch (Exception exception)
            {
                message = SetMessages.SetErrorMessage();
            }
            finally
            {
                _dbContext.Close();
            }
            return message;
        }

        public Message ChangePassword(string userName, string currentPassword, string newPassword, string confirmNewPassword, AppSession session)
        {
            Message message;
            if (newPassword.Length == 0 || confirmNewPassword.Length == 0)
            {
                message = SetMessages.SetInformationMessage("Password length can not be zero");
                return message;
            }
            try
            {
                if (string.CompareOrdinal(newPassword, confirmNewPassword) == 0)
                {
                    _dbContext.Open();

                    var user = _iUserRepository.GetByUserName(userName);
                    if (user != null)
                    {
                        if (DataHashUtilities.ValidatePassword(currentPassword, user.Password))
                        {
                            user.Password = newPassword;
                            message = ValidateSecurityPolicyForUserWhileChangedPassword(user, session);
                            if (message.MessageType == MessageTypes.Success)
                            {
                                //_iUserRepository.PerformAudit(user.UserId);
                                _iUserRepository.ChangePassword(userName, DataHashUtilities.HashPassword(newPassword));

                                //_iUserDetailsRepository.PerformAudit(user.UserId);
                                var userDetails = _iUserDetailsRepository.Get(user.UserId);
                                userDetails.LastPasswordChangedDate = _iDateTimeRepository.GetServerDate();
                                _iUserDetailsRepository.UpdateUserDetailsForChangePassword(userDetails);
                                _iUserLogRepository.Create((int)ScreenList.UserSetup, "ChangedPassword", "Update", "Update user password information for user:" + user.UserId, session);
                                message = SetMessages.SetSuccessMessage("Your password has been changed");


                                //if (message.MessageType == MessageTypes.Success)
                                //{
                                //    if (user.EmployeeID != "")
                                //    {
                                //        var emailTemplate = _iEmailTemplateRepository.Get(session.CompanyID,
                                //            (int) EmailTemplates.PasswordChanged);
                                //        if (emailTemplate != null)
                                //        {
                                //            var body =
                                //                _iEmailTemplateManager.ProcessTemplateBody(emailTemplate.TemplateBody,
                                //                    session.CompanyID, user.EmployeeID, new
                                //                    {
                                //                        DO_UserFullName = user.UserFullName,
                                //                        DO_PasswordChangedDate =
                                //                            string.Format("{0:MMM dd, yyyy hh:mm tt}",
                                //                                userDetails.LastPasswordChangedDate),
                                //                        DO_UserName = user.UserName,
                                //                        DO_Password = newPassword
                                //                    });
                                //            _iEmailManager.SendEmail(session.CompanyID, user.Email,
                                //                "Password has been changed", body);
                                //        }
                                //    }
                                //    else
                                //    {
                                //        message = SetMessages.SetSuccessMessage("Password has been changed");
                                //    }


                                //}
                                message = SetMessages.SetSuccessMessage("Password has been changed");

                            }
                            else
                            {
                                return message;

                            }
                        }
                        else
                        {
                            message = SetMessages.SetInformationMessage("Incorrect current password");
                        }
                    }
                    else
                    {
                        message = SetMessages.SetInformationMessage("Invalid username or password");
                    }
                }
                else
                {
                    message = SetMessages.SetInformationMessage("New password and confirm new password are not same");
                }
            }
            catch
            {
                message = SetMessages.SetErrorMessage();
            }
            finally
            {
                _dbContext.Close();
            }
            return message;
        }

        public Message ForgotPassword(string userName, string newPassword, string confirmNewPassword)
        {
            Message message;
            try
            {
                if (string.CompareOrdinal(newPassword, confirmNewPassword) == 0)
                {
                    _dbContext.Open();

                    var user = _iUserRepository.GetByUserName(userName);
                    if (user != null)
                    {
                        var session = new AppSession
                        {
                            UserId = user.UserId,
                            IpAddress = HttpContext.Current.Request.UserHostAddress
                        };
                        if (true)
                        {
                            user.Password = newPassword;
                            message = ValidateSecurityPolicyForUserWhileChangedPassword(user, session);
                            if (message.MessageType == MessageTypes.Success)
                            {
                                _iUserRepository.PerformAudit(user.UserId);
                                _iUserRepository.ChangePassword(userName, DataHashUtilities.HashPassword(newPassword), false);

                                _iUserDetailsRepository.PerformAudit(user.UserId);
                                var userDetails = _iUserDetailsRepository.Get(user.UserId);
                                userDetails.LastPasswordChangedDate = _iDateTimeRepository.GetServerDate();
                                _iUserDetailsRepository.UpdateUserDetailsForChangePassword(userDetails);
                                _iUserLogRepository.Create((int)ScreenList.UserSetup, "ChangedPassword", "ForgotPassword", "Update password information", session);
                                message = SetMessages.SetSuccessMessage("Your password has been changed.");


                                if (message.MessageType == MessageTypes.Success)
                                {

                                    var emailTemplate = _iEmailTemplateRepository.Get(session.CompanyID, string.Empty);
                                    var body = _iEmailTemplateManager.ProcessTemplateBody(emailTemplate.EmailBody,
                                        session.CompanyID, user.EmployeeID, new
                                        {
                                            DO_UserFullName = user.UserFullName,
                                            DO_PasswordChangedDate = string.Format("{0:MMM dd, yyyy hh:mm tt}", userDetails.LastPasswordChangedDate),
                                            DO_UserName = user.UserName,
                                            DO_Password = newPassword
                                        });
                                    _iEmailManager.SendEmail(session.CompanyID, user.Email, "Password has been changed", body, SmtpServerType.Security);
                                }

                            }
                            else
                            {
                                return message;

                            }
                        }
                    }
                    else
                    {
                        message = SetMessages.SetInformationMessage("Invalid username or password");
                    }
                }
                else
                {
                    message = SetMessages.SetInformationMessage("New password and confirm new password are not same");
                }
            }
            catch
            {
                message = SetMessages.SetErrorMessage();
            }
            finally
            {
                _dbContext.Close();
            }
            return message;
        }


        private Message ValidateSecurityPolicyForUserWhileInsert(User user, string appClientId)
        {
            Message message = SetMessages.SetSuccessMessage();
            var securityPolicy = _iSecurityPolicyRepository.Get(user.ClientCompany.CompanyID);
            if (securityPolicy.MinimumPasswordLength == 0)
            {
                securityPolicy.MinimumPasswordLength = 1;
            }

            #region Minimum Password length check

            if (user.Password.Length < securityPolicy.MinimumPasswordLength)
            {
                message = SetMessages.SetInformationMessage("Your password does not meet minimum length. Min length is " + securityPolicy.MinimumPasswordLength);
            }

            #endregion

            #region Is Alpahnumeric check

            if (securityPolicy.IsAlphaNumericPasswordRequired)
            {
                if (!Regex.IsMatch(user.Password, @"(?=.*[a-zA-Z])(?=.*\d)"))
                {
                    message = SetMessages.SetInformationMessage("Your password must be contain at least one number and one character");
                }
            }

            #endregion

            #region Password Strength check

            if (securityPolicy.IspasswordStrengthRequired)
            {
                if (!Regex.IsMatch(user.Password, @"((?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{6,32})"))
                {
                    message = SetMessages.SetInformationMessage("Your password must be contain at least one digit and one uppercase character and one lowercase character and password length between 6-32");
                }
            }

            #endregion

            #region Unique email check

            if (securityPolicy.IsUniqueEmailRequired)
            {
                if (_iUserRepository.IsEmailExists(appClientId, user.Email))
                {
                    message = SetMessages.SetInformationMessage("Your email address must be unique.");
                }
            }

            #endregion
            
            #region Username check

            //if (applicationPolicy.UseEmailAsUserName)
            //{
            //    if (!IsValidEmail(user.UserName))
            //    {
            //        message = SetMessages.SetInformationMessage("Use email address as username");
            //    }
            //}
            //else
            //{
            //if (!IsValidNonEmailUserName(user.UserName))
            //{
            //    message = SetMessages.SetInformationMessage("Invalid username format.");
            //}
            //}

            #endregion
            //UserAccessLevelTypes currentUserAccessLevelType = AppSession.GetUserAccesLeveType(user.AccessLevel);

            //var applicationPolicy = _iApplicationPolicyRepository.Get(appClientId);

            //if (currentUserAccessLevelType == UserAccessLevelTypes.Company || currentUserAccessLevelType == UserAccessLevelTypes.Branch)
            //{

            //    var securityPolicy = _iSecurityPolicyRepository.Get(user.ClientCompany.CompanyID);
            //    if (securityPolicy.MinimumPasswordLength == 0)
            //    {
            //        securityPolicy.MinimumPasswordLength = 1;
            //    }

            //    #region Minimum Password length check

            //    if (user.Password.Length < securityPolicy.MinimumPasswordLength)
            //    {
            //        message = SetMessages.SetInformationMessage("Your password does not meet minimum length. Min length is " + securityPolicy.MinimumPasswordLength);
            //    }

            //    #endregion

            //    #region Is Alpahnumeric check

            //    if (securityPolicy.IsAlphaNumericPasswordRequired)
            //    {
            //        if (!Regex.IsMatch(user.Password, @"(?=.*[a-zA-Z])(?=.*\d)"))
            //        {
            //            message = SetMessages.SetInformationMessage("Your password must be contain at least one number and one character");
            //        }
            //    }

            //    #endregion

            //    #region Password Strength check

            //    if (securityPolicy.IspasswordStrengthRequired)
            //    {
            //        if (!Regex.IsMatch(user.Password, @"((?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{6,32})"))
            //        {
            //            message = SetMessages.SetInformationMessage("Your password must be contain at least one digit and one uppercase character and one lowercase character and password length between 6-32");
            //        }
            //    }

            //    #endregion

            //    #region Unique email check

            //    if (securityPolicy.IsUniqueEmailRequired)
            //    {
            //        if (_iUserRepository.IsEmailExists(appClientId, user.Email))
            //        {
            //            message = SetMessages.SetInformationMessage("Your email address must be unique.");
            //        }
            //    }

            //    #endregion

            //    #region Validate EmployeeId

            //    //if (securityPolicy.IsEmployeeIdRequired == true)
            //    //{
            //    //    if (string.IsNullOrEmpty(user.EmployeeID))
            //    //    {
            //    //        message = SetMessages.SetInformationMessage("Employee Id is required.");
            //    //    }
            //    //}


            //    if (!string.IsNullOrEmpty(user.EmployeeID))
            //    {
            //        var isExist = _iEmployeeRepository.Get(user.ClientCompany.CompanyID, user.EmployeeID);
            //        if (isExist == null)
            //        {
            //            message = SetMessages.SetInformationMessage("Invalid employee id is entered");
            //        }
            //        var isDuplicateEmployeeId = _iUserRepository.IsDuplicateEmployeeId(user.ClientCompany.CompanyID, user.EmployeeID);
            //        if (isDuplicateEmployeeId != null)
            //        {
            //            message = SetMessages.SetInformationMessage("User is already created with this employee id");
            //        }

            //    }

            //    #endregion

            //    #region Username check

            //    if (applicationPolicy.UseEmailAsUserName)
            //    {
            //        if (!IsValidEmail(user.UserName))
            //        {
            //            message = SetMessages.SetInformationMessage("Use email address as username");
            //        }
            //    }
            //    //else
            //    //{
            //        //if (!IsValidNonEmailUserName(user.UserName))
            //        //{
            //        //    message = SetMessages.SetInformationMessage("Invalid username format.");
            //        //}
            //    //}

            //    #endregion

            //}
            return message;
        }


        private bool IsValidEmail(string userName)
        {
            try
            {
                var email = new MailAddress(userName);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private bool IsValidNonEmailUserName(string userName)
        {
            return Regex.IsMatch(userName, @"^[a-zA-Z][a-zA-Z0-9_]+$", RegexOptions.IgnoreCase);
        }


        private Message ValidateSecurityPolicyForUserWhileChangedPassword(User user, AppSession session)
        {
            Message message = SetMessages.SetSuccessMessage();
            UserAccessLevelTypes currentUserAccessLevelType = AppSession.GetUserAccesLeveType(user.AccessLevel);

            if (currentUserAccessLevelType == UserAccessLevelTypes.Company || currentUserAccessLevelType == UserAccessLevelTypes.Branch)
            {

                var securityPolicy = _iSecurityPolicyRepository.Get(session.CompanyID);
                if (securityPolicy.MinimumPasswordLength == 0)
                {
                    securityPolicy.MinimumPasswordLength = 1;
                }

                #region Minimum Password length check

                if (user.Password.Length < securityPolicy.MinimumPasswordLength)
                {
                    message = SetMessages.SetInformationMessage("Your password does not meet minimum length. Min length is " + securityPolicy.MinimumPasswordLength);
                }

                #endregion

                #region Is Alpahnumeric check

                if (securityPolicy.IsAlphaNumericPasswordRequired)
                {
                    if (!Regex.IsMatch(user.Password, @"(?=.*[a-zA-Z])(?=.*\d)"))
                    {
                        message = SetMessages.SetInformationMessage("Your password must be contain at least one number and one character");
                    }
                }

                #endregion

                #region Password Strength check

                if (securityPolicy.IspasswordStrengthRequired)
                {
                    if (!Regex.IsMatch(user.Password, @"((?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{6,32})"))
                    {
                        message = SetMessages.SetInformationMessage("Your password must be contain at least one digit and one uppercase character and one lowercase character and password length between 6-32");
                    }
                }

                #endregion

            }
            return message;
        }

        private Message ValidateSecurityPolicyForUserWhileUpdate(User user, string appClientId)
        {
            Message message = SetMessages.SetSuccessMessage();

            var securityPolicy = _iSecurityPolicyRepository.Get(user.ClientCompany.CompanyID);

            #region Unique email check

            if (securityPolicy.IsUniqueEmailRequired)
            {
                if (_iUserRepository.IsEmailExists(appClientId, user.Email, user.UserId))
                {
                    message = SetMessages.SetInformationMessage("Email address must be unique.");
                }
            }

            #endregion
            
            return message;
        }

        public Message LockOrUnLockUser(string userId, AppSession session)
        {
            Message message;
            try
            {
                _dbContext.Open();

                var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(session.RoleId, "0" + (int)ScreenList.UserSetup);
                if (permission == null)
                {
                    return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                }
                if (!permission.CanModify)
                {
                    return SetMessages.SetInformationMessage("You don't have modify permission on this screen.");
                }


                //var creatorUserRole = _iUserRoleRepository.Get(session.RoleId);

                //var creationUserRole = _iUserRoleRepository.GetRoleByUserId(userId);

                //_iUserRepository.PerformAudit(userId);
                _iUserRepository.LockOrUnLockUser(userId, session);
                message = SetMessages.SetSuccessMessage();
            }
            catch (Exception exception)
            {
                message = SetMessages.SetErrorMessage();
            }
            finally
            {
                _dbContext.Close();
            }
            return message;
        }

        public Message LockUser(string userId, AppSession session)
        {
            Message message;
            try
            {
                _dbContext.Open();
                //_iUserRepository.PerformAudit(userId);
                _iUserRepository.LockOrUnLockUser(userId, session);
                message = SetMessages.SetSuccessMessage();
            }
            catch (Exception exception)
            {
                message = SetMessages.SetErrorMessage();
            }
            finally
            {
                _dbContext.Close();
            }
            return message;
        }


        public Message ActiveOrInActiveUser(string userId, AppSession session)
        {
            Message message;
            try
            {
                _dbContext.Open();


                var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(session.RoleId, "0" + (int)ScreenList.UserSetup);
                if (permission == null)
                {
                    return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                }
                if (!permission.CanModify)
                {
                    return SetMessages.SetInformationMessage("You don't have modify permission on this screen.");
                }

                //var creatorUserRole = _iUserRoleRepository.Get(session.RoleId);

                //var creationUserRole = _iUserRoleRepository.GetRoleByUserId(userId);
                
                //_iUserRepository.PerformAudit(userId);
                _iUserRepository.ActiveOrInActiveUser(userId, session);
                _iUserLogRepository.Create((int)ScreenList.UserSetup, "ActiveOrInActiveUser", "Update", "Active Or InActive User information for user:" + userId, session);
                message = SetMessages.SetSuccessMessage();
            }
            catch
            {
                message = SetMessages.SetErrorMessage();
            }
            finally
            {
                _dbContext.Close();
            }
            return message;
        }

        public Message ResetPassword(string userId, AppSession session)
        {
            Message message;
            try
            {
                _dbContext.Open();

                var permission = _iUserRoleRepository.GetRoleWiseScreenPermission(session.RoleId, "0" + (int)ScreenList.UserSetup);
                if (permission == null)
                {
                    return SetMessages.SetInformationMessage("You don't have any permission on this screen.");
                }
                if (!permission.CanModify)
                {
                    return SetMessages.SetInformationMessage("You don't have modify permission on this screen.");
                }

                //var creatorUserRole = _iUserRoleRepository.Get(session.RoleId);

                //var creationUserRole = _iUserRoleRepository.GetRoleByUserId(userId);
                
                var appPolicy = _iApplicationPolicyRepository.Get(userId.Substring(0, 4));
                if (appPolicy != null)
                {
                    //_iUserRepository.PerformAudit(userId);
                    _iUserRepository.ResetPassword(userId, DataHashUtilities.HashPassword(appPolicy.ResetPassword), session);
                    message = SetMessages.SetSuccessMessage("Password reset successfully with password :" + appPolicy.ResetPassword);
                    _iUserLogRepository.Create((int)ScreenList.UserSetup, "ResetPassword", "Update", "Reset Password information for user:" + userId, session);
                    session.UserId = userId;
                    _iUserLogRepository.Create((int)ScreenList.UserSetup, "ResetPassword", "Update", "Your Password was reset by:" + session.UserName, session);
                }
                else
                {
                    message = SetMessages.SetInformationMessage("Application policy information not found. Please set application policy information.");
                }
            }
            catch
            {
                message = SetMessages.SetErrorMessage();
            }
            finally
            {
                _dbContext.Close();
            }
            return message;
        }

        public Message ResetPasswordWithRandom(string userName, string verificationCode, string password)
        {
            Message message;
            try
            {
                _dbContext.Open();

                var session = new AppSession();

                var isValidCode = _iUserRepository.IsValidVerificationCode(userName, verificationCode);

                if (isValidCode)
                {
                    _iUserRepository.ResetPasswordWithUserName(userName, DataHashUtilities.HashPassword(password), session);
                    _iUserRepository.InsertPasswordChangeHistory(userName, verificationCode);
                    message = SetMessages.SetSuccessMessage("Password reset successfully.");
                }
                else
                {
                    message = SetMessages.SetWarningMessage("Your verification code has been timed out. To change your password, please click Forget Password.");
                }                
            }
            catch
            {
                message = SetMessages.SetErrorMessage();
            }
            finally
            {
                _dbContext.Close();
            }
            return message;
        }

        public Message SetVerificationCode(string userName, string verificationCode)
        {
            Message message;
            try
            {
                _dbContext.Open();

                var session = new AppSession();

                _iUserRepository.SetVerificationCode(userName, verificationCode);
                message = SetMessages.SetSuccessMessage("Password verification code saved successfully.");                
            }
            catch
            {
                message = SetMessages.SetErrorMessage();
            }
            finally
            {
                _dbContext.Close();
            }
            return message;
        }

        public UserLoginInformation InsertLoginInformation(UserLoginInformation info)
        {
            try
            {
                _dbContext.Open();
                info.SlNo = _iUserRepository.GetNewLoginSl();
                _iUserRepository.InsertLoginInformation(info);
            }
            catch (Exception ex)
            {
                return info;
            }
            finally
            {
                _dbContext.Close();
            }
            return info;
        }

        public int CurrentLogInHistory(UserLoginInformation info)
        {
            int count = 0;
            try
            {
                _dbContext.Open();
                count = _iUserRepository.CurrentLogInHistory(info);
            }
            catch (Exception ex)
            {
                return count;
            }
            finally
            {
                _dbContext.Close();
            }
            return count;
        }

        public UserLoginInformation UpdateLoginInformation(UserLoginInformation info)
        {
            try
            {
                _dbContext.Open();
                if (info.LogoutTime == null)
                {
                    info.LogoutTime = DateTime.Now;
                }
                _iUserRepository.UpdateLoginInformation(info);
            }
            catch
            {
                return info;
            }
            finally
            {
                _dbContext.Close();
            }
            return info;
        }

        public UserLoginInformation UpdateAllCurrentlyLoggedinInformation(UserLoginInformation info)
        {
            try
            {
                _dbContext.Open();
                if (info.LogoutTime == null)
                {
                    info.LogoutTime = DateTime.Now;
                }
                _iUserRepository.UpdateCurrentlyLoggedinInformation(info);
            }
            catch
            {
                return info;
            }
            finally
            {
                _dbContext.Close();
            }
            return info;
        }

        public WrongLoginInformation InsertWrongLoginInformation(WrongLoginInformation info)
        {
            try
            {
                _dbContext.Open();
                _iUserRepository.InsertWrongLoginInformation(info);
            }
            catch (Exception ex)
            {
                return info;
            }
            finally
            {
                _dbContext.Close();
            }
            return info;
        }

        public int GetCurrentlyLoggedInUserCount(string appClientId)
        {
            try
            {
                _dbContext.Open();
                return _iUserRepository.GetCurrentlyLoggedInUser(appClientId);
            }
            catch
            {
                return 0;
            }
            finally
            {
                _dbContext.Close();
            }

        }

        public void UpdateUserActivityTimeWhenIdle()
        {
            try
            {
                if (_dbContext._connection.State != ConnectionState.Connecting || _dbContext._connection.State != ConnectionState.Open)
                {
                    _dbContext.Open();
                    var session = CurrentSession.GetCurrentSession();
                    if (session != null)
                    {
                        _iUserRepository.UserActivityTime(session);
                    }
                }
              

            }
            catch(Exception exception)
            {
                throw new Exception(exception.Message);
            }
            finally
            {
                _dbContext.Close();
            }
        
        }

        public int CheckLoginStatus(string userId)
        {
            try
            {
                _dbContext.Open();
                return _iUserDetailsRepository.CheckLoginStatus(userId);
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


        #region User Details

        public UserDetails GetUserDetails(string userId)
        {
            try
            {
                _dbContext.Open();
                return _iUserDetailsRepository.Get(userId);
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

        public int UpdateUserDetails(UserDetails userDetails, AppSession appSession)
        {
            try
            {
                _dbContext.Open();
                _iUserDetailsRepository.PerformAudit(userDetails.UserId);
                return _iUserDetailsRepository.Update(userDetails, appSession);
            }
            catch
            {
                return 0;
            }
            finally
            {
                _dbContext.Close();
            }

        }

        public int UpdateUserDetailsForChangePassword(UserDetails userDetails)
        {
            try
            {
                _dbContext.Open();
                _iUserDetailsRepository.PerformAudit(userDetails.UserId);
                return _iUserDetailsRepository.UpdateUserDetailsForChangePassword(userDetails);
            }
            catch
            {
                return 0;
            }
            finally
            {
                _dbContext.Close();
            }

        }

        public int UpdateUserDetailsForLogout(UserDetails userDetails)
        {
            try
            {
                _dbContext.Open();
                _iUserDetailsRepository.PerformAudit(userDetails.UserId);
                return _iUserDetailsRepository.UpdateUserDetailsForLogout(userDetails);
            }
            catch
            {
                return 0;
            }
            finally
            {
                _dbContext.Close();
            }

        }

        public int UpdateUserDetailsForLogin(UserDetails userDetails)
        {
            try
            {
                _dbContext.Open();
                _iUserDetailsRepository.PerformAudit(userDetails.UserId);
                return _iUserDetailsRepository.UpdateUserDetailsForLogin(userDetails);
            }
            catch
            {
                return 0;
            }
            finally
            {
                _dbContext.Close();
            }

        }

        #endregion


        public IEnumerable<User> GetAll(string companyId)
        {
            try
            {
                _dbContext.Open();
                return _iUserDetailsRepository.GetUserByCompanyID(companyId);
            }
            catch
            {
                return null;
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public IEnumerable<LoggedInUserInformation> GetAllLoggedInUser(string appclientId)
        {
            try
            {
                _dbContext.Open();
                return _iUserRepository.GetAllLoggedInUser(appclientId);
            }
            catch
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
