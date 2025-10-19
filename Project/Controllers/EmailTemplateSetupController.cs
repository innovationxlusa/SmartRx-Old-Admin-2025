using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.BLL.Utilities.Email.Interfaces;
using Project.Core.Models.Security;
using Project.Core.Models.Utilities.Email;
using Utility.Models;
using Utility.Models.ActionFilters;
using Project.Core.BLL.Security.Manager;
using Project.Core.BLL.Utilities.Email.Manager;

namespace Project.Controllers
{
    [ClearCache]
    [CheckSession]
    public class EmailTemplateSetupController : Controller
    {
        #region Private Variable

        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IClientCompanyManager _iClientCompanyManager;
        private readonly IEmailTemplateManager _iEmailTemplateManager;

        #endregion

        public EmailTemplateSetupController()
        {
            _iUserRoleManager = new UserRoleManager();
            _iClientCompanyManager = new ClientCompanyManager();
            _iEmailTemplateManager = new EmailTemplateManager();
        }

        public ActionResult CreateTemplate()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session, ScreenList.EmailTemplateSetupForAll);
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
            return View();
        }


        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Save(EmailTemplate emailTemplate)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = _iEmailTemplateManager.Create(emailTemplate, currentSession);
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Delete(string companyId, int templateId)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = _iEmailTemplateManager.Delete(companyId, templateId, currentSession);
            return Json(message, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult Get(string companyId, string templateId)
        {
            var data = _iEmailTemplateManager.Get(companyId, templateId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllTemplate(string companyId)
        {
            var session = CurrentSession.GetCurrentSession();

            IEnumerable<EmailTemplate> list = null;

            if (session.UserAccessLevelType == UserAccessLevelTypes.Company)
            {
                list = _iEmailTemplateManager.GetAll(session.CompanyID);
            }

            if (!string.IsNullOrEmpty(companyId))
            {
                if (list != null) { list = list.Where(a => a.CompanyID == companyId).ToList(); } 
                
            }
            return Json(list, JsonRequestBehavior.AllowGet);
        }


	}
}