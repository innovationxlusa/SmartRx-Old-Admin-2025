using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using Microsoft.Office.Interop.Excel;
using DataTable = System.Data.DataTable;
using System.Web.UI;

namespace Utility.Models
{
    public class ExcelExportHelper
    {
        public static byte[] ExportToExcel(DataTable data, string fileName)
        {
            var gridView = new GridView();
            gridView.DataSource = data;
            gridView.DataBind();
            gridView.BorderStyle = BorderStyle.None;
            gridView.BorderWidth = 0;
            gridView.GridLines = GridLines.Both;
            System.Web.HttpContext.Current.Response.ClearContent();
            System.Web.HttpContext.Current.Response.Buffer = true;
            System.Web.HttpContext.Current.Response.AddHeader("content-disposition", "attachment; fileName=" + fileName);
            System.Web.HttpContext.Current.Response.ContentType = "application/ms-excel";
            System.Web.HttpContext.Current.Response.Charset = "";
            var sw = new StringWriter();
            byte[] toBytes = Encoding.ASCII.GetBytes(sw.ToString());
            var htw = new HtmlTextWriter(sw);
            gridView.RenderControl(htw);
            System.Web.HttpContext.Current.Response.Output.Write(sw.ToString());
            System.Web.HttpContext.Current.Response.Flush();
            System.Web.HttpContext.Current.Response.End();
            return toBytes;
        }
    }
}
