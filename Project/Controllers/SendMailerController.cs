using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using Project.Core.Models.Common;

namespace Project.Controllers
{
    public class SendMailerController : Controller
    {
        //
        // GET: /SendMailer/ 
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ViewResult Index(EmailSendModel _objModelMail)
        {
            if (ModelState.IsValid)
            {
                MailMessage mail = new MailMessage();
                mail.To.Add(_objModelMail.To);
                mail.From = new MailAddress(_objModelMail.From);
                mail.Subject = _objModelMail.Subject;
                string Body = _objModelMail.Body;
                mail.Body = Body;
                mail.IsBodyHtml = true;
                SmtpClient smtp = new SmtpClient();
                smtp.Host = "mail01";
                smtp.Port = 587;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new System.Net.NetworkCredential
                ("username", "password");// Enter seders User name and password
                smtp.EnableSsl = true;
                smtp.Send(mail);
                return View("Index", _objModelMail);
            }
            else
            {
                return View();
            }
        }

        //-------------------------static data for all dashboard---------------------------
        [HttpGet]
        public ActionResult GetBarchartData()
        {
            var attendanceList = GetTotal();
            return Json(attendanceList, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetPieChartData()
        {
            var dailyAttendance = GetPieChart();
            return Json(dailyAttendance, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetEmployeeStatusData()
        {
            var employeeStatus = GetEmployeeStatusChart();
            return Json(employeeStatus, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetLeaveStatusData()
        {
            var leaveStatus = GetLeaveStatusChart();
            return Json(leaveStatus, JsonRequestBehavior.AllowGet);
        }

        public List<AttendancePercentange> GetTotal()
        {
            List<AttendancePercentange> list = new List<AttendancePercentange>
            {
                new AttendancePercentange {Present = 70, Absent = 30},
                new AttendancePercentange {Present = 55, Absent = 45},
                new AttendancePercentange {Present = 85, Absent = 15},
                new AttendancePercentange {Present = 30, Absent = 70},
                new AttendancePercentange {Present = 75, Absent = 25},
                new AttendancePercentange {Present = 0, Absent = 100},
                new AttendancePercentange {Present = 10, Absent = 90},
                new AttendancePercentange {Present = 100, Absent = 0},
                new AttendancePercentange {Present = 0, Absent = 0},
                new AttendancePercentange {Present = 50, Absent = 50},
                new AttendancePercentange {Present = 55, Absent = 45},
                new AttendancePercentange {Present = 90, Absent = 10},
                new AttendancePercentange {Present = 80, Absent = 20},
                new AttendancePercentange {Present = 60, Absent = 40},
                new AttendancePercentange {Present = 30, Absent = 70},
                new AttendancePercentange {Present = 35, Absent = 65},
                new AttendancePercentange {Present = 80, Absent = 20},
                new AttendancePercentange {Present = 75, Absent = 25},
                new AttendancePercentange {Present = 0, Absent = 100},
                new AttendancePercentange {Present = 10, Absent = 90},
                new AttendancePercentange {Present = 100, Absent = 0},
                new AttendancePercentange {Present = 90, Absent = 10},
                new AttendancePercentange {Present = 50, Absent = 50},
                new AttendancePercentange {Present = 55, Absent = 45},
                new AttendancePercentange {Present = 90, Absent = 10},
                new AttendancePercentange {Present = 80, Absent = 20},
                new AttendancePercentange {Present = 90, Absent = 10},
                new AttendancePercentange {Present = 30, Absent = 70},
                new AttendancePercentange {Present = 35, Absent = 65},
                new AttendancePercentange {Present = 80, Absent = 20}
            };
            return list;
        }

        public AttendancePercentange GetPieChart()
        {
            AttendancePercentange attendancePercentange = new AttendancePercentange();
            attendancePercentange.Present = 75;
            attendancePercentange.Absent = 10;
            attendancePercentange.Late = 15;
            return attendancePercentange;
        }

        public EmployeeStatus GetEmployeeStatusChart()
        {
            EmployeeStatus attendancePercentange = new EmployeeStatus();
            attendancePercentange.Permanent = 75;
            attendancePercentange.Probation = 10;
            attendancePercentange.Contractual = 15;
            return attendancePercentange;
        }

        public LeaveStatus GetLeaveStatusChart()
        {
            LeaveStatus leavePercentange = new LeaveStatus();
            leavePercentange.CasualLeave = 45;
            leavePercentange.SickLeave = 35;
            leavePercentange.MetarnityLeave = 5;
            leavePercentange.AnnualLeave = 15;
            return leavePercentange;
        } 

        public class AttendancePercentange
        {
            public int Present { get; set; }
            public int Absent { get; set; }
            public int Late { get; set; }
        }

        public class EmployeeStatus
        {
            public int Permanent { get; set; }
            public int Probation { get; set; }
            public int Contractual { get; set; }
        }

        public class LeaveStatus
        {
            public int CasualLeave { get; set; }
            public int SickLeave { get; set; }
            public int MetarnityLeave { get; set; }
            public int AnnualLeave { get; set; }
        }
	}
}