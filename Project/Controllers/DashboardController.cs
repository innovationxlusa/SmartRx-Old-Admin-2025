using System;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Web.Mvc;
using Newtonsoft.Json;
using Project.Core.BLL.Common.Interfaces;
using Project.Core.BLL.Common.Manager;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.BLL.Security.Manager;
using Project.Core.BLL.Utilities.Others.Interfaces;
using Utility.BLL.Manager;
using Utility.Models;
using Utility.Models.ActionFilters;
using Module = Project.Core.Models.Security.Module;
using Project.Core.Models.Utilities.Liscense;
using Project.Core.BLL.Utilities.Others.Manager;
using System.Collections;
using Project.Core.Models.Common;
using System.Collections.Generic;
using Project.Core.BLL.Prescription.Interfaces;
using Project.Core.BLL.Prescription.Manager;
using System.Net;
using System.Drawing;

namespace Project.Controllers
{
    [CheckSession]
    [ClearCache]
    public class DashboardController : Controller
    {
        #region Private Variable

        private readonly IUserRoleManager _iUserRoleManager;
        private readonly INoticeManager _iNoticeManager;
        private readonly IScreenManager _iScreenManager;
        private readonly IUserManager _iUserManager;
        private readonly IDashboardManager _iDashboardManager;
        private readonly IClientCompanyManager _iClientCompanyManager;
        private readonly ISmartRXApprovalManager _iSmartRXApprovalManager;
        private readonly ISmartRXRecommendationManager _iSmartRXRecommendationManager;
        private readonly IPrescriptionListManager _iPrescriptionListManager;
        #endregion


        #region Action Result

        public DashboardController()
        {
            _iUserRoleManager = new UserRoleManager();
            _iNoticeManager = new NoticeManager();
            _iScreenManager = new ScreenManager();
            _iUserManager = new UserManager();
            _iDashboardManager = new DashboardManager();
            _iClientCompanyManager = new ClientCompanyManager();
            _iSmartRXApprovalManager = new SmartRXApprovalManager();
            _iSmartRXRecommendationManager = new SmartRXRecommendationManager();
            _iPrescriptionListManager = new PrescriptionListManager();
        }

        public ActionResult Index(string moduleId, string subModuleId)
        {
            var module = Session["SetModule"];
            var subModule = Session["SetSubModule"];
            try
            {
                var session = CurrentSession.GetCurrentSession();
                Session["Menu"] = null;
                var isOnlySelfServiceRole = _iUserRoleManager.IsOnlySelfServiceRole(session.RoleId);
                
                var list = _iUserRoleManager.GetRoleWiseScreenPermissions(session.RoleId).ToList();
                
                var permittedModules = list.GroupBy(o => new { o.ModueId, o.ModuleName, o.ModuleIconName }).Select(o => new Module { ModuleName = o.Key.ModuleName, ModuleId = o.Key.ModueId, IconName = o.Key.ModuleIconName });
                
                Session["PermittedModules"] = permittedModules;
                Session["Menu"] = list;
                var clientCompanies = _iClientCompanyManager.GetAll(session.CompanyID).Select(o => new SelectListItem
                {
                    Value = o.CompanyID,
                    Text = o.CompanyName
                }).ToList();
                
                ViewBag.Companies = clientCompanies;
                ViewBag.Message = TempData["Message"];
                ViewBag.Collapseable = "collapse";
                ViewBag.Collapseable = session.UserAccessLevelType == UserAccessLevelTypes.Application ? "" : "collapse";

                //Comment Out for e-Learning
                if (session.ChangePassword)
                {
                    return RedirectToAction("ChangePassword", "User", new { Area = "Security" });
                }

                if(session.RoleId == 2)
                {
                    return View("Entry");

                } else if(session.RoleId == 3)
                {
                    return View("Approver");
                } else if (session.RoleId == 4)
                {
                    return View("Recommender");
                }

                return View("SelfService");
            }
            catch (Exception ex)
            {
                return View("SelfService");
            }
            
        }

        public ActionResult Dashboard()
        {
            Session["SetModule"] = null;
            Session["SetSubModule"] = null;
            return RedirectToAction("Index");
        }

        public ActionResult _ModuleList()
        {
            var session = CurrentSession.GetCurrentSession();
            Session["Menu"] = null;
            var list = _iUserRoleManager.GetRoleWiseScreenPermissions(session.RoleId).ToList();
            Session["Menu"] = list;
            if (session.ChangePassword)
            {
                return RedirectToAction("ChangePassword", "User", new { Area = "Security" });
            }

            var licenseInformation = new LicenseInformation();
            if (!licenseInformation.GetSolutionAccessLevel())
            {
                return RedirectToAction("Index");
            }

            return View(Session["Menu"]);


        }
        
