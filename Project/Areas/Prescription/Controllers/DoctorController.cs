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
    public class DoctorController : Controller
    {
        private readonly IDoctorManager _manager;
        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IClientCompanyManager _iClientCompanyManager;

        public DoctorController()
        {
            _manager = new DoctorManager();
            _iUserRoleManager = new UserRoleManager();
            _iClientCompanyManager = new ClientCompanyManager();
        }


        public ActionResult Index()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId, ScreenList.DoctorSetup);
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

        [HttpPost]
        public ActionResult Save(Doctor model)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = _manager.Create(model, currentSession);
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Delete(string companyId, string doctorId)
        {
            var message = _manager.Delete(companyId, doctorId);
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult Get(string companyId, string doctorId)
        {
            var data = _manager.Get(companyId, doctorId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAll(string companyId)
        {
            var list = _manager.GetAll(companyId);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
    }
}