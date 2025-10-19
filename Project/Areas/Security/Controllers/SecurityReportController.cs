using System;
using System.Linq;
using System.Web.Mvc;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.BLL.Utilities;
using Project.Core.Models.Security;
using System.IO;
using Utility.Models;
using Utility.Models.ActionFilters;
using Project.Core.BLL.Security.Manager;

namespace Security.Controllers
{
    [CheckSession]
    public class SecurityReportController : SecurityBaseController
    {

        private readonly IUserRoleManager _iUserRoleManager;
        private readonly IScreenManager _iScreenManager;
        private readonly IClientCompanyManager _iClientCompanyManager;
        private readonly ISecurityCommonReportManager _iCommonReportManager;

        public SecurityReportController()
        {
            _iUserRoleManager = new UserRoleManager();
            _iScreenManager = new ScreenManager();
            _iClientCompanyManager = new ClientCompanyManager();
            _iCommonReportManager = new SecurityCommonReportManager();
        }

        #region RoleWiseScreenPermission
        public ActionResult RoleWiseScreenPermission()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId,
                ScreenList.RoleWiseScreenPermissionReport);
            TempData["ScreenPermission"] = screenPermission;

            var roles =
                _iUserRoleManager.GetAll(session.CompanyID)
                    .Select(o => new SelectListItem {Text = o.RoleName, Value = o.RoleId.ToString()})
                    .OrderBy(o => o.Text)
                    .ToList();
            roles.Insert(0, new SelectListItem {Text = "All", Value = "0"});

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
            ViewBag.Roles = roles;
            if (TempData["Message"] == null)
            {
                TempData["Message"] = new Message();
            }
            ViewBag.Message = TempData["Message"];
            return View();
        }

        public ActionResult ShowRoleWiseScreenPermission(string companyId, int roleId, string roleName)
        {
            var message = new Message();
            var screens = _iScreenManager.RoleWiseScreenPermission(roleId, companyId);
            var session = CurrentSession.GetCurrentSession();
            if (screens != null)
            {
                var path = Path.Combine(Server.MapPath("~/Areas/Security/Reports"), "RptRoleWiseScreenPermission.rpt");
                string reportTitle = "Role Wise Screen Permission";
                var crystalReportHelper = new CrystalReportParameters(_iClientCompanyManager).SetReportParameters(companyId, path, reportTitle, "", screens, "", session);
                crystalReportHelper.SetParameter("RoleName", roleName);
                crystalReportHelper.SetParameter("ReportSubTitle", " ");
                return crystalReportHelper.PreviewOrExport("EmployeeAttendanceAnalysis");
            }
            else
            {
                message.CurrentMessage = "No Record Found.";
                message.MessageType = MessageTypes.Information;
                TempData["Message"] = message;
                return RedirectToAction("RoleWiseScreenPermission", new {Area = "Security"});
            }
        }

        public ActionResult ExportRoleWiseScreenPermission(string companyId, int roleId, string roleName, string ExportTypeId)
        {
            int ExportType = Convert.ToInt32(ExportTypeId);
            var message = new Message();
            var screens = _iScreenManager.RoleWiseScreenPermission(roleId, companyId);
            var session = CurrentSession.GetCurrentSession();
            if (screens != null)
            {
                var path = Path.Combine(Server.MapPath("~/Areas/Security/Reports"), "RptRoleWiseScreenPermission.rpt");
                string reportTitle = "Role Wise Screen Permission";
                var crystalReportHelper = new CrystalReportParameters(_iClientCompanyManager).SetReportParameters(companyId, path, reportTitle, "", screens, "", session);
                crystalReportHelper.SetParameter("RoleName", roleName);
                crystalReportHelper.SetParameter("ReportSubTitle", " ");
                return crystalReportHelper.ExportInSelectedFormat("EmployeeAttendanceAnalysis", ExportType);
            }
            else
            {
                message.CurrentMessage = "No Record Found.";
                message.MessageType = MessageTypes.Information;
                TempData["Message"] = message;
                return RedirectToAction("RoleWiseScreenPermission", new { Area = "Security" });
            }
        }

        #endregion

        #region UserActivityReport
        public ActionResult UserActivityReport()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId,
                ScreenList.UserActivityDetailsReport);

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
        public ActionResult UserActivityDetailsReport(string companyId, string fromDate, string toDate, string userName, string moduleId, string subModuleId, string screenCode, string operation)
        {
            var rd = new CrystalReportHelper();
            var message = new Message();
            var session = CurrentSession.GetCurrentSession();
            try
            {

                var data = _iCommonReportManager.GetUsersActivity(companyId, fromDate, toDate, userName, moduleId, subModuleId, screenCode, operation, session);
                if (data != null)
                {
                    var path = string.Empty;
                    path = Path.Combine(Server.MapPath("~/Areas/Security/Reports"), "RptUserActivity.rpt");
                    var reportTitle = "User Activity Report";
                    var crystalReportHelper = new CrystalReportParameters(_iClientCompanyManager).SetReportParameters(companyId, path, reportTitle, "", data, "", session);
                    return crystalReportHelper.PreviewOrExport("Employee Position Report");

                }
                else
                {
                    message.CurrentMessage = "No Record Found.";
                    message.MessageType = MessageTypes.Information;
                    TempData["Message"] = message;
                    return RedirectToAction("UserActivityReport", new { Area = "Security" });
                }
            }
            catch (Exception exception)
            {
                message.CurrentMessage = exception.Message;
                message.MessageType = MessageTypes.Error;
                TempData["Message"] = message;
                return RedirectToAction("UserActivityReport", new { Area = "Security" });
            }

        }

        public ActionResult ExportUserActivityDetailsReport(string companyId, string fromDate, string toDate, string userName, string moduleId, string subModuleId, string screenCode, string operation, string exportTypeId)
        {
            var rd = new CrystalReportHelper();
            var message = new Message();
            var session = CurrentSession.GetCurrentSession();
            try
            {

                var data = _iCommonReportManager.GetUsersActivity(companyId, fromDate, toDate, userName, moduleId, subModuleId, screenCode, operation, session);
                if (data != null)
                {
                    var exportType = Convert.ToInt32(exportTypeId);
                    var path = string.Empty;
                    path = Path.Combine(Server.MapPath("~/Areas/Security/Reports"), "RptUserActivity.rpt");
                    var reportTitle = "User Activity Report";
                    var crystalReportHelper = new CrystalReportParameters(_iClientCompanyManager).SetReportParameters(companyId, path, reportTitle, "", data, "", session);
                    return crystalReportHelper.ExportInSelectedFormat("Employee Position Report", exportType);

                }
                else
                {
                    message.CurrentMessage = "No Record Found.";
                    message.MessageType = MessageTypes.Information;
                    TempData["Message"] = message;
                    return RedirectToAction("UserActivityReport", new { Area = "Security" });
                }
            }
            catch (Exception exception)
            {
                message.CurrentMessage = exception.Message;
                message.MessageType = MessageTypes.Error;
                TempData["Message"] = message;
                return RedirectToAction("UserActivityReport", new { Area = "Security" });
            }

        }

        #endregion

        #region UserListReport

        public ActionResult UserListReport()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId,
                ScreenList.UserListReport);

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

        public ActionResult UserList(string companyId, int roleId)
        {
            var rd = new CrystalReportHelper();
            var message = new Message();
            var session = CurrentSession.GetCurrentSession();
            try
            {

                var data = _iCommonReportManager.GetUserList(companyId, roleId, session);
                if (data != null)
                {
                    var path = string.Empty;
                    path = Path.Combine(Server.MapPath("~/Areas/Security/Reports"), "RptUserList.rpt");
                    var reportTitle = "User List Report";
                    var crystalReportHelper = new CrystalReportParameters(_iClientCompanyManager).SetReportParameters(companyId, path, reportTitle, "", data, "", session);
                    return crystalReportHelper.PreviewOrExport("User List Report");

                }
                else
                {
                    message.CurrentMessage = "No Record Found.";
                    message.MessageType = MessageTypes.Information;
                    TempData["Message"] = message;
                    return RedirectToAction("UserListReport", new { Area = "Security" });
                }
            }
            catch (Exception exception)
            {
                message.CurrentMessage = exception.Message;
                message.MessageType = MessageTypes.Error;
                TempData["Message"] = message;
                return RedirectToAction("UserActivityReport", new { Area = "Security" });
            }
        }

        public ActionResult ExportUserList(string companyId, int roleId, string exportTypeId)
        {
            var rd = new CrystalReportHelper();
            var message = new Message();
            var session = CurrentSession.GetCurrentSession();
            try
            {

                var data = _iCommonReportManager.GetUserList(companyId, roleId, session);
                if (data != null)
                {
                    var exportType = Convert.ToInt32(exportTypeId);
                    var path = string.Empty;
                    path = Path.Combine(Server.MapPath("~/Areas/Security/Reports"), "RptUserList.rpt");
                    var reportTitle = "User List Report";
                    var crystalReportHelper = new CrystalReportParameters(_iClientCompanyManager).SetReportParameters(companyId, path, reportTitle, "", data, "", session);
                    return crystalReportHelper.ExportInSelectedFormat("User List Report", exportType);

                }
                else
                {
                    message.CurrentMessage = "No Record Found.";
                    message.MessageType = MessageTypes.Information;
                    TempData["Message"] = message;
                    return RedirectToAction("UserListReport", new { Area = "Security" });
                }
            }
            catch (Exception exception)
            {
                message.CurrentMessage = exception.Message;
                message.MessageType = MessageTypes.Error;
                TempData["Message"] = message;
                return RedirectToAction("UserActivityReport", new { Area = "Security" });
            }
        }

        #endregion

        #region WrongLoginInformationReport

        public ActionResult WrongLoginInformationReport()
        {
            var session = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(session.RoleId,
                ScreenList.WrongLoginTryReport);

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
        public ActionResult WrongLogInReport(string companyId, string userName, string fromDate, string toDate, bool isWrongLogin)
        {
            var rd = new CrystalReportHelper();
            var message = new Message();
            var session = CurrentSession.GetCurrentSession();
            try
            {

                var data = _iCommonReportManager.GetWrongLogInInformation(companyId, userName, fromDate, toDate, isWrongLogin, session);
                if (data != null)
                {
                    var path = string.Empty;
                    if (isWrongLogin)
                    {
                        path = Path.Combine(Server.MapPath("~/Areas/Security/Reports"), "RptWrongLoginInformation.rpt");
                    }
                    else
                    {
                        path = Path.Combine(Server.MapPath("~/Areas/Security/Reports"), "RptWrongLoginInformation.rpt");
                    }
                    
                    var company = new ClientCompany();
                    var reportTitle = "User Log In Information Report";
                    var crystalReportHelper = new CrystalReportParameters(_iClientCompanyManager).SetReportParameters(companyId, path, reportTitle, "", data, "", session);
                    return crystalReportHelper.PreviewOrExport("WrongLogInInfo");

                }
                else
                {
                    message.CurrentMessage = "No Record Found.";
                    message.MessageType = MessageTypes.Information;
                    TempData["Message"] = message;
                    return RedirectToAction("WrongLoginInformationReport", new { Area = "Security" });
                }
            }
            catch (Exception exception)
            {
                message.CurrentMessage = exception.Message;
                message.MessageType = MessageTypes.Error;
                TempData["Message"] = message;
                return RedirectToAction("UserActivityReport", new { Area = "Security" });
            }
        }

        public ActionResult ExportWrongLogInReport(string companyId, string userName, string fromDate, string toDate, bool isWrongLogin, string exportTypeId)
        {
            var rd = new CrystalReportHelper();
            var message = new Message();
            var session = CurrentSession.GetCurrentSession();
            try
            {

                var data = _iCommonReportManager.GetWrongLogInInformation(companyId, userName, fromDate, toDate, isWrongLogin, session);
                if (data != null)
                {
                    var exportType = Convert.ToInt32(exportTypeId);
                    var path = string.Empty;
                    if (isWrongLogin)
                    {
                        path = Path.Combine(Server.MapPath("~/Areas/Security/Reports"), "RptWrongLoginInformation.rpt");
                    }
                    else
                    {
                        path = Path.Combine(Server.MapPath("~/Areas/Security/Reports"), "RptWrongLoginInformation.rpt");
                    }

                    var company = new ClientCompany();
                    var reportTitle = "User Wrong Log In Information Report";
                    var crystalReportHelper = new CrystalReportParameters(_iClientCompanyManager).SetReportParameters(companyId, path, reportTitle, "", data, "", session);
                    return crystalReportHelper.ExportInSelectedFormat("WrongLogInInfo", exportType);

                }
                else
                {
                    message.CurrentMessage = "No Record Found.";
                    message.MessageType = MessageTypes.Information;
                    TempData["Message"] = message;
                    return RedirectToAction("WrongLoginInformationReport", new { Area = "Security" });
                }
            }
            catch (Exception exception)
            {
                message.CurrentMessage = exception.Message;
                message.MessageType = MessageTypes.Error;
                TempData["Message"] = message;
                return RedirectToAction("UserActivityReport", new { Area = "Security" });
            }
        }

        #endregion
    }
}