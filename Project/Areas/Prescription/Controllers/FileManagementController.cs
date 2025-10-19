using Project.Core.BLL.Prescription.Interfaces;
using Project.Core.BLL.Prescription.Manager;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.BLL.Security.Manager;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mime;
using System.Web;
using System.Web.Mvc;
using Utility.Models;
using Utility.Models.ActionFilters;

namespace Prescription.Controllers
{
    [CheckSession]
    [ClearCache]
    public class FileManagementController : Controller
    {
        private readonly IFileManagementManager _manager;
        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IClientCompanyManager _iClientCompanyManager;

        public FileManagementController()
        {
            _manager = new FileManagementManager();
            _iUserRoleManager = new UserRoleManager();
            _iClientCompanyManager = new ClientCompanyManager();
        }


        public ActionResult Index()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId, ScreenList.FileManagement);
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
        public JsonResult GetAllApprovedFiles(string companyId)
        {
            var list = _manager.GetAllApprovedFiles(companyId);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        public void DownloadFile(string companyId, string filePath)
        {
            WebClient client = new WebClient();
            client.DownloadFile(new Uri(filePath), Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "Rx.jpg");
            //using (var client = new WebClient())
            //{
            //    client.DownloadFile(filePath, "Rx.jpg");
            //}
            //var ext = Path.GetExtension(filePath);
            //byte[] ret = System.IO.File.ReadAllBytes(filePath);
            //return File(ret, MediaTypeNames.Application.Octet, "Rx" + ext);
        }

    }
}