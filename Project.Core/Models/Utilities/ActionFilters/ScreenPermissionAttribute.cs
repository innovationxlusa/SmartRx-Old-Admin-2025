using Project.Core.BLL.Security.Interfaces;
using Project.Core.Models.Security;
using System.Web.Mvc;
using Utility.Models;

namespace Project.Core.Models.Utilities.ActionFilters
{
    public class ScreenPermissionAttribute : ActionFilterAttribute
    {
        public ScreenList ScreenName { get; set; }

        private readonly IUserRoleManager _iUserRoleManager;

        public ScreenPermissionAttribute()
            : this(DependencyResolver.Current.GetService(typeof(IUserRoleManager)) as IUserRoleManager)
        {

        }

        public ScreenPermissionAttribute(IUserRoleManager iUserRoleManager)
        {
            _iUserRoleManager = iUserRoleManager;
        }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var appSession = CurrentSession.GetCurrentSession();
            var screenPermission = _iUserRoleManager.GetRoleWiseScreenPermission(appSession, ScreenName);
            filterContext.Controller.TempData["ScreenPermission"] = screenPermission;
        }
    }
}
