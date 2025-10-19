using System;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Web;

namespace SCALED.ReportViewer
{
    public partial class GenericReportViewer : System.Web.UI.Page
    {
        private ReportDocument _reportDocument;
       

        protected void Page_Init(object sender, EventArgs e)
        {
            _reportDocument = Session["ReportDocument"] as ReportDocument;
            
                try
                {
                    if (_reportDocument != null)
                    {
                        //CommonCrystalReportViewer.ToolPanelView = ToolPanelViewType.None;
                        //CommonCrystalReportViewer.ReportSource = _reportDocument;
                        //CommonCrystalReportViewer.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    if (_reportDocument != null)
                    {
                        //CommonCrystalReportViewer.ReportSource = _reportDocument;
                        //CommonCrystalReportViewer.DataBind();
                    }
                }
            
        }
    }
}