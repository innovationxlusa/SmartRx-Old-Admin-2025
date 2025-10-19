using System.Collections.Generic;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.Models.Security;
using System.Linq;
using System.Web.Mvc;
using Utility.Models;
using Utility.Models.ActionFilters;
using Project.Core.BLL.Security.Manager;


namespace Security.Controllers
{
    [ClearCache]
    [CheckSession]
    public class UserRoleController : SecurityBaseController
    {
        private readonly IClientCompanyManager _iClientCompanyManager;
        private readonly IUserRoleManager _iUserRoleManager;

        public UserRoleController()
        {
            _iClientCompanyManager = new ClientCompanyManager();
            _iUserRoleManager = new UserRoleManager();
        }


        [HttpGet]
        public ActionResult Index(int userRoleId = 0)
        {

            var session = CurrentSession.GetCurrentSession();
            var userRole = userRoleId > 0 ? _iUserRoleManager.Get(session.CompanyID,userRoleId) : new UserRole();
            var clientCompanies = GetCompanies(session);

            if (userRoleId > 0)
            {
                foreach (var v in clientCompanies)
                {
                    if (v.Value != userRoleId.ToString()) continue;
                    v.Selected = true;
                    break;
                }
            }
            ViewBag.Companies = clientCompanies;
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session, ScreenList.UserRoleSetup);
            TempData["ScreenPermission"] = screenPermission;
            var message = TempData["Message"] != null ? TempData["Message"] as Message : new Message();
            ViewBag.Message = message;
            ViewBag.PermittedModules = GetPermittedModues(session);
            ViewBag.Collapseable = session.UserAccessLevelType == UserAccessLevelTypes.Application ? "" : "collapse";
            return View(userRole);
        }
        
        [HttpPost]
        public ActionResult CreateOrUpdateRole(UserRole userRole)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = userRole.RoleId > 0 ? _iUserRoleManager.Update(userRole, currentSession) : _iUserRoleManager.Create(userRole, currentSession);
            var clientCompanies = GetCompanies(currentSession);
            ViewBag.Companies = clientCompanies;
            ViewBag.Message = message;
            TempData["Message"] = message;
            return RedirectToAction("Index");
        }
        
        public ActionResult RoleWiseScreenPermission()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId, ScreenList.RoleWiseScreenPermission);


            TempData["ScreenPermission"] = screenPermission;
            ViewBag.Companies = GetCompanies(session);
            ViewBag.PermittedModules = GetPermittedModues(session);

            return View();
        }

        [HttpGet]
        public ActionResult GetAll(string companyId)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = _iUserRoleManager.GetAll(companyId);
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult Get(string companyId, int userRoleId)
        {
            var data = _iUserRoleManager.Get(companyId, userRoleId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Delete(string companyId,int userRoleId)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = _iUserRoleManager.Delete(companyId,userRoleId);
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetPermittedSubmodules(string moduleId)
        {
            var session = CurrentSession.GetCurrentSession();

            //var subModules = _iUserRoleManager.GetPermittedSubModules(session.CompanyID).Where(o => o.ModuleId == moduleId).Select(o => new SelectListItem
            //{
            //    Text = o.Name,
            //    Value = o.SubModuleId
            //}).ToList();

            var subModules = _iUserRoleManager.GetPermittedSubModules(session.CompanyID).Select(o => new SelectListItem
            {
                Text = o.Name,
                Value = o.SubModuleId
            }).ToList();

            return Json(subModules, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetCompanyWiseRole(string companyId)
        {
            var roles = _iUserRoleManager.GetAll(companyId);
            return Json(roles, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetWiseRoleScreens(int roleId, string companyId, string moduleId, string subModuleId)
        {
            var session = CurrentSession.GetCurrentSession();

            var roles = _iUserRoleManager.GetUserRoleWiseScreens(session.CompanyID, roleId, companyId, moduleId,
                subModuleId);
            return Json(roles, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SavePermission(IEnumerable<VmScreenPermission> permissions)
        {
            var message = new Message();
            foreach (var v in permissions)
            {
               message = _iUserRoleManager.SaveUserRoleWiseScreenPermission(v.RoleId, v.CompanyID, v.Create,
                v.Read, v.Update, v.Delete, v.ScreenId, AppSession);
               v.IsSaved = message.MessageType == MessageTypes.Success ? true : false;
            }        
            var data = new { 
                message=message,
                permissions = permissions
            };


            return Json(data, JsonRequestBehavior.AllowGet);
        }

        private List<SelectListItem> GetCompanies(AppSession session)
        {
            var clientCompanies = _iClientCompanyManager.GetAll(session.CompanyID).Select(o => new SelectListItem
            {
                Value = o.CompanyID,
                Text = o.CompanyName
            }).ToList();

            if (session.UserAccessLevelType == UserAccessLevelTypes.Application)
            {
                clientCompanies.Insert(0, new SelectListItem
                {
                    Text = "Application Client",
                    Value = session.CompanyID + "0000"
                });
            }
            else
            {
                clientCompanies = clientCompanies.Where(a => a.Value == session.CompanyID).ToList();
            }

            return clientCompanies;
        }

        private List<SelectListItem> GetPermittedModues(AppSession session)
        {
            var permittedModules = _iUserRoleManager.GetPermittedModules(session.CompanyID).Select(o => new SelectListItem
            {
                Value = o.ModuleId,
                Text = o.ModuleName
            }).ToList();
            //permittedModules.Insert(0, new SelectListItem { Text = "All", Value = "" });
            return permittedModules;
        }
    }
}