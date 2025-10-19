using System.Web.Mvc;

namespace HRMS
{
    public class PrescriptionAreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "Prescription";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "Prescription_default",
                "Prescription/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                new string[] { "Prescription.Controllers" }
            );
        }
    }
}