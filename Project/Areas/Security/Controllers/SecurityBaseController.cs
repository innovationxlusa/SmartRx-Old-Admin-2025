using System.Web.Mvc;
using Utility.Models;
using Utility.Models.ActionFilters;

namespace Security.Controllers
{
    [ClearCache]
    [CheckSession]
    public abstract class SecurityBaseController : Controller
    {
        public AppSession AppSession { get; set; }

       
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            AppSession = CurrentSession.GetCurrentSession();

            base.OnActionExecuting(filterContext);
        }
    }
}