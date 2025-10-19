using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;

namespace Utility.Models.ActionFilters
{
    public class CheckSession : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var currentSession =  CurrentSession.GetCurrentSession();
            if (currentSession == null)
            {
                string redirectUrl = string.Format("~/Login/Logout");
                filterContext.Result = new RedirectResult(redirectUrl);
            }
            else
            {
                var ap = filterContext.ActionParameters.FirstOrDefault(o => o.Key == "employeeId");
                var requestValue = Convert.ToString(ap.Value);
                if (!string.IsNullOrEmpty(requestValue))
                {
                    if (requestValue != currentSession.EmployeeId)
                    {
                        // Kick this request.
                    }
                }

                var reportDocument = HttpContext.Current.Session["ReportDocument"] as ReportDocument;
                if (reportDocument != null)
                {
                    reportDocument.Close();
                    reportDocument.Dispose();
                    GC.Collect();
                }
            }
        }
    }
}