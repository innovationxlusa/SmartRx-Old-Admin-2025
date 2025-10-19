using System;

namespace Utility.BLL.Interfaces
{
    public interface IDateTimeUtilityManager
    {
        string GetServerDateInString();
        DateTime GetServerDate();
        DateTime ConvertStringToDate(string stringDate);
        string CreateStringFromDate(DateTime dtValue);
        DateTime CreateDateFromString(string strDateValue);
        bool IsFutureDate(string strDateValue);
        int FindYearFromGivenDate(string strGivenDate);
        int FindMonthFromGivenDate(string strGivenDate);
        bool IsFutureDate(string strYear, string strMonth);
        bool IsCurrentOrFutureMonth(string strYear, string strMonth);
        bool IsLaterDate(string strGivenDate, string strChkWithDate);
        bool IsSameDate(string strGivenDate, string strChkWithDate);
        bool IsEqualOrGreaterDate(string strGivenDate, string strChkWithDate);
        bool IsGreaterDate(string strGivenDate, string strChkWithDate);
        int FindYearDifference(string strFromDate, string strToDate);
        int FindMonthDifference(string strFromDate, string strToDate);
        int GetDayDiff(string strDateFrom, string strDateTo);
        decimal GetTotalDays(string startDate, string endDate);
    }
}
