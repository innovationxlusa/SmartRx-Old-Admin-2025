using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Project.Core.BLL.Common.Interfaces;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.BLL.Utilities.Email.Interfaces;
using Project.Core.Models.Utilities.Email;
using Utility.BLL.Manager;
using Utility.Models;
using Utility.Models.ActionFilters;
using Project.Core.BLL.Security.Manager;
using Project.Core.BLL.Common.Manager;
using Project.Core.BLL.Utilities.Email.Manager;
using Project.Core.BLL.Prescription.Interfaces;
using Project.Core.BLL.Prescription.Manager;

namespace Project.Controllers
{
    [ClearCache]
    [CheckSession]
    public class CommonComboController : Controller
    {
        #region Readonly Variable

        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IUserManager _iUserManager;
        private readonly IClientCompanyManager _iClientCompanyManager;
        private readonly ICommonManager _iCommonManager;
        private readonly IUserLogManager _iUserLogManager;
        private readonly IScreenManager _iScreenManager;
        private readonly IApplicationClientWiseProcessManager _iApplicationClientWiseProcessManager;
        private readonly IEmailKeywordManager _iEmailKeywordManager;
        private readonly IChemberManager _iChemberManager;
        private readonly IDoctorManager _iDoctorManager;
        private readonly IMedicineManager _iMedicineManager;
        private readonly ISmartRXManager _iSmartRXManager;
        #endregion


        public CommonComboController()
        {
            _iUserManager = new UserManager();
            _iUserRoleManager = new UserRoleManager();
            _iClientCompanyManager = new ClientCompanyManager();
            _iCommonManager = new CommonManager();
            _iUserLogManager = new UserLogManager();
            _iScreenManager = new ScreenManager();
            _iApplicationClientWiseProcessManager = new ApplicationClientWiseProcessManager();
            _iEmailKeywordManager = new EmailKeywordManager();
            _iChemberManager = new ChemberManager();
            _iDoctorManager = new DoctorManager();
            _iMedicineManager = new MedicineManager();
            _iSmartRXManager = new SmartRXManager();
        }

        #region Server Date
        [HttpGet]
        public JsonResult GetServerDate()
        {
            var data = new DateTimeUtilityManager().GetServerDateInString();
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetServerYear()
        {
            var data = new DateTimeUtilityManager().GetServerDate().Year;
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetServerDateTime()
        {
            var data = new DateTimeUtilityManager().GetServerDate();
            return Json(data, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Combo Loader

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
        public ActionResult GetAllUsersByRole(string companyId, int roleId)
        {
            var data = _iUserManager.GetAllUsersByRole(companyId, roleId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAllDoctors(string companyId)
        {
            var data = _iDoctorManager.GetAll(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAllChembers(string companyId)
        {
            var data = _iChemberManager.GetAll(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAllCategory(string companyId)
        {
            var data = _iCommonManager.GetAllCategory(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAllGeneric(string companyId)
        {
            var data = _iCommonManager.GetAllGeneric(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAllManufacturar(string companyId)
        {
            var data = _iCommonManager.GetAllManufacturar(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAllDepartment(string companyId)
        {
            var data = _iCommonManager.GetAllDepartment(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetAllScetion(string companyId, string departmentId)
        {
            var data = _iCommonManager.GetAllScetion(companyId, departmentId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetAllVitals(string companyId)
        {
            var data = _iCommonManager.GetAllVitals(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetAllLabInvestigation(string companyId)
        {
            var data = _iCommonManager.GetAllLabInvestigation(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllMedicineByText(string companyId, string text)
        {
            var data = _iSmartRXManager.GetAllMedicineByText(companyId, text);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult GetAllLabInvestigationCenter(string companyId)
        {
            var data = _iCommonManager.GetAllLabInvestigationCenter(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        #endregion
    }
}