using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Project.Core.BLL.Security.Interfaces;
using Project.Core.Models.Security;
using Utility.Models;
using Utility.BLL;
using Project.Core.BLL.Security.Manager;

namespace Project.Core.BLL.Utilities
{
    public class CrystalReportParameters
    {
        private readonly IClientCompanyManager _iClientCompanyManager;
        public CrystalReportParameters(IClientCompanyManager iClientCompanyManager)
        {
            _iClientCompanyManager = new ClientCompanyManager();
        }
        public CrystalReportHelper SetReportParameters(string companyId, string reportPath, string reportTitle, string dynamicColumn, DataTable data, string sortedString, AppSession session)
        {
            DataView dv = data.DefaultView;
            if (!string.IsNullOrEmpty(sortedString))
            {
                dv.Sort = sortedString;
            }
            var client = _iClientCompanyManager.Get(session.CompanyID);

            var company = new ClientCompany();
            company = _iClientCompanyManager.Get(companyId);
            var crystalReportHelper = new CrystalReportHelper();

            if (client.GroupName.ToUpper() == company.CompanyName.ToUpper())
            {
                client.CompanyName = "";
            }

            crystalReportHelper.SetParameter("ClientName", client.CompanyName);
            crystalReportHelper.SetParameter("ClientAddress","");

            if (!(string.IsNullOrEmpty(company.LogoUrl)) || !(string.IsNullOrWhiteSpace(company.LogoUrl)))
            {
                company.CompanyName = String.Empty;
                company.CompanyAddress = string.Empty;
                crystalReportHelper.SetParameter("LogoUrl", HttpContext.Current.Server.MapPath(company.LogoUrl));
               
            }
            else
            {
                crystalReportHelper.SetParameter("LogoUrl", "");
            }
            crystalReportHelper.SetParameter("CompanyName", string.IsNullOrEmpty(company.CompanyName) ? "" : company.CompanyName);
            crystalReportHelper.SetParameter("CompanyAddress", string.IsNullOrEmpty(company.CompanyAddress) ? "" : company.CompanyAddress);
            crystalReportHelper.SetParameter("ReportTitle", reportTitle);
            if (!string.IsNullOrEmpty(dynamicColumn))
            {
                crystalReportHelper.SetParameter("ColumnName", dynamicColumn);
            }

            crystalReportHelper.ReportFile = reportPath;
            crystalReportHelper.DataSource = string.IsNullOrEmpty(sortedString) ? data : dv.ToTable();
            return crystalReportHelper;
        }
    }
}
