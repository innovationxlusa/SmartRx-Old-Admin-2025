using System;
using System.Globalization;
using System.Web.Script.Serialization;

namespace Utility.Models
{
    public class DateConverter
    {
        public static DateTime JsonToDateTime(string jsonDate,int timeZoneOffset)
        {
            var date = DateTime.MinValue;

            if (!string.IsNullOrWhiteSpace(jsonDate))
            {
                var serializer = new JavaScriptSerializer();
                jsonDate=jsonDate.Replace('/',' ').Trim();
                jsonDate = "\"\\/" + jsonDate + "\\/\"";
                date = serializer.Deserialize<DateTime>(jsonDate);
                timeZoneOffset = timeZoneOffset * (-1);
                date = date.AddMinutes(timeZoneOffset);
            }
            return date;
        }

        public static DateTime GetFirstDateOfMonth(DateTime d)
        {
            var date = new DateTime();
            date = new DateTime(d.Year, d.Month, 1);
            return date;
        }

        public static DateTime GetLastDateOfMonth(DateTime d)
        {
            var date = new DateTime();
            date = new DateTime(d.Year, d.Month, 1);
            date = date.AddMonths(1);
            date = date.AddDays(-1);

            return date;
        }

        public static DateTime GetDate(string d)
        {
            var s = d.Split(',');
            var month = DateTime.ParseExact(s[0].Trim(), "MMMM", new CultureInfo("en-US")).Month;
            return new DateTime(Convert.ToInt32(s[1].Trim()), month, 1);
        }

        public static DateTime GetFormatedDate(string d)
        {
            var s = d.Split('-');
            var month = DateTime.ParseExact(s[1].Trim(), "MMM", new CultureInfo("en-US")).Month;
            return new DateTime(Convert.ToInt32(s[2].Trim()), month, Convert.ToInt32(s[0].Trim()));
        }
    }
}
