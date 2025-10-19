using System;
using System.Configuration;
using System.Data.EntityClient;
using System.Globalization;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using Project.Core.Models.Common;
using Utility.Models;


namespace HRMS
{
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            Application.Lock();

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            Application["UserOnline"] = 0;

            DatabaseConfiguration.DatabaseProvider = "System.Data.SqlClient";
            DatabaseConfiguration.EntityProvider = "System.Data.EntityClient";

            DatabaseConfiguration.ServerName = ConfigurationManager.AppSettings["ServerName"];
            DatabaseConfiguration.DatabaseName = ConfigurationManager.AppSettings["DatabaseName"];

            //DocumentAttachmentUrl.EmployeePersonalInformation = Convert.ToString(ConfigurationManager.AppSettings["AttachedDocumentFilePath"]);
            //if (string.IsNullOrEmpty(DocumentAttachmentUrl.EmployeePersonalInformation)) { DocumentAttachmentUrl.EmployeePersonalInformation = "~/UploadedFile"; }

            //DocumentAttachmentUrl.TrainingMaterialsUpload = Convert.ToString(ConfigurationManager.AppSettings["AttachedDocumentFilePath"]);
            //if (string.IsNullOrEmpty(DocumentAttachmentUrl.TrainingMaterialsUpload)) { DocumentAttachmentUrl.TrainingMaterialsUpload = "~/UploadedTrainingMaterials"; }

         

            var userId = ConfigurationManager.AppSettings["UserId"];
            var password = ConfigurationManager.AppSettings["Password"];

            DatabaseConfiguration.UserId = new DataDecryption().GetDecryptedValue(userId);
            DatabaseConfiguration.Password = new DataDecryption().GetDecryptedValue(password);

            DatabaseConfiguration.DefaultTimeout = Convert.ToInt32(ConfigurationManager.AppSettings["DefaultTimeout"]);

            ////DataBase Connection Old
            //DatabaseConfiguration.ConnectionString = @"server =" + DatabaseConfiguration.ServerName +
            //      "; database = " + DatabaseConfiguration.DatabaseName + "; uid=" + DatabaseConfiguration.UserId +
            //      "; pwd=" + DatabaseConfiguration.Password + ";";

            DatabaseConfiguration.ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];

            ReportHelper.IsCrystalReportViewerWorks = Convert.ToBoolean(ConfigurationManager.AppSettings["IsCrystalReportViewerWorks"]);
            ReportHelper.PdfExportFilePath = ConfigurationManager.AppSettings["PdfExportFilePath"];

            AppDbConnection.ConnectionString = DatabaseConfiguration.ConnectionString;

            //NinjectDependencyBinding.RegisterDependencyResolver();

            Application.UnLock();

        }

        void Session_Start(object sender, EventArgs e)
        {
            Application.Lock();
            Application["UserOnline"] = (int)Application["UserOnline"] + 1;
            Session.Timeout = 1200;
            Application.UnLock();
        }

        void Session_End(object sender, EventArgs e)
        {
            Application.Lock();
            Application["UserOnline"] = (int)Application["UserOnline"] - 1;
            Application.UnLock();
            Session.Abandon();
        }

        void Session_OnEnd(object sender, EventArgs e)
        {
            Application.Lock();
            Application["UserOnline"] = (int)Application["UserOnline"] - 1;
            Application.UnLock();
        }

        void Application_BeginRequest(object sender, EventArgs e)
        {
            var cultureInfo = (CultureInfo)CultureInfo.CurrentCulture.Clone();
            cultureInfo.DateTimeFormat.ShortDatePattern = "dd-MMM-yyyy";
            cultureInfo.DateTimeFormat.DateSeparator = "-";
            Thread.CurrentThread.CurrentCulture = cultureInfo;

            #region Crystal Report Image Handler


            var p = Request.Path.ToLower().Trim();
            if (p.EndsWith("/crystalimagehandler.aspx") && p != "/crystalimagehandler.aspx")
            {
                var fullpath = Request.Url.AbsoluteUri.ToLower();
                var index = fullpath.IndexOf("/crystalimagehandler.aspx", StringComparison.Ordinal);
                Response.Redirect(fullpath.Substring(index));
            }

            #endregion
        }

        private void Application_Error(object sender, EventArgs e)
        {
            var error = Server.GetLastError();
        }

    }
}
