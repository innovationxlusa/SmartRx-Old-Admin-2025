using Project.Core.BLL.Common.Interfaces;
using Project.Core.BLL.Common.Manager;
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
    public class SmartRXController : Controller
    {
        private readonly ISmartRXManager _manager;
        private readonly ICommonManager _iCommonManager;
        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IClientCompanyManager _iClientCompanyManager;

        public SmartRXController()
        {
            _manager = new SmartRXManager();
            _iCommonManager = new CommonManager();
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

        [HttpPost]
        public ActionResult ReportPrescription(string companyId, string userId, string prescriptionId, string reportReason, string reportDetails)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = _manager.ReportPrescription(companyId, userId, prescriptionId, reportReason, reportDetails, currentSession);
            return Json(string.Empty, JsonRequestBehavior.AllowGet);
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
        public JsonResult GetAllChemberByText(string companyId, string text)
        {
            var data = _manager.GetAllChemberByText(companyId, text);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllDoctorsByText(string companyId, string chemberId, string text)
        {
            var data = _manager.GetAllDoctorsByText(companyId, chemberId, text);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetChemberDetails(string companyId, string chemberId)
        {
            var data = _manager.GetChemberDetails(companyId, chemberId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetDoctorDetails(string companyId, string doctorId)
        {
            var data = _manager.GetDoctorDetails(companyId, doctorId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAllDistrict(string companyId)
        {
            var data = _iCommonManager.GetAllDistrict(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAllThana(string companyId, string districtId)
        {
            var data = _iCommonManager.GetAllThana(companyId, districtId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetVitalDetails(string companyId, string vital)
        {
            var data = _manager.GetVitalDetails(companyId, vital);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}