using Project.Core.BLL.Prescription.Interfaces;
using Project.Core.BLL.Prescription.Manager;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.BLL.Security.Manager;
using Project.Core.Models.Prescription;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Utility.Models;
using Utility.Models.ActionFilters;

namespace Prescription.Controllers
{
    [CheckSession]
    [ClearCache]
    public class SmartRXApprovalController : Controller
    {
        private readonly ISmartRXApprovalManager _manager;
        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IClientCompanyManager _iClientCompanyManager;

        public SmartRXApprovalController()
        {
            _manager = new SmartRXApprovalManager();
            _iUserRoleManager = new UserRoleManager();
            _iClientCompanyManager = new ClientCompanyManager();
        }

        public ActionResult Index(string userId, string prescriptionId, string filePath)
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId, ScreenList.SmartRX);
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
            ViewBag.UserID = userId;
            ViewBag.PrescriptionID = prescriptionId;
            //string path = "";
            //string appPath = Server.MapPath("/");
            //path = filePath.Replace("-", @"\");
            //path = string.Format("{0}", path.Replace(appPath, "").Replace(@"\", "/"));
            ////ViewBag.FilePath = path;

            //string ext = Path.GetExtension(filePath);

            ViewBag.FilePath = filePath + "#toolbar=0&navpanes=0";
            
            ViewBag.Message = TempData["Message"];
            ViewBag.Collapseable = session.UserAccessLevelType == UserAccessLevelTypes.Application ? "" : "collapse";
            return View();
        }

        [HttpPost]
        public ActionResult Save(SmartRX model, IEnumerable<SmartRXMedicines> details, IEnumerable<SmartRXLab> lab, IEnumerable<Vitals> vitals)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = _manager.Create(model, details, lab, vitals, currentSession);
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllMedicineByText(string companyId, string text)
        {
            var data = _manager.GetAllMedicineByText(companyId, text);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllLabInvestigationByText(string companyId, string text)
        {
            var data = _manager.GetAllLabInvestigationByText(companyId, text);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllAdviceByText(string companyId, string text)
        {
            var data = _manager.GetAllAdviceByText(companyId, text);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult Get(string companyId, string userId, string prescriptionId)
        {
            var data = _manager.Get(companyId, userId, prescriptionId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetMedicines(string companyId, string userId, string prescriptionId)
        {
            var data = _manager.GetMedicines(companyId, userId, prescriptionId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetLab(string companyId, string userId, string prescriptionId)
        {
            var data = _manager.GetLab(companyId, userId, prescriptionId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetVitals(string companyId, string userId, string prescriptionId)
        {
            var data = _manager.GetVitals(companyId, userId, prescriptionId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}