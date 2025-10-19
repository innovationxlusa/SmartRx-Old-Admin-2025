using System.Web;

namespace Utility.Models
{
    public class CurrentSession
    {
        public static AppSession GetCurrentSession()
        {
            AppSession vmSession=null;

            if (HttpContext.Current!=null)
            {
                if (HttpContext.Current.Session["Session"] != null)
                {
                    vmSession = HttpContext.Current.Session["Session"] as AppSession;
                }
                else
                {
                    vmSession = null;
                    vmSession = HttpContext.Current.Session["Session"] as AppSession;

                }
            }
            
            return vmSession;
        }

        public static void LoadProxy()
        {
            var vmSession = new AppSession
            {
                UserId = "01010002",
                UserName = "admin",
                CompanyID = "0101",
                RoleId = 13,
                AccessLevel = "01010000"               
            };
            HttpContext.Current.Session["Session"] = vmSession;

        }

    }
}
