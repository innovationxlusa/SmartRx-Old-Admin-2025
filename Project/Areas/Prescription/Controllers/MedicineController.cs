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

namespace Prescription.Controllers
{
    public class MedicineController : Controller
    {
        private readonly IMedicineManager _manager;
        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IClientCompanyManager _iClientCompanyManager;

        public MedicineController()
        {
            _manager = new MedicineManager();
            _iUserRoleManager = new UserRoleManager();
            _iClientCompanyManager = new ClientCompanyManager();
        }

        public ActionResult Index()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId, ScreenList.MedicineSetup);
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
        public ActionResult Save(Medicine model)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = _manager.Create(model, currentSession);
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Delete(string companyId, string productId)
        {
            var message = _manager.Delete(companyId, productId);
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult Get(string companyId, string productId)
        {
            var data = _manager.Get(companyId, productId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAll(string companyId, string catrgoryId)
        {
            var list = _manager.GetAll(companyId, catrgoryId);
            return Json(list, JsonRequestBehavior.AllowGet);
        }
        
        public ActionResult DownloadData(string companyId)
        {
            var dt = _manager.GetAllForExport(companyId);
            if (dt != null)
            {
                var fileName = "MedicineList.xls";
                var fileInBytes = ExcelExportHelper.ExportToExcel(dt, fileName);
                return File(fileInBytes, "application/ms-excel", fileName);
            }
            else
            {
                return RedirectToAction("Index", new { Area = "Prescription" });
            }
        }

        public ActionResult MedicineUpload(string companyId, HttpPostedFileBase browsedFile)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = _manager.MedicineUpload(companyId, browsedFile, currentSession);
            return Json(message, JsonRequestBehavior.AllowGet);
        }
    }
}