using Project.Core.BLL.Security.Interfaces;
using Project.Core.BLL.Security.Manager;
using Project.Core.Models.Security;
using System.Linq;
using System.Web.Mvc;
using Utility.Models;
using Utility.Models.ActionFilters;


namespace Security.Controllers
{
    [ClearCache]
    [CheckSession]
    public class ScreenController : Controller
    {
        private readonly IModuleManager _iModuleManager;
        private readonly ISubModuleManager _iSubModuleManager;
        private readonly IScreenManager _iScreenManager;

        public ScreenController()
        {
            _iModuleManager = new ModuleManager();
            _iSubModuleManager = new SubModuleManager();
            _iScreenManager = new ScreenManager();
        }

        public ActionResult Index()
        {
            var modules = _iModuleManager.GetAll().Select(o => new SelectListItem { Text = o.ModuleName, Value = o.ModuleId });
            ViewBag.Modules = modules;
            return View();
        }

        [HttpPost]
        public ActionResult SaveScreen(Screen screen)
        {
            if (Request.IsAjaxRequest())
            {
                var message = _iScreenManager.Create(screen, CurrentSession.GetCurrentSession());
                return Json(message, JsonRequestBehavior.AllowGet);
            }

            return Json("", JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetSubmodules(string moduleId)
        {
            if (Request.IsAjaxRequest())
            {
                var subModules = _iSubModuleManager.GetAll(moduleId);
                return Json(subModules, JsonRequestBehavior.AllowGet);
            }

            return Json("", JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetScreens(string subModuleId)
        {
            if (Request.IsAjaxRequest())
            {
                var screens = _iScreenManager.GetAll(subModuleId).ToList();
                screens.Insert(0, new Screen
                {
                    ScreenCode = "00000",
                    ScreenName = ""
                });
                return Json(screens, JsonRequestBehavior.AllowGet);
            }

            return Json("", JsonRequestBehavior.AllowGet);
        }
    }
}