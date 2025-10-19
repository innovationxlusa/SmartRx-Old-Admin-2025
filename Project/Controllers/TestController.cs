using Project.Core.BLL.Prescription.Interfaces;
using Project.Core.BLL.Prescription.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Project.Controllers
{
    public class TestController : Controller
    {
        private readonly IDoctorManager _iDoctorManager;


        public TestController()
        {
            _iDoctorManager = new DoctorManager();
        }
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult GetAllDoctors(string companyId)
        {
            var data = _iDoctorManager.GetAll(companyId);
            return Json(data, JsonRequestBehavior.AllowGet);
        }
    }

    
}