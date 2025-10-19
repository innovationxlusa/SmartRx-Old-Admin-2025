using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Utility.Models
{
    public class DataDecryption
    {
        private const string PassSALT1 = "98760555";
        private const string PassSALT2 = "12340555";
        private const int IniVal = 60;
        private const int ValRange = 65;
        private string AppPassword2 = "12340555";
        private string[] keyCode = { "H", "O", "C", "U", "Z", "E", "T", "A", "S", "R" };

        
        public string GenerateEncryptedString(string valueToEncrypt, string clientName)
        {
            var uTf8Encoding = new UTF8Encoding();
            var rijndaelManaged = new RijndaelManaged();
            var bytes = Encoding.ASCII.GetBytes(clientName);
            var rfc2898DeriveBytes = new Rfc2898DeriveBytes("19 15 21 20 08", bytes);
            rijndaelManaged.Key = rfc2898DeriveBytes.GetBytes(rijndaelManaged.KeySize / 8);
            rijndaelManaged.IV = rfc2898DeriveBytes.GetBytes(rijndaelManaged.BlockSize / 8);
            var transform = rijndaelManaged.CreateEncryptor(rijndaelManaged.Key, rijndaelManaged.IV);
            var memoryStream = new MemoryStream();
            var cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
            var bytes2 = uTf8Encoding.GetBytes(valueToEncrypt);
            cryptoStream.Write(bytes2, 0, bytes2.Length);
            cryptoStream.FlushFinalBlock();
            var inArray = memoryStream.ToArray();
            return Convert.ToBase64String(inArray);
        }

        public string GenerateDecryptedString(string valueToDecrypt, string clientName)
        {
            var buffer = Convert.FromBase64String(valueToDecrypt);
            var rijndaelManaged = new RijndaelManaged();
            var bytes = Encoding.ASCII.GetBytes(clientName);
            var rfc2898DeriveBytes = new Rfc2898DeriveBytes("19 15 21 20 08", bytes);
            rijndaelManaged.Key = rfc2898DeriveBytes.GetBytes(rijndaelManaged.KeySize / 8);
            rijndaelManaged.IV = rfc2898DeriveBytes.GetBytes(rijndaelManaged.BlockSize / 8);
            var transform = rijndaelManaged.CreateDecryptor(rijndaelManaged.Key, rijndaelManaged.IV);
            var stream = new MemoryStream(buffer);
            var stream2 = new CryptoStream(stream, transform, CryptoStreamMode.Read);
            var streamReader = new StreamReader(stream2);
            return streamReader.ReadLine();
        }

        public string GenerateSqlServerLoginPass(string valueToEncrypt, string clientName)
        {
            var uTf8Encoding = new UTF8Encoding();
            var rijndaelManaged = new RijndaelManaged();
            var bytes = Encoding.ASCII.GetBytes(clientName);
            var rfc2898DeriveBytes = new Rfc2898DeriveBytes("20 05 03 08", bytes);
            rijndaelManaged.Key = rfc2898DeriveBytes.GetBytes(rijndaelManaged.KeySize / 8);
            rijndaelManaged.IV = rfc2898DeriveBytes.GetBytes(rijndaelManaged.BlockSize / 8);
            var transform = rijndaelManaged.CreateEncryptor(rijndaelManaged.Key, rijndaelManaged.IV);
            var memoryStream = new MemoryStream();
            var cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
            var bytes2 = uTf8Encoding.GetBytes(valueToEncrypt);
            cryptoStream.Write(bytes2, 0, bytes2.Length);
            cryptoStream.FlushFinalBlock();
            var inArray = memoryStream.ToArray();
            return Convert.ToBase64String(inArray);
        }

        public string GetEncryptedValue(string clearText)
            {
                string EncryptionKey = "abc123";
                byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(clearBytes, 0, clearBytes.Length);
                            cs.Close();
                        }
                        clearText = Convert.ToBase64String(ms.ToArray());
                    }
                }
                return clearText;
            }
            public string GetDecryptedValue(string cipherText)
            {
                string EncryptionKey = "abc123";
                cipherText = cipherText.Replace(" ", "+");
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
                return cipherText;
            }
        

     
        public  string GenerateKey(string date, string clientId, int keyVariance)
        {
            var outPut = string.Empty;
            try
            {
                //var date = "31-Oct-2015";
                //var clientId = "0001";
                //int keyVariance = 0;

                if (keyVariance > 9 || keyVariance < 0)
                {
                    keyVariance = 0;
                }
                string day = string.Format("{0:D2}", Convert.ToDateTime(date).Day);
                string month = string.Format("{0:D2}", Convert.ToDateTime(date).Month);
                string year = string.Format("{0:D4}", Convert.ToDateTime(date).Year);


                var dayChar1 = keyCode[Convert.ToInt16(Convert.ToString(day[0])) + keyVariance > 9 ? Convert.ToInt16(Convert.ToString(day[0])) + keyVariance - 10 : Convert.ToInt16(Convert.ToString(day[0])) + keyVariance];
                var dayChar2 = keyCode[Convert.ToInt16(Convert.ToString(day[1])) + keyVariance > 9 ? Convert.ToInt16(Convert.ToString(day[1])) + keyVariance - 10 : Convert.ToInt16(Convert.ToString(day[1])) + keyVariance];
                var monthChar1 = keyCode[Convert.ToInt16(Convert.ToString(month[0])) + keyVariance > 9 ? Convert.ToInt16(Convert.ToString(month[0])) + keyVariance - 10 : Convert.ToInt16(Convert.ToString(month[0])) + keyVariance];
                var monthChar2 = keyCode[Convert.ToInt16(Convert.ToString(month[1])) + keyVariance > 9 ? Convert.ToInt16(Convert.ToString(month[1])) + keyVariance - 10 : Convert.ToInt16(Convert.ToString(month[1])) + keyVariance];
                var yearChar1 = keyCode[Convert.ToInt16(Convert.ToString(year[0])) + keyVariance > 9 ? Convert.ToInt16(Convert.ToString(year[0])) + keyVariance - 10 : Convert.ToInt16(Convert.ToString(year[0])) + keyVariance];
                var yearChar2 = keyCode[Convert.ToInt16(Convert.ToString(year[1])) + keyVariance > 9 ? Convert.ToInt16(Convert.ToString(year[1])) + keyVariance - 10 : Convert.ToInt16(Convert.ToString(year[1])) + keyVariance];
                var yearChar3 = keyCode[Convert.ToInt16(Convert.ToString(year[2])) + keyVariance > 9 ? Convert.ToInt16(Convert.ToString(year[2])) + keyVariance - 10 : Convert.ToInt16(Convert.ToString(year[2])) + keyVariance];
                var yearChar4 = keyCode[Convert.ToInt16(Convert.ToString(year[3])) + keyVariance > 9 ? Convert.ToInt16(Convert.ToString(year[3])) + keyVariance - 10 : Convert.ToInt16(Convert.ToString(year[3])) + keyVariance];

                var isvarienceExist = "0";
                if (keyVariance > 0)
                {
                    isvarienceExist = "1";
                }

                var finalKeyS1 = dayChar1 + monthChar1 + yearChar1 + keyCode[Convert.ToInt16(Convert.ToString(clientId[0]))];
                var finalKeyS2 = dayChar2 + monthChar2 + yearChar2 + keyCode[Convert.ToInt16(Convert.ToString(clientId[1]))];
                var finalKeyS3 = keyCode[Convert.ToInt16(Convert.ToString(isvarienceExist[0]))] + keyCode[keyVariance] + yearChar3 + keyCode[Convert.ToInt16(Convert.ToString(clientId[2]))];
                var finalKeyS4 = "A" + "Z" + yearChar4 + keyCode[Convert.ToInt16(Convert.ToString(clientId[3]))];

                outPut = finalKeyS1 + "-" + finalKeyS2 + "-" + finalKeyS3 + "-" + finalKeyS4;

            }
            catch (Exception ex)
            {
                outPut = string.Empty;
            }
            return outPut;
        }

        public  string DecryptKey(string key, out string companyId)
        {
            companyId = string.Empty;
            string outPut;
            var keyCode = new[] { "H", "9", "C", "7", "Z", "5", "T", "3", "S", "1", "Q", "2", "D", "4", "B", "6", "W", "8", "X", "P" };
            try
            {
                var isVarianceExist = Array.IndexOf(keyCode, Convert.ToString(key[10]));
                var keyVariance = 0;
                if (Convert.ToInt16(isVarianceExist) > 0)
                {
                    keyVariance = Array.IndexOf(keyCode, Convert.ToString(key[11]));
                }

                int ranVal0 = Array.IndexOf(keyCode, Convert.ToString(key[15]));
                int ranVal1 = Array.IndexOf(keyCode, Convert.ToString(key[16]));

                var dayChar1 = Array.IndexOf(keyCode, Convert.ToString(key[0])) >= keyVariance + ranVal0 ? Array.IndexOf(keyCode, Convert.ToString(key[0])) - keyVariance - ranVal0 : Array.IndexOf(keyCode, Convert.ToString(key[0])) + 10 - keyVariance - ranVal0;
                var dayChar2 = Array.IndexOf(keyCode, Convert.ToString(key[5])) >= keyVariance + ranVal1 ? Array.IndexOf(keyCode, Convert.ToString(key[5])) - keyVariance - ranVal1 : Array.IndexOf(keyCode, Convert.ToString(key[5])) + 10 - keyVariance - ranVal1;
                var monthChar1 = Array.IndexOf(keyCode, Convert.ToString(key[1])) >= keyVariance + ranVal0 ? Array.IndexOf(keyCode, Convert.ToString(key[1])) - keyVariance - ranVal0 : Array.IndexOf(keyCode, Convert.ToString(key[1])) + 10 - keyVariance - ranVal0;
                var monthChar2 = Array.IndexOf(keyCode, Convert.ToString(key[6])) >= keyVariance + ranVal1 ? Array.IndexOf(keyCode, Convert.ToString(key[6])) - keyVariance - ranVal1 : Array.IndexOf(keyCode, Convert.ToString(key[6])) + 10 - keyVariance - ranVal1;
                var yearChar1 = Array.IndexOf(keyCode, Convert.ToString(key[2])) >= keyVariance + ranVal1 ? Array.IndexOf(keyCode, Convert.ToString(key[2])) - keyVariance - ranVal1 : Array.IndexOf(keyCode, Convert.ToString(key[2])) + 10 - keyVariance - ranVal1;
                var yearChar2 = Array.IndexOf(keyCode, Convert.ToString(key[7])) >= keyVariance + ranVal1 ? Array.IndexOf(keyCode, Convert.ToString(key[7])) - keyVariance - ranVal1 : Array.IndexOf(keyCode, Convert.ToString(key[7])) + 10 - keyVariance - ranVal1;
                var yearChar3 = Array.IndexOf(keyCode, Convert.ToString(key[12])) >= keyVariance + ranVal0 ? Array.IndexOf(keyCode, Convert.ToString(key[12])) - keyVariance - ranVal0 : Array.IndexOf(keyCode, Convert.ToString(key[12])) + 10 - keyVariance - ranVal0;
                var yearChar4 = Array.IndexOf(keyCode, Convert.ToString(key[17])) >= keyVariance + ranVal0 ? Array.IndexOf(keyCode, Convert.ToString(key[17])) - keyVariance - ranVal0 : Array.IndexOf(keyCode, Convert.ToString(key[17])) + 10 - keyVariance - ranVal0;


                var c1 = Array.IndexOf(keyCode, Convert.ToString(key[3])) - ranVal0;
                var c2 = Array.IndexOf(keyCode, Convert.ToString(key[8])) - ranVal1;
                var c3 = Array.IndexOf(keyCode, Convert.ToString(key[13])) - ranVal1;
                var c4 = Array.IndexOf(keyCode, Convert.ToString(key[18])) - ranVal0;


                outPut = dayChar1.ToString() + dayChar2.ToString() + "/" + monthChar1.ToString() + monthChar2.ToString() + "/" + yearChar1.ToString() + yearChar2.ToString() + yearChar3.ToString() + yearChar4.ToString();
                var company = c1.ToString() + c2.ToString() + c3.ToString() + c4.ToString();
                companyId = company;

            }
            catch (Exception ex)
            {
               throw new Exception(ex.Message);
            }
            return outPut;
        }

       

      

    }
}