        public ActionResult SubModule(string moduleId, string subModuleId)
        {

            Session["SetModule"] = string.IsNullOrEmpty(moduleId) ? null : moduleId;
            Session["SetSubModule"] = string.IsNullOrEmpty(subModuleId) ? null : subModuleId;

            return RedirectToAction("Index");
        }

        public ActionResult Module(string moduleId)
        {
            Session["SetModule"] = moduleId;
            return RedirectToAction("Index");
        }
        
        #endregion

        #region Dashboard Notification
        
        //public JsonResult GetNumberOfLoggedInUser(string companyId)
        //{
        //    var result = _iDashboardManager.GetNumberOfLoggedInUser();
        //    return Json(result, JsonRequestBehavior.AllowGet);
        //}

        public ActionResult NoticeDetails(string companyId, int sl)
        {
            ViewBag.NoticeDetails = _iNoticeManager.Get(companyId, sl);
            return View();
        }

        public FileResult DownloadFile(string companyId, int sl)
        {
            var data = _iNoticeManager.Get(companyId, sl);
            if (data != null && !string.IsNullOrEmpty(data.AttachedFileUrl))
            {
                var ext = Path.GetExtension(data.AttachedFileUrl);
                byte[] ret = System.IO.File.ReadAllBytes(data.AttachedFileUrl);
                return File(ret, MediaTypeNames.Application.Octet, sl + ext);
            }
            return null;
        }
        
        [HttpGet]
        public JsonResult GetNoticeBoardNotification(int fDays)
        {
            var date = new DateTimeUtilityManager().GetServerDateInString();
            var data = _iNoticeManager.GetAll(CurrentSession.GetCurrentSession().CompanyID, Convert.ToDateTime(date).AddDays(-fDays).ToString("dd-MMM-yyyy"), date);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        
        [HttpGet]
        public JsonResult GetAllLoggedInUser()
        {
            var session = CurrentSession.GetCurrentSession();
            var data = _iUserManager.GetAllLoggedInUser(session.CompanyID);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllPrescriptionList(string companyId, string fromDate, string toDate, string status)
        {
            var list = _iPrescriptionListManager.GetAll(companyId, fromDate, toDate, status);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Override Method
        protected override JsonResult Json(object data, string contentType, System.Text.Encoding contentEncoding, JsonRequestBehavior behavior)
        {
            return new JsonResult()
            {
                Data = data,
                ContentType = contentType,
                ContentEncoding = contentEncoding,
                JsonRequestBehavior = behavior,
                MaxJsonLength = Int32.MaxValue
            };
        }
        #endregion

        #region PMS

        public JsonResult GetAllFiles()
        {
            var session = CurrentSession.GetCurrentSession();
            var data = _iDashboardManager.GetUploadedPrescriptions(session);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllFilesForModification()
        {
            var session = CurrentSession.GetCurrentSession();
            var data = _iDashboardManager.GetUploadedPrescriptionsForModification(session);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDashboardDataForAdmin()
        {
            var session = CurrentSession.GetCurrentSession();
            session.UserId = "0";
            var data = _iDashboardManager.GetDashboardData(session);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDashboardData()
        {
            var session = CurrentSession.GetCurrentSession();
            var data = _iDashboardManager.GetDashboardData(session);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllPendingRXForRecommendation()
        {
            var session = CurrentSession.GetCurrentSession();
            var data = _iSmartRXRecommendationManager.GetAllPendingRX(session.CompanyID, session);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllProcessedRXForRecommendation()
        {
            var session = CurrentSession.GetCurrentSession();
            var data = _iSmartRXRecommendationManager.GetAllProcessedRX(session.CompanyID, session);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllPendingRX()
        {
            var session = CurrentSession.GetCurrentSession();
            var data = _iSmartRXApprovalManager.GetAllPendingRX(session.CompanyID,session);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllProcessedRX()
        {
            var session = CurrentSession.GetCurrentSession();
            var data = _iSmartRXApprovalManager.GetAllProcessedRX(session.CompanyID, session);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetDashboardChartData(string type)
        {
            var data = _iDashboardManager.GetDashboardChartData(type);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public FileResult DownloadPrescription(string prescriptionId, string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                var ext = Path.GetExtension(filePath);
                //byte[] ret = System.IO.File.ReadAllBytes(filePath);
                using (WebClient webClient = new WebClient())
                {
                    byte[] ret = webClient.DownloadData(filePath);
                    return File(ret, MediaTypeNames.Application.Octet, prescriptionId + ext);
                }
            }
            return null;
        }

        #endregion

    }
}