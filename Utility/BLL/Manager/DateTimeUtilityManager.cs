using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Project.Core.Data;
using Project.Core.Data.Utility.Interfaces;
using Utility.BLL.Interfaces;
using Utility.Data.Repositories;

namespace Utility.BLL.Manager
{
    public class DateTimeUtilityManager : BllCommon, IDateTimeUtilityManager
    {
        private readonly IDateTimeRepository _iDateTimeRepository;

        private static DateTime _cDtDate;
        private static DateTime _cDtDateA;
        private static DateTime _cDtDateB;

        private static int _cIntDay;
        private static int _cIntMonth;
        private static int _cIntYear;

        public DateTimeUtilityManager()
        {
            _iDateTimeRepository = new DateTimeRepository(_dbContext);
        }

        public string GetServerDateInString()
        {
            try
            {
                _dbContext.Open();
                return _iDateTimeRepository.GetServerDate().ToString("dd-MMM-yyyy");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public DateTime GetServerDate()
        {
            try
            {
                _dbContext.Open();
                return _iDateTimeRepository.GetServerDate();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                _dbContext.Close();
            }
        }

        public DateTime ConvertStringToDate(string stringDate)
        {
            return Convert.ToDateTime(stringDate);
        }

        public decimal GetTotalDays(string startDate, string endDate)
        {
            var totalDays = (ConvertStringToDate(startDate) - ConvertStringToDate(endDate)).TotalDays + 1;
            if (totalDays < 0)
            {
                totalDays = 0;
            }
            return (decimal)totalDays;
        }

        public string CreateStringFromDate(DateTime dtValue)
        {
            return dtValue.ToString("dd-MMM-yyyy");
        }

        public DateTime CreateDateFromString(DateTime strDateValue)
        {
            throw new NotImplementedException();
        }

        public DateTime CreateDateFromString(string strDateValue)
        {
            if (strDateValue.Length >= 11)
            {
                strDateValue = Convert.ToDateTime(strDateValue).ToString("dd-MM-yyyy");
                _cIntDay = Convert.ToInt32(strDateValue.Substring(0, 2));
                _cIntMonth = Convert.ToInt32(strDateValue.Substring(3, 2));
                _cIntYear = Convert.ToInt32(strDateValue.Substring(6, 4));
            }
            else if (strDateValue.Length == 10)
            {
                //strDateValue=Convert.ToDateTime(strDateValue).ToString("dd-MM-yyyy");
                _cIntDay = Convert.ToInt32(strDateValue.Substring(0, 2));
                _cIntMonth = Convert.ToInt32(strDateValue.Substring(3, 2));
                _cIntYear = Convert.ToInt32(strDateValue.Substring(6, 4));
            }
            else if (strDateValue.Length == 9)
            {
                _cIntDay = Convert.ToInt32(strDateValue.Substring(0, 2));
                _cIntMonth = Convert.ToInt32(strDateValue.Substring(3, 2));
                _cIntYear = 2000 + Convert.ToInt32(strDateValue.Substring(6, 3));
            }
            else if (strDateValue.Length == 8)
            {
                _cIntDay = Convert.ToInt32(strDateValue.Substring(0, 2));
                _cIntMonth = Convert.ToInt32(strDateValue.Substring(3, 2));
                if (2000 + Convert.ToInt32(strDateValue.Substring(6, 2)) > DateTime.Today.Year + 25)
                {
                    _cIntYear = 1900 + Convert.ToInt32(strDateValue.Substring(6, 2));
                }
                else
                {
                    _cIntYear = 2000 + Convert.ToInt32(strDateValue.Substring(6, 2));
                }
            }
            else if (strDateValue.Length == 7)
            {
                _cIntDay = Convert.ToInt32(strDateValue.Substring(0, 2));
                _cIntMonth = Convert.ToInt32(strDateValue.Substring(3, 2));

                _cIntYear = 2000 + Convert.ToInt32(strDateValue.Substring(6, 1));

            }

            _cDtDate = new DateTime(_cIntYear, _cIntMonth, _cIntDay);

            return _cDtDate;
        }

        public bool IsFutureDate(string strDateValue)
        {
            try
            {
                _cDtDateA = CreateDateFromString(strDateValue);
                _cDtDateB = CreateDateFromString(GetServerDate().ToString());

                return _cDtDateA > _cDtDateB;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public int FindYearFromGivenDate(string strGivenDate)
        {
            _cDtDateA = CreateDateFromString(strGivenDate);
            return Convert.ToInt32(_cDtDateA.Year);
        }

        public int FindMonthFromGivenDate(string strGivenDate)
        {
            _cDtDateA = CreateDateFromString(strGivenDate);
            return Convert.ToInt32(_cDtDateA.Month);
        }

        public bool IsFutureDate(string strYear, string strMonth)
        {
            bool blnRet = true;
            try
            {
                int givenYear = Convert.ToInt32(strYear.Trim());
                int givenMonth = Convert.ToInt32(strMonth.Trim());
                int currYear = FindYearFromGivenDate(GetServerDate().ToString());
                int currMonth = FindMonthFromGivenDate(GetServerDate().ToString());

                if (givenYear < currYear)
                {
                    blnRet = false;
                }
                else if (givenYear == currYear)
                {
                    if (givenMonth <= currMonth)
                    {
                        blnRet = false;
                    }
                    else
                    {
                        blnRet = true;
                    }
                }
                else
                {
                    blnRet = true;
                }
            }
            catch (Exception ex)
            {
                blnRet = true;
            }
            return blnRet;
        }

        public bool IsCurrentOrFutureMonth(string strYear, string strMonth)
        {
            bool blnRet = true;
            try
            {
                int givenYear = Convert.ToInt32(strYear.Trim());
                int givenMonth = Convert.ToInt32(strMonth.Trim());
                int currYear = FindYearFromGivenDate(GetServerDate().ToString());
                int currMonth = FindMonthFromGivenDate(GetServerDate().ToString());

                if (givenYear < currYear)
                {
                    blnRet = false;
                }
                else if (givenYear == currYear)
                {
                    blnRet = givenMonth >= currMonth;
                }
                else
                {
                    blnRet = true;
                }
            }
            catch (Exception ex)
            {
                blnRet = true;
            }
            return blnRet;
        }

        public DateTime GetLastDateOfMonth(int strYear, int strMonth)
        {
            try
            {
                return new DateTime(strYear, strMonth, DateTime.DaysInMonth(strYear, strMonth));
            }
            catch (Exception ex)
            {
                throw new Exception();
            }
        }

        public DateTime GetFirstDateOfMonth(int strYear, int strMonth)
        {
            try
            {
                return new DateTime(strYear, strMonth,01);
            }
            catch (Exception ex)
            {
                throw new Exception();
            }
        }

        public bool IsLaterDate(string strGivenDate, string strChkWithDate)
        {
            try
            {
                _cDtDateA = CreateDateFromString(strGivenDate);
                _cDtDateB = CreateDateFromString(strChkWithDate);

                return _cDtDateA > _cDtDateB;
            }
            catch (Exception ex)
            {
                return true;
            }
        }

        public bool IsSameDate(string strGivenDate, string strChkWithDate)
        {
            try
            {
                _cDtDateA = CreateDateFromString(strGivenDate);
                _cDtDateB = CreateDateFromString(strChkWithDate);

                return (_cDtDateA == _cDtDateB ? true : false);
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool IsEqualOrGreaterDate(string strGivenDate, string strChkWithDate)
        {
            try
            {
                _cDtDateA = CreateDateFromString(strGivenDate);
                _cDtDateB = CreateDateFromString(strChkWithDate);

                return (_cDtDateA >= _cDtDateB ? true : false);
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool IsGreaterDate(string strGivenDate, string strChkWithDate)
        {
            try
            {
                _cDtDateA = CreateDateFromString(strGivenDate);
                _cDtDateB = CreateDateFromString(strChkWithDate);

                return (_cDtDateA > _cDtDateB ? true : false);
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public int FindYearDifference(string strFromDate, string strToDate)
        {
            try
            {
                _cDtDateA = CreateDateFromString(strFromDate);
                _cDtDateB = CreateDateFromString(strToDate);

                return Convert.ToInt32(_cDtDateB.Year) - Convert.ToInt32(_cDtDateA.Year);
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public int FindMonthDifference(string strFromDate, string strToDate)
        {

            _cDtDateA = CreateDateFromString(strFromDate);
            _cDtDateB = CreateDateFromString(strToDate);

            int i = Convert.ToInt32(_cDtDateB.Year) - Convert.ToInt32(_cDtDateA.Year);

            int j = Convert.ToInt32(_cDtDateB.Month);
            int k = Convert.ToInt32(_cDtDateA.Month);

            if (i > 0)
            {
                i = (i - 1) * 12;
                i = i + j + (12 - k);
            }
            else if (i == 0)
            {
                if (j == k)
                {
                    i = 0;
                }
                else
                {
                    i = j - k;
                }
            }

            return i;
        }

        public int GetDayDiff(string strDateFrom, string strDateTo)
        {
            try
            {
                _cDtDateA = CreateDateFromString(strDateFrom);
                _cDtDateB = CreateDateFromString(strDateTo);

                TimeSpan tsMonthDiff = _cDtDateB - _cDtDateA;
                return tsMonthDiff.Days;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public bool IsNumber(string strNumber)
        {
            {
                return strNumber.All(char.IsDigit);
            }
        }

        public string DecryptionRc2(byte[] original, int intType)
        {
            try
            {
                var textConverter = new UTF8Encoding();
                var rc2Csp = new RC2CryptoServiceProvider();
                byte[] key;
                byte[] IV;


                if (intType == 1)
                {
                    IV = new byte[] { 0, 0, 1, 0, 253, 1, 0, 1, 0, 1, 1, 0, 0, 0, 1, 0 };
                    key = new byte[] { 2, 1, 1, 1, 1, 253, 0, 0 };
                }
                else
                {
                    IV = new byte[] { 168, 116, 121, 242, 74, 190, 70, 218, 153, 1, 34, 233, 50, 57, 4, 39 };
                    key = new byte[] { 131, 40, 47, 150, 236, 101, 166, 81 };
                }

                byte[] encrypted = original;

                ICryptoTransform decryptor = rc2Csp.CreateDecryptor(key, IV);

                var msDecrypt = new MemoryStream(encrypted);
                var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);

                var fromEncrypt = new byte[encrypted.Length];

                csDecrypt.Read(fromEncrypt, 0, fromEncrypt.Length);
                string roundtrip = textConverter.GetString(fromEncrypt);
                return roundtrip;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void EncryptionRc2(string Area, string original, ref string securityKey, int intType)
        {
            var textConverter = new UTF8Encoding();
            var rc2Csp = new RC2CryptoServiceProvider();
            byte[] key;
            byte[] IV;

            if (intType == 1)
            {
                IV = new byte[] { 0, 0, 1, 0, 253, 1, 0, 1, 0, 1, 1, 0, 0, 0, 1, 0 };
                key = new byte[] { 2, 1, 1, 1, 1, 253, 0, 0 };
            }
            else
            {
                IV = new byte[] { 168, 116, 121, 242, 74, 190, 70, 218, 153, 1, 34, 233, 50, 57, 4, 39 };
                key = new byte[] { 131, 40, 47, 150, 236, 101, 166, 81 };
            }

            ICryptoTransform encryptor = rc2Csp.CreateEncryptor(key, IV);
            var msEncrypt = new MemoryStream();
            var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write);
            byte[] toEncrypt = textConverter.GetBytes(original);

            csEncrypt.Write(toEncrypt, 0, toEncrypt.Length);
            csEncrypt.FlushFinalBlock();

            byte[] encrypted = msEncrypt.ToArray();

            string s = string.Empty;
            string t = string.Empty;
            for (int i = 0; i < encrypted.Length; i++)
            {
                if (i == encrypted.Length - 1)
                {
                    t = "000" + encrypted[i].ToString();
                    s += t.Substring(t.Length - 3, 3);
                }
                else
                {
                    t = "000" + encrypted[i].ToString();
                    s += t.Substring(t.Length - 3, 3) + "";
                }
            }
            securityKey = s;
        }

    }
}
