using System;
using System.Security.Cryptography;
using System.Text;

namespace Utility.Models
{
    public class DataHashUtilities
    {
        public static string HashPassword(string password)
        {

            var randomSalt = GetRandomSalt();
            var currentHash = randomSalt + password;
            var str = Sha256Hex(currentHash);
            return randomSalt + str;
        }

        public static Boolean ValidatePassword(string password, string correctHash)
        {

            if (correctHash.Length < 128)
                throw new Exception("Correct hash is not 128 hex characters!");

            var str = correctHash.Substring(0, 64);
            var actualPassword = correctHash.Substring(64, 64);
            var providedPassword = Sha256Hex(str + password);
            return String.CompareOrdinal(actualPassword, providedPassword) == 0 ? true : false;
        }

        private static string GetRandomSalt()
        {
            var cryptoServiceProvider = new RNGCryptoServiceProvider();
            var array = new byte[32];
            cryptoServiceProvider.GetBytes(array);
            return BytesToHex(array);
        }

        private static string BytesToHex(byte[] toConvert)
        {
            var stringBuilder = new StringBuilder(toConvert.Length * 2);

            foreach (var data in toConvert)
            {
                stringBuilder.Append(data.ToString("x2"));
            }
            return stringBuilder.ToString();
        }

        private static string Sha256Hex(string toHash)
        {
            var sha256Managed = new SHA256Managed();
            var bytes = Encoding.UTF8.GetBytes(toHash);
            return BytesToHex(sha256Managed.ComputeHash(bytes));
        }
    }
}
