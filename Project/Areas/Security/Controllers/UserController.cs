using System;
using System.Linq;
using System.Web.Mvc;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.Models.Security;
using Utility.Models;
using Project.Core.Models.Utilities.ActionFilters;
using Utility.Models.ActionFilters;
using Project.Core.BLL.Security.Manager;


namespace Security.Controllers
{
    [CheckSession]
    [ClearCache]
    public class UserController : SecurityBaseController
    {
        private readonly IClientCompanyManager _iClientCompanyManager;
        private readonly IUserManager _iUserManager;
        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IApplicationPolicyManager _iApplicationPolicyManager;
        private readonly ISecurityPolicyManager _iSecurityPolicyManager;

        public UserController()
        {
            _iClientCompanyManager = new ClientCompanyManager();
            _iUserManager = new UserManager();
            _iUserRoleManager = new UserRoleManager();
            _iApplicationPolicyManager = new ApplicationPolicyManager();
            _iSecurityPolicyManager = new SecurityPolicyManager();

        }

        /// <summary>
        /// Create only companies user not application client user. If we need to create application client user STL will create that user.
        /// </summary>
        /// <returns></returns>
        //[ScreenPermissionAttribute(ScreenName = ScreenList.UserSetup)]
        public ActionResult Index()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId, ScreenList.UserSetup);
            var applicationPolicy = _iApplicationPolicyManager.Get(AppSession.CompanyID);
            
            var companies = _iClientCompanyManager.GetAll(AppSession.CompanyID).Select(o => new SelectListItem
            {
                Text = o.CompanyName,
                Value = o.CompanyID
            }).ToList();
            
            //companies.Insert(0, new SelectListItem
            //{
            //    Value = Appsession.CompanyID + "0000",
            //    Text = "Application Client"
            //});
            TempData["ScreenPermission"] = screenPermission;
            ViewBag.Companies = companies;
            ViewBag.Message = new Message();
            ViewBag.ApplicationPolicy = applicationPolicy;
            ViewBag.Collapseable = session.UserAccessLevelType == UserAccessLevelTypes.Application ? "" : "collapse";
            return View();
        }

        public ActionResult SaveUser(User user)
        
        {
            Message message;

            if (Request.IsAjaxRequest())
            {
                if (user.UserId == null)
                {
                    user.IsActive = true;
                    message = _iUserManager.CreateNewUser(user, AppSession, AppSession.CompanyID);
                }
                else if (user.UserId != null && user.UserId != "000000000000")
                {
                    message = _iUserManager.UpdateUser(user, AppSession, AppSession.CompanyID);
                }
                else
                {
                    message = SetMessages.SetErrorMessage("Could not perform the operation, contact with system administrator.");
                }
            }
            else
            {
                message = SetMessages.SetErrorMessage("Invalid request");
            }

            return Json(message, JsonRequestBehavior.AllowGet);
        }
        
        [HttpPost]
        public JsonResult LockOrUnLockUser(string userId)
        {
            var message = _iUserManager.LockOrUnLockUser(userId, AppSession);
            return Json(message, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult ActiveOrInActiveUser(string userId)
        {
            var message = _iUserManager.ActiveOrInActiveUser(userId, AppSession);
            return Json(message, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult ResetPassword(string userId)
        {
            var message = _iUserManager.ResetPassword(userId, AppSession);
            return Json(message, JsonRequestBehavior.AllowGet);
        }


        //public PartialViewResult UserList()
        //{

        //    var users = _iUserManager.GetByUserAccessLevel(AppSession.AccessLevel);
        //    return PartialView("_UserList", users);
        //}

        public JsonResult UserList(string companyId)
        {
            var data = _iUserManager.GetAllUsers(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ChangePassword()
        {
            ViewBag.Message = new Message();
            return View();
        }


        [HttpPost]
        public ActionResult ChangePassword(string CurrentPassword, string NewPassword, string ConfirmNewPassword)
        {

            ViewBag.Message = _iUserManager.ChangePassword(AppSession.UserName, CurrentPassword, NewPassword, ConfirmNewPassword, AppSession);
            Session.Timeout = 1;
            Session.Abandon();
            return RedirectToAction("Index", "User");
            //return View();
        }
    }
}