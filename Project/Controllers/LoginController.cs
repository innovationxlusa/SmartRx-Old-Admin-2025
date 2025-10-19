using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web.Mvc;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.Models.Security;
using Utility.BLL.Interfaces;
using Utility.Models;
using Project.Core.Models.Utilities.Liscense;
using Project.Core.BLL.Security.Manager;
using Utility.BLL.Manager;
using Project.Core.BLL.Utilities.Email.Interfaces;
using Project.Core.BLL.Utilities.Email.Manager;
using Project.Core.Models.Common;

namespace Project.Controllers
{

    public class LoginController : Controller
    {
        private readonly IUserManager _iUserManager;
        private readonly IClientCompanyManager _iClientCompanyManager;
        private readonly ISecurityPolicyManager _iSecurityPolicyManager;
        private readonly IDateTimeUtilityManager _iDateTimeUtilityManager;
        private readonly IEmailManager _iEmailManager;


        public LoginController()
        {
            _iUserManager = new UserManager();
            _iClientCompanyManager = new ClientCompanyManager();
            _iSecurityPolicyManager = new SecurityPolicyManager();
            _iDateTimeUtilityManager = new DateTimeUtilityManager();
            _iEmailManager = new EmailManager();
        }

        public ActionResult Index()
        {

            //Session.RemoveAll();
            var licenseInformation = new LicenseInformation();

            if (licenseInformation.GetSolutionAccessLevel())
            {
                Session["ApplicationIcon"] = "title.png";
                Session["ApplicationName"] = "SmartRx Admin";
            }
            else
            {
                Session["ApplicationIcon"] = "title.png";
                Session["ApplicationName"] = "SmartRx Admin";
            }
            return View(new Login());
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Index(Login login)
        {
            var message = new Message();
            try
            {
                if (ModelState.IsValid)
                {
                    var user = new User();
                    message = _iUserManager.DoLogin(login, ref user);


                    if (message.MessageType == MessageTypes.Success)
                    {
                        var company = _iClientCompanyManager.Get(user.AccessLevel.Substring(0, 4));

                        var LicenseInformation = new LicenseInformation();

                        if (company != null)
                        {
                            if (LicenseInformation.GetGroupName() != company.GroupName)
                            {
                                ViewBag.Message = "Unauthorized access !!!";
                                return View();
                            }

                            List<KeyValuePair<string, string>> companies = LicenseInformation.GetGroupCompanies();

                            bool isValidCompany = companies.Any(data => data.Key == company.CompanyID && data.Value == company.CompanyName);

                            if (!isValidCompany)
                            {
                                ViewBag.Message = "Unauthorized Access !!!";
                                return View();
                            }

                            if (_iDateTimeUtilityManager.GetServerDate() > LicenseInformation.GetLicenseExpiryDate())
                            {
                                ViewBag.Message = "License has been expired. Please Contact with Epsilon Limited.";
                                return View();
                            }
                        }

                        var currentLogInHistoryCount = _iUserManager.CurrentLogInHistory(SetLoginInfo(user));

                        if (currentLogInHistoryCount > 0)
                        {
                            _iUserManager.UpdateAllCurrentlyLoggedinInformation(SetLoginInfo(user));
                        }

                        var log = _iUserManager.InsertLoginInformation(SetLoginInfo(user));
                        
                        CreateSession(user, log);
                        Session["LoginAttemptCount"] = null;
                        var userDetails = _iUserManager.GetUserDetails(user.UserId);
                        if (userDetails != null)
                        {
                            userDetails.LastLogInDate = _iDateTimeUtilityManager.GetServerDate();
                            userDetails.IsLoggedIn = true;
                            _iUserManager.UpdateUserDetailsForLogin(userDetails);
                        }

                        return RedirectToAction("Index", "Dashboard");
                    }
                    if (user != null)
                    {
                        if (!string.IsNullOrEmpty(user.UserId))
                        {
                            if (IsLoginAttemptExceedSecurityPolicy(user)) { LockLoginUser(user); }
                        }
                    }
                }

                ViewBag.Message = message.CurrentMessage;
                return View();

            }
            catch (Exception ex)
            {
                ViewBag.Message = ex.Message;
                return View();
            }


        }

        private void CreateSession(User user, UserLoginInformation log)
        {

            var image = System.IO.File.ReadAllBytes(System.Web.HttpContext.Current.Server.MapPath("~/Images/no_image.jpg"));

            //var employeePicture = new EmployeePicture();

            //if (!string.IsNullOrEmpty(user.AccessLevel.Substring(0, 4)) && !string.IsNullOrEmpty(user.EmployeeID))
            //{
            //    employeePicture = _iEmployeeManager.GetEmployeePicture(user.AccessLevel.Substring(0, 4), user.EmployeeID);
            //}
            //else
            //{
            //    employeePicture.EmployeeImage = image;
            //}
            //if (employeePicture == null)
            //{
            //    employeePicture = new EmployeePicture();
            //    employeePicture.EmployeeImage = image;
            //}

            //var employee = new Employee();
            //if (!string.IsNullOrEmpty(user.EmployeeID))
            //{
            //    employee = _iEmployeeManager.Get(user.AccessLevel.Substring(0, 4), user.EmployeeID);

            //}

            var client = _iClientCompanyManager.Get("0101");

            var session = new AppSession
            {
                UserId = user.UserId,
                UserName = user.UserName,
                RoleId = user.UserRole.RoleId,
                AccessLevel = user.AccessLevel,
                ChangePassword = user.ChangePassword,
                GroupID = user.AccessLevel.Substring(0, 1),
                CompanyID = user.AccessLevel.Substring(0, 4),
                EmployeeId = user.EmployeeID,
                EmployeeImage = image,
                EmployeeName = user.UserFullName,
                UserFullName = user.UserFullName,
                ClientName = client.GroupName,
                IpAddress = log.IpAddress,
                LoginId = Convert.ToString(log.SlNo)

            };
            Session.RemoveAll();
            Session["LoginLog"] = log;

            var licenseInformation = new LicenseInformation();
            if (licenseInformation.GetSolutionAccessLevel())
            {
                Session["ApplicationIcon"] = "title.png";
                Session["ApplicationName"] = "SmartRx Admin";
            }
            else
            {
                Session["ApplicationIcon"] = "title.png";
                Session["ApplicationName"] = "SmartRx Admin";
            }

            Session["Session"] = session;
        }

        public ActionResult Logout()
        {

            var session = CurrentSession.GetCurrentSession();

            var info = Session["LoginLog"] as UserLoginInformation;
            if (info != null)
            {
                info.LogoutTime = _iDateTimeUtilityManager.GetServerDate();
                _iUserManager.UpdateLoginInformation(info);

            }

            if (session != null)
            {
                var userDetails = _iUserManager.GetUserDetails(session.UserId);
                if (userDetails != null)
                {
                    var loginStatusCount = _iUserManager.CheckLoginStatus(session.UserId);
                    if (loginStatusCount == 0)
                    {
                        userDetails.IsLoggedIn = false;
                        _iUserManager.UpdateUserDetailsForLogout(userDetails);
                    }
                }

            }
            
            Session.Timeout = 1;
            Session.Abandon();

            return RedirectToAction("Index", "Login");
        }

        public ActionResult ForgetPassword(string userName)
        {
            var message = new Message();
            var userData = _iUserManager.GetEmailID(userName);
            if (userData != null)
            {
                if (!string.IsNullOrEmpty(userData.Email))
                {
                    Random rnd = new Random();
                    string verificationCode = Convert.ToString(rnd.Next(100000, 999999));                    
                    var subject = "Password reset verification code for HRMS software";
                    var body = "Your password reset verification code of HRMS for user: <b>" + userName + "</b> is: <b>" + verificationCode + "</b>.<br/><br/><p><b>N.B.</b> This is a system generated email. Please do not reply.</p>";
                    message = _iUserManager.SetVerificationCode(userName,verificationCode);
                    if (message.MessageType == MessageTypes.Success)
                    {
                        _iEmailManager.SendEmail("0101", userData.Email, subject, body, SmtpServerType.Security, string.Empty, string.Empty, false, string.Empty);
                    }
                } 
                else
                {
                    message = SetMessages.SetWarningMessage("User email not found. Password reset process failed.");
                }
            }
            else
            {
                message = SetMessages.SetWarningMessage("User infoemation not found. Password reset process failed.");
            }
            
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ChangePasswordUsingVerification(string userName, string verificationCode, string password, string confirmPassword)
        {
            var message = new Message();
            var userData = _iUserManager.GetEmailID(userName);
            if (userData != null)
            {
                if (!string.IsNullOrEmpty(userData.Email))
                {
                    if (string.CompareOrdinal(password, confirmPassword) == 0)
                    {
                        var subject = "Password reset notification for HRMS software";
                        var body = "Your Password of HRMS software for user: <b>" + userName + "</b> has been reset. <br>New password is: <b>" + password + "</b>. <br>With Regards<br>Epsilon";
                        message = _iUserManager.ResetPasswordWithRandom(userName, verificationCode, password);
                        //if (message.MessageType == MessageTypes.Success)
                        //{
                        //    _iEmailManager.SendEmail("0101", userData.Email, subject, body, string.Empty, string.Empty, false, string.Empty);
                        //}
                    }
                    else
                    {
                        message = SetMessages.SetErrorMessage("Password and confirm password does not match. Please try again.");
                    }                  
                }
                else
                {
                    message = SetMessages.SetWarningMessage("User email not found. Password reset process failed.");
                }
            }
            else
            {
                message = SetMessages.SetWarningMessage("User infoemation not found. Password reset process failed.");
            }

            return Json(message, JsonRequestBehavior.AllowGet);
        }

        public void UpdateUserActivityTime()
        {
            try
            {
                _iUserManager.UpdateUserActivityTimeWhenIdle();
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
           
        }

        private UserLoginInformation SetLoginInfo(User user)
        {
            var info = new UserLoginInformation();
            info.UserName = user.UserName;
            info.UserId = user.UserId;
            info.LoginTime = _iDateTimeUtilityManager.GetServerDate();

            info.MachineName = Request.UserHostName;
            info.IpAddress = Request.UserHostAddress;

            return info;

        }

        private WrongLoginInformation SetWrongLoginInfo(User user, int counter)
        {
            var info = new WrongLoginInformation();
            info.UserName = user.UserName;
            info.LoginTime = _iDateTimeUtilityManager.GetServerDate();
            info.MachineName = Request.UserHostName;
            info.IpAddress = Request.UserHostAddress;
            info.WrongLoginCounter = counter;
            return info;

        }

        public JsonResult ChangePassword(string userName, string password, string newConfirmPassword)
        {
            var appSession = new AppSession();
            Message message = _iUserManager.ForgotPassword(userName, password, newConfirmPassword);
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        #region Private Method

        private void LockLoginUser(User user)
        {
            user.IsLockedOut = true;
            _iUserManager.LockUser(user.UserId, new AppSession());
        }

        private bool IsLoginAttemptExceedSecurityPolicy(User user)
        {
            var policy = _iSecurityPolicyManager.Get(user.AccessLevel.Substring(0, 4));
            if (policy != null)
            {
                if (!String.IsNullOrEmpty(Convert.ToString(Session["LoginAttemptCount"])))
                {
                    _iUserManager.InsertWrongLoginInformation(SetWrongLoginInfo(user, Convert.ToInt32(Session["LoginAttemptCount"])));

                    if (Convert.ToInt32(Session["LoginAttemptCount"]) + 1 > policy.MaximumWrongLoginTry)
                    {
                        Session.Remove("LoginAttemptCount");
                        return true;
                    }
                }
            }
            Session["LoginAttemptCount"] = Convert.ToInt32(Session["LoginAttemptCount"]) + 1;
            return false;
        }


        #endregion
        
    }
}