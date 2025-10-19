using System;
using CrystalDecisions.Shared;

namespace Project.Core.Models.Common
{
    public static class CrystalReportExportFormat
    {
        public static  ExportFormatType GetReportFileFormat(int type)
        {
            if (type == 1)
            {
                return ExportFormatType.PortableDocFormat;
            }
            if (type == 2)
            {
                return ExportFormatType.Excel;
            }
            if (type == 3)
            {
                return ExportFormatType.WordForWindows;
            }
            if (type == 4)
            {
                return ExportFormatType.Text;
            }
            return ExportFormatType.PortableDocFormat;
        }

        public static String GetReportFileFormatContentType(int type)
        {
            if (type == 1)
            {
                return "application/pdf";
            }
            if (type == 2)
            {
                return "application/excel";
            }
            if (type == 3)
            {
                return "application/msword";
            }
            if (type == 4)
            {
                return "text/plain";
            }
            return "application/pdf";
        }

        public static String GetReportFileExtention(int type)
        {
            if (type == 1)
            {
                return "pdf";
            }
            if (type == 2)
            {
                return "xls";
            }
            if (type == 3)
            {
                return "docx";
            }
            if (type == 4)
            {
                return "txt";
            }
            return "pdf";
        }
    }
}
