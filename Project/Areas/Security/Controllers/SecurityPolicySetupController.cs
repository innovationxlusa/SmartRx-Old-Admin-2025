using System.Linq;
using System.Web.Mvc;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.Models.Security;
using Utility.Models;
using Project.Core.BLL.Security.Manager;


namespace Security.Controllers
{

    public class SecurityPolicySetupController : SecurityBaseController
    {
        private readonly ISecurityPolicyManager _iSecurityPolicyManager;
        private readonly IClientCompanyManager _iClientCompanyManager;
        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IApplicationPolicyManager _iApplicationPolicyManager;


        public SecurityPolicySetupController()
        {
            _iSecurityPolicyManager = new SecurityPolicyManager();
            _iClientCompanyManager = new ClientCompanyManager();
            _iUserRoleManager = new UserRoleManager();
            _iApplicationPolicyManager = new ApplicationPolicyManager();
        }

        public ActionResult Index()
        {
            var clientCompanies = _iClientCompanyManager.GetAll(AppSession.CompanyID).Select(o => new SelectListItem
            {
                Value = o.CompanyID,
                Text = o.CompanyName
            }).ToList();

            ViewBag.Companies = clientCompanies;
            var message = TempData["Message"] as Message ?? new Message();
            ViewBag.Message = message;

            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(AppSession, ScreenList.SecurityPolicySetup);
            TempData["ScreenPermission"] = screenPermission;
            return View(new SecurityPolicy());
        }

        [HttpPost]
        public ActionResult Index(SecurityPolicy securityPolicy)
        {
            var clientCompany = _iClientCompanyManager.Get(securityPolicy.CompanyID);
            var applicationPolicy = _iApplicationPolicyManager.Get(clientCompany.GroupID);
            if (applicationPolicy.UseEmailAsUserName)
            {
                securityPolicy.IsUniqueEmailRequired = true;
            }


            var message = _iSecurityPolicyManager.CreateOrUpdate(securityPolicy, AppSession);
            TempData["Message"] = message;
            return RedirectToAction("Index");
        }

        [HttpGet]
        public JsonResult GetSecurityPolicy(string companyId)
        {
            var blockEmailField = false;
            var clientCompany = _iClientCompanyManager.Get(AppSession.CompanyID);
            //var applicationPolicy = _iApplicationPolicyManager.Get(clientCompany.GroupID);
            var securityPolicy = _iSecurityPolicyManager.Get(AppSession.CompanyID);
            //if (applicationPolicy.UseEmailAsUserName)
            //{
            //    securityPolicy.IsUniqueEmailRequired = true;
            //    blockEmailField = true;
            //}

            var data = new
            {
                blockEmailField = blockEmailField,
                securityPolicy = securityPolicy
            };

            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }
}