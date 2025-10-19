using Project.Core.BLL.Security.Interfaces;
using Project.Core.BLL.Security.Manager;
using Project.Core.Models.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Utility.Models;
using Utility.Models.ActionFilters;

namespace Security.Controllers
{
    [CheckSession]
    [ClearCache]
    public class QueryExecutionController : Controller
    {
        private readonly IQueryExecutionManager _manager;
        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IClientCompanyManager _iClientCompanyManager;

        public QueryExecutionController()
        {
            _manager = new QueryExecutionManager();
            _iUserRoleManager = new UserRoleManager();
            _iClientCompanyManager = new ClientCompanyManager();
        }


        public ActionResult Index()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId, ScreenList.QueryExecution);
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
        public ActionResult ExecuteQuery(string query)
        {
            var currentSession = CurrentSession.GetCurrentSession();
            var message = _manager.ExecuteQuery(query, currentSession);
            return Json(message, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DownloadReport(string query)
        {
            var message = new Message();
            var session = CurrentSession.GetCurrentSession();
            try
            {
                var data = _manager.GetData(query);
                if (data != null)
                {
                    var fileInBytes = ExcelExportHelper.ExportToExcel(data, "CustomReport.xls");
                    return File(fileInBytes, "application/ms-excel", "CustomReport.xls");
                }
                else
                {
                    message.CurrentMessage = "No Record Found.";
                    message.MessageType = MessageTypes.Information;
                    TempData["Message"] = message;
                    return RedirectToAction("Index", new { Area = "Security" });
                }
            }
            catch (Exception exception)
            {
                message.CurrentMessage = exception.Message;
                message.MessageType = MessageTypes.Error;
                TempData["Message"] = message;
                return RedirectToAction("Index", new { Area = "Security" });
            }
        }
	}
}