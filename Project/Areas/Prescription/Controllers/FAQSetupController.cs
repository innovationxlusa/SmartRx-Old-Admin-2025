using Project.Core.BLL.Prescription.Interfaces;
using Project.Core.BLL.Prescription.Manager;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.BLL.Security.Manager;
using Project.Core.Models.Prescription;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Utility.Models;
using Utility.Models.ActionFilters;

namespace Prescription.Controllers
{
    [CheckSession]
    [ClearCache]

    public class FAQSetupController : Controller
    {
        private readonly IFAQSetupManager _manager;
        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IClientCompanyManager _iClientCompanyManager;


        public FAQSetupController()
        {
            _manager = new FAQSetupManager();
            _iUserRoleManager = new UserRoleManager();
            _iClientCompanyManager = new ClientCompanyManager();
        }
        // GET: Test
        public ActionResult Index()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId, ScreenList.FAQSetup);
            TempData["ScreenPermission"] = screenPermission;
            var clientCompanies = _iClientCompanyManager.GetAll(session.CompanyID).Select(o => new SelectListItem
            {
                Value = o.CompanyID,
                Text = o.CompanyName
            }).ToList();
            if (session.UserAccessLevelType != UserAccessLevelTypes.Application)
            {
                clientCompanies = clientCompanies.Where(a => a.Value == session.CompanyID).ToList();
            }

            ViewBag.Companies = clientCompanies;
            ViewBag.Message = TempData["Message"];
            ViewBag.Collapseable = session.UserAccessLevelType == UserAccessLevelTypes.Application ? "" : "collapse";
            return View();
        }

        [HttpGet]
        public JsonResult GetAll(string questionType, string selectedId)
        {
            var data = _manager.GetAll(questionType, selectedId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetList(string type, string filter)
        {
            var data = _manager.GetList(type, filter);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Create(List<FAQ> model, string questionType, string selectedId)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = _manager.Create(model, questionType, selectedId, currentSession);
            return Json(message, JsonRequestBehavior.AllowGet);
        }
    }
}