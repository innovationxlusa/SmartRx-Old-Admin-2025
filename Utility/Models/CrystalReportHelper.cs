using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace Utility.Models
{

    public enum CrystalExportFormat
    {
        Word,
        Excel,
        RichText,
        PortableDocFormat
    }

    public class SubReport
    {
        public string SubReportName { get; set; }
        public object SubReportObject { get; set; }
    }

    public class CrystalReportHelper : IDisposable
    {
        #region Local Variables

        private ReportDocument _reportDocument;
        private DataTable _reportData;
        private readonly List<SubReport> _subReports;

        private string _reportFile;
        private bool _reportIsOpen;
        private readonly SortedList _parameters;

        #endregion

        #region Constructors

        public CrystalReportHelper()
        {
            _parameters = new SortedList();
            _subReports = new List<SubReport>();

            if (_reportDocument != null)
            {
                _reportDocument.Close();
                _reportDocument.Dispose();
            }
        }

        public CrystalReportHelper(ReportDocument report)
        {
            _reportDocument = report;
        }

        public CrystalReportHelper(string reportFile)
        {
            _reportDocument = CreateReportDocument(reportFile);
        }


        #endregion

        #region Private methods

        private static ExportFormatType GetExportType(CrystalExportFormat exportFormat)
        {
            ExportFormatType result;

            switch (exportFormat)
            {
                case CrystalExportFormat.Word:
                    result = ExportFormatType.WordForWindows;
                    break;
                case CrystalExportFormat.Excel:
                    result = ExportFormatType.Excel;
                    break;
                case CrystalExportFormat.RichText:
                    result = ExportFormatType.RichText;
                    break;
                case CrystalExportFormat.PortableDocFormat:
                    result = ExportFormatType.PortableDocFormat;
                    break;
                default:
                    throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, "Unsupported export format '{0}'.", exportFormat));
            }
            return result;
        }

        private static string FileName(string fullPath)
        {
            if (!string.IsNullOrEmpty(fullPath))
            {
                int pos = fullPath.LastIndexOf(@"\", StringComparison.Ordinal);

                if (pos > 0)
                {
                    return fullPath.Substring(pos + 1);
                }
            }
            return fullPath;
        }

        private static string FileExtension(string fullPath)
        {
            if (!string.IsNullOrEmpty(fullPath))
            {
                string fileName = FileName(fullPath);

                int pos = fileName.LastIndexOf(".", StringComparison.Ordinal);

                if (pos > 0)
                {
                    return fileName.Substring(pos + 1);
                }
            }
            return string.Empty;
        }

        private static CrystalExportFormat GetExportFormat(string fileName)
        {
            CrystalExportFormat result;

            switch (FileExtension(fileName.ToUpper(CultureInfo.CurrentCulture)))
            {
                case "DOC":
                    result = CrystalExportFormat.Word;
                    break;
                case "XLS":
                    result = CrystalExportFormat.Excel;
                    break;
                case "RTF":
                    result = CrystalExportFormat.RichText;
                    break;
                case "PDF":
                    result = CrystalExportFormat.PortableDocFormat;
                    break;
                default:
                    throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, "Unsupported export format for file '{0}'.", fileName));
            }
            return result;
        }

        private void AssignDataSet()
        {
            _reportDocument.SetDataSource(_reportData);
        }

        private void FillSubReport()
        {
            foreach (var sub in _subReports)
            {
                _reportDocument.Subreports[sub.SubReportName].SetDataSource(sub.SubReportObject);
            }
        }

        private ReportDocument CreateReportDocument(string reportFile)
        {
            var newDocument = new ReportDocument();

            _reportFile = reportFile;
            newDocument.Load(reportFile);

            return newDocument;
        }

        private void SetParameters()
        {
            foreach (ParameterFieldDefinition parameter in _reportDocument.DataDefinition.ParameterFields)
            {
                    try
                    {
                        ParameterValues currentValues = parameter.CurrentValues;
                        currentValues.Clear();
                        var newValue = new ParameterDiscreteValue();

                        if (_parameters.ContainsKey(parameter.Name)) { newValue.Value = _parameters[parameter.Name]; }
                        currentValues.Add(newValue);
                        parameter.ApplyCurrentValues(currentValues);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
              
            }
        }

        private void SetParametersForSubReport()
        {
            var paramCount = 0;
            foreach (ParameterFieldDefinition parameter in _reportDocument.DataDefinition.ParameterFields)
            {
                if (paramCount < 6)
                {
                    try
                    {
                        ParameterValues currentValues = parameter.CurrentValues;
                        currentValues.Clear();
                        var newValue = new ParameterDiscreteValue();

                        if (_parameters.ContainsKey(parameter.Name)) { newValue.Value = _parameters[parameter.Name]; }
                        currentValues.Add(newValue);
                        parameter.ApplyCurrentValues(currentValues);
                        paramCount = paramCount + 1;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(ex.Message);
                    }
                }


            }
        }

        #endregion

        #region Public properties

        public ReportDocument ReportSource
        {
            get
            {
                return _reportDocument;
            }
            set
            {
                if (_reportDocument != null)
                {
                    _reportDocument.Dispose();
                    _reportDocument = null;
                }
                _reportDocument = value;
                if (value == null)
                {
                    _reportFile = null;
                }
            }
        }

        public string ReportFile
        {
            get
            {
                return _reportFile;
            }
            set
            {
                if (_reportDocument != null)
                {
                    _reportDocument.Dispose();
                }
                if (value != null && value.Trim().Length > 0)
                {
                    _reportDocument = CreateReportDocument(value);
                }
                else
                {
                    _reportFile = value;
                    _reportDocument = null;
                }
            }
        }

        public DataTable DataSource
        {
            get
            {
                return _reportData;
            }
            set
            {
                if (_reportData != null)
                {
                    _reportData.Dispose();
                }
                _reportData = value;
            }
        }


        #endregion

        #region Public static properties

        public static string ExportFilter
        {
            get
            {
                var filter = new StringBuilder();

                filter.Append("Rich text (*.rtf)|*.rtf|");
                filter.Append("Excel (*.xls)|*.xls|");
                filter.Append("Word (*.doc)|*.doc|");
                filter.Append("Portable Document Format (*.pdf)|*.pdf");

                return filter.ToString();
            }
        }

        #endregion

        #region Public methods

        public void SetParameter(string name, object value)
        {
            if (_parameters.ContainsKey(name))
            {
                _parameters[name] = value;
            }
            else
            {
                _parameters.Add(name, value);
            }
        }

        public void SubReport(string name, object dataSource)
        {
            _subReports.Add(new SubReport { SubReportName = name, SubReportObject = dataSource });
        }

        public void Close()
        {
            if (!_reportIsOpen) throw new InvalidOperationException("The report is already closed.");
            if (_reportDocument != null)
            {
                _reportDocument.Close();
                _reportDocument.Dispose();
            }
            _reportIsOpen = false;
        }

        public void Open()
        {
            if (_reportDocument == null) throw new InvalidOperationException("First assign a report document.");
            if (_reportIsOpen) throw new InvalidOperationException("The report is already open.");

            if (_reportData != null)
            {
                FillSubReport();
                AssignDataSet();
            }
            SetParameters();
            _reportIsOpen = true;
        }

        public void OpenSubreport()
        {
            if (_reportDocument == null) throw new InvalidOperationException("First assign a report document.");
            if (_reportIsOpen) throw new InvalidOperationException("The report is already open.");

            if (_reportData != null)
            {
                FillSubReport();
                AssignDataSet();
            }
            SetParametersForSubReport();
            _reportIsOpen = true;
        }

        public void Refresh()
        {
            if (!_reportIsOpen) throw new InvalidOperationException("The report is not open.");

            _reportDocument.Refresh();
        }

        public void Print(string printerName, int nrCopies, bool collatePages, int firstPage, int lastPage)
        {
            bool openedHere = false;

            try
            {
                if (!_reportIsOpen)
                {
                    Open();
                    openedHere = true;
                }

                _reportDocument.PrintOptions.PrinterName = printerName;

                if (firstPage < 1) firstPage = 0;
                if ((lastPage < 1) || (lastPage > 9999)) lastPage = 0;

                _reportDocument.PrintToPrinter(nrCopies, collatePages, firstPage, lastPage);
            }
            finally
            {
                if (openedHere)
                {
                    Close();
                }
            }
        }

        public void Print()
        {
            Print(string.Empty, 1, false, 0, 0);
        }

        public void Export(string fileName)
        {
            Export(fileName, GetExportFormat(fileName));
        }

        public void Export(string fileName, CrystalExportFormat exportFormat)
        {
            bool openedHere = false;

            try
            {
                if (!_reportIsOpen)
                {
                    Open();
                    openedHere = true;
                }

                _reportDocument.ExportToDisk(GetExportType(exportFormat), fileName);
            }
            finally
            {
                if (openedHere)
                {
                    Close();
                }
            }
        }

        public ActionResult PreviewOrExportWithSubReport(string fileName = "PdfReport.pdf")
        {
            bool openedHere = false;
            try
            {
                if (!_reportIsOpen)
                {
                    OpenSubreport();
                    openedHere = true;
                }

                if (!ReportHelper.IsCrystalReportViewerWorks)
                {
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.Buffer = false;
                    HttpContext.Current.Response.ClearHeaders();
                    HttpContext.Current.Response.ContentType = "application/pdf";
                    HttpContext.Current.Response.AddHeader("content-disposition", "inline;Filename=" + fileName);
                    Stream stream = _reportDocument.ExportToStream(GetExportType(CrystalExportFormat.PortableDocFormat));
                    byte[] bytes;
                    using (var br = new BinaryReader(stream))
                    {
                        bytes = br.ReadBytes((int)stream.Length);
                    }
                    HttpContext.Current.Response.BinaryWrite(bytes);
                    HttpContext.Current.Response.End();
                    _reportDocument.Close();
                    _reportDocument.Dispose();
                    _reportDocument = null;
                    GC.Collect();
                }
                else
                {
                    HttpContext.Current.Session["ReportDocument"] = _reportDocument;
                    HttpContext.Current.Response.Redirect("/ReportViewer/GenericReportViewer.aspx");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            finally
            {
                if (openedHere)
                {
                    Close();
                }
            }
            return null;
        }

        public ActionResult ExportWithSubReportInSpecificFormat(string fileName, int exportType)
        {
            bool openedHere = false;
            try
            {
                if (!_reportIsOpen)
                {
                    OpenSubreport();
                    openedHere = true;
                }

                if (!ReportHelper.IsCrystalReportViewerWorks)
                {
                    CrystalExportFormat format = new CrystalExportFormat();
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.Buffer = false;
                    HttpContext.Current.Response.ClearHeaders();
                    switch (exportType)
                    {
                        case 1:
                            HttpContext.Current.Response.ContentType = "application/pdf";
                            format = CrystalExportFormat.PortableDocFormat;
                            break;
                        case 2:
                            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                            format = CrystalExportFormat.Excel;
                            break;
                        case 3:
                            HttpContext.Current.Response.ContentType = "application/msword";
                            format = CrystalExportFormat.Word;
                            break;
                        case 4:
                            HttpContext.Current.Response.ContentType = "application/rtf";
                            format = CrystalExportFormat.RichText;
                            break;
                    }
                    HttpContext.Current.Response.AddHeader("content-disposition", "inline;Filename=" + fileName);
                    Stream stream = _reportDocument.ExportToStream(GetExportType(format));
                    byte[] bytes;
                    using (var br = new BinaryReader(stream))
                    {
                        bytes = br.ReadBytes((int)stream.Length);
                    }
                    HttpContext.Current.Response.BinaryWrite(bytes);
                    HttpContext.Current.Response.End();
                    _reportDocument.Close();
                    _reportDocument.Dispose();
                    _reportDocument = null;
                    GC.Collect();
                }
                else
                {
                    HttpContext.Current.Session["ReportDocument"] = _reportDocument;
                    HttpContext.Current.Response.Redirect("/ReportViewer/GenericReportViewer.aspx");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }

            finally
            {
                if (openedHere)
                {
                    Close();
                }
            }
            return null;
        }

        public ActionResult PreviewOrExport(string fileName = "PdfReport.pdf")
        {
            Open();
            bool openedHere = false;
            try
            {
                if (!_reportIsOpen)
                {
                    Open();
                    openedHere = true;
                }

                if (!ReportHelper.IsCrystalReportViewerWorks)
                {

                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.Buffer = false;
                    HttpContext.Current.Response.ClearHeaders();
                    HttpContext.Current.Response.ContentType = "application/pdf";
                    HttpContext.Current.Response.AddHeader("content-disposition", "inline;Filename=" + fileName);
                    Stream stream = _reportDocument.ExportToStream(GetExportType(CrystalExportFormat.PortableDocFormat));
                    byte[] bytes;
                    using (var br = new BinaryReader(stream))
                    {
                        bytes = br.ReadBytes((int)stream.Length);
                    }
                    HttpContext.Current.Response.BinaryWrite(bytes);
                    HttpContext.Current.Response.End();
                    _reportDocument.Close();
                    _reportDocument.Dispose();
                    _reportDocument = null;
                    GC.Collect();
                }
                else
                {
                    HttpContext.Current.Session["ReportDocument"] = _reportDocument;
                    HttpContext.Current.Response.Redirect("/ReportViewer/GenericReportViewer.aspx");
                }
            }
            finally
            {
                if (openedHere)
                {
                    Close();
                }
            }
            return null;
        }

        public ActionResult ExportInSelectedFormat(string fileName, int exportType)
        {
            Open();
            bool openedHere = false;
            try
            {
                if (!_reportIsOpen)
                {
                    Open();
                    openedHere = true;
                }

                if (!ReportHelper.IsCrystalReportViewerWorks)
                {
                    CrystalExportFormat format = new CrystalExportFormat();
                    HttpContext.Current.Response.Clear();
                    HttpContext.Current.Response.Buffer = false;
                    HttpContext.Current.Response.ClearHeaders();
                    switch (exportType)
                    {
                        case 1:
                            HttpContext.Current.Response.ContentType = "application/pdf";
                            format = CrystalExportFormat.PortableDocFormat;
                            break;
                        case 2:
                            HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                            format = CrystalExportFormat.Excel;
                            break;
                        case 3:
                            HttpContext.Current.Response.ContentType = "application/msword";
                            format = CrystalExportFormat.Word;
                            break;
                        case 4:
                            HttpContext.Current.Response.ContentType = "application/rtf";
                            format = CrystalExportFormat.RichText;
                            break;
                    }

                    HttpContext.Current.Response.AddHeader("content-disposition", "inline;Filename=" + fileName);
                    Stream stream = _reportDocument.ExportToStream(GetExportType(format));
                    byte[] bytes;
                    using (var br = new BinaryReader(stream))
                    {
                        bytes = br.ReadBytes((int)stream.Length);
                    }
                    HttpContext.Current.Response.BinaryWrite(bytes);
                    HttpContext.Current.Response.End();
                    _reportDocument.Close();
                    _reportDocument.Dispose();
                    _reportDocument = null;
                    GC.Collect();
                }
                else
                {
                    HttpContext.Current.Session["ReportDocument"] = _reportDocument;
                    HttpContext.Current.Response.Redirect("/ReportViewer/GenericReportViewer.aspx");
                }
            }
            finally
            {
                if (openedHere)
                {
                    Close();
                }
            }
            return null;
        }

        #endregion

        #region IDisposable Members

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_reportIsOpen)
                {
                    _reportDocument.Close();
                }
                if (_reportDocument != null)
                {
                    _reportDocument.Dispose();
                    _reportDocument = null;
                }

                if (_reportData != null)
                {
                    _reportData.Dispose();
                    _reportData = null;
                }
            }
        }

        #endregion
    }
}
