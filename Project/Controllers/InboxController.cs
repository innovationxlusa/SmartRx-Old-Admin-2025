using System.Web.Mvc;
using Utility.Models.ActionFilters;

namespace Project.Controllers
{

    [ClearCache]
    [CheckSession]
    public class InboxController : Controller
    {
        public ActionResult Inbox()
        {
            return View();
        }
	}
}