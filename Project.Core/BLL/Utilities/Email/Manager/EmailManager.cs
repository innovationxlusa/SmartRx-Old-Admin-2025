using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Runtime.Remoting.Messaging;
using Ionic.Zip;
using Project.Core.BLL.Common.Manager;
using Project.Core.BLL.Utilities.Email.Interfaces;
using Project.Core.Models.Common;
using Project.Core.Models.Utilities.Email;
using SmtpClient = System.Net.Mail.SmtpClient;
using BitMiracle.Docotic.Pdf;

namespace Project.Core.BLL.Utilities.Email.Manager
{
   public class EmailManager : IEmailManager
    {
        #region Public Method

       public bool SendEmail(string companyId, string receiverEmail, string subject, string body, SmtpServerType senderEmailType, string attachmentFilePath = "", string attachmentFilePath2 = "", bool encryptionRequired = false, string pass = null)
        {

            if(string.IsNullOrEmpty(receiverEmail))
            {
                return false;
            }

            try
            {
                var smtpServer = new SmtpManager().Get(companyId, senderEmailType);

                if (smtpServer == null) { return false; }

                var smtpClient = new SmtpClient(smtpServer.Server);
                smtpClient.Port = smtpServer.Port;
                if (!smtpServer.UseDefaultCredentials)
                {
                    smtpServer.UseDefaultCredentials = false;

                    if (!string.IsNullOrEmpty(smtpServer.UserName) && !string.IsNullOrEmpty(smtpServer.Password))
                    {
                        smtpClient.Credentials = new NetworkCredential(smtpServer.UserName, smtpServer.Password);
                    } 
                }
                else
                {
                    smtpServer.UseDefaultCredentials = true;
                }
                smtpClient.EnableSsl = smtpServer.EnableSsl;
               
               

                var mail = new MailMessage();
                
                if (!string.IsNullOrEmpty(smtpServer.SenderName))
                {
                    mail.From = new MailAddress(smtpServer.SenderMail, smtpServer.SenderName);
                }
                else
                {
                    mail.From = new MailAddress(smtpServer.SenderMail);
                }
                mail.To.Add(receiverEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;
                mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

                if (!string.IsNullOrEmpty(attachmentFilePath))
                {
                    if (encryptionRequired)
                    {
                        var protectedFilePath = SetPasswordToFile(attachmentFilePath, pass);
                        mail.Attachments.Add(new Attachment(protectedFilePath));
                    }
                    else
                    {
                        mail.Attachments.Add(new Attachment(attachmentFilePath));
                    }
                }
                if (!string.IsNullOrEmpty(attachmentFilePath2))
                {
                    if (encryptionRequired)
                    {
                        var protectedFilePath = SetPasswordToFile(attachmentFilePath2, pass);
                        mail.Attachments.Add(new Attachment(protectedFilePath));
                    }
                    else
                    {
                        mail.Attachments.Add(new Attachment(attachmentFilePath2));
                    }
                }
                var caller = new AsyncMethodCaller(SendMailInSeperateThread);
                var callbackHandler = new AsyncCallback(AsyncCallback);
                caller.BeginInvoke(mail, smtpClient, callbackHandler, null);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            
        }

        public bool SendEmail(string senderEmail, string receiverEmail, string subject, string body, Smtp smtpServer, string attachmentFilePath = "", bool encryptionRequired = false, string pass = null)
        {
            try
            {
                if(string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(receiverEmail) || smtpServer == null) return false;

                var smtpClient = new SmtpClient(smtpServer.Server);
                smtpClient.Port = smtpServer.Port;
                if (!smtpServer.UseDefaultCredentials)
                {
                    smtpServer.UseDefaultCredentials = false;

                    if (!string.IsNullOrEmpty(smtpServer.UserName) && !string.IsNullOrEmpty(smtpServer.Password))
                    {
                        smtpClient.Credentials = new NetworkCredential(smtpServer.UserName, smtpServer.Password);
                    }
                }
                else
                {
                    smtpServer.UseDefaultCredentials = true;
                }
                smtpClient.EnableSsl = smtpServer.EnableSsl;

                var mail = new MailMessage();
                mail.From = new MailAddress(senderEmail);
                mail.To.Add(receiverEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;
                mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnFailure;

                if (!string.IsNullOrEmpty(attachmentFilePath))
                {
                    if (encryptionRequired)
                    {
                        var protectedFilePath = SetPasswordToFile(attachmentFilePath, pass);
                        mail.Attachments.Add(new Attachment(protectedFilePath));
                    }
                    else
                    {
                        mail.Attachments.Add(new Attachment(attachmentFilePath));
                    }
                }
                var caller = new AsyncMethodCaller(SendMailInSeperateThread);
                var callbackHandler = new AsyncCallback(AsyncCallback);
                caller.BeginInvoke(mail, smtpClient, callbackHandler, null);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool SendEmail(IEnumerable<MailMessage> messages, SmtpClient smpClient)
        {
            try
            {
                foreach (var message in messages)
                {
                    Send(message, smpClient);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
           
        }


        #endregion

        #region Private Method

        private delegate void AsyncMethodCaller(MailMessage message, SmtpClient smtpClient);

        private void SendMailInSeperateThread(MailMessage message, SmtpClient smtpClient)
        {
            try
            {
                var client = new SmtpClient();
                client.Host = smtpClient.Host;
                client.Port = smtpClient.Port;
                client.Credentials = smtpClient.Credentials;
                client.EnableSsl = smtpClient.EnableSsl;
                client.Send(message);
                client.Dispose();
                message.Dispose();
            }
            catch (Exception e)
            {
                var error = e.Message;
            }
        }

        private void AsyncCallback(IAsyncResult ar)
        {
            try
            {
                var result = (AsyncResult)ar;
                var caller = (AsyncMethodCaller)result.AsyncDelegate;
                caller.EndInvoke(ar);
            }
            catch (Exception e)
            {
                var error = e.Message;
            }
        }

        private string SetPasswordToFile(string filePath, string password)
        {
            var applicationDirectory = AppDomain.CurrentDomain.BaseDirectory;
            const string tempFileDirectory = "SystemTempFiles";
            var pathString = Path.Combine(applicationDirectory, tempFileDirectory);
            if (!File.Exists(pathString))
            {
                Directory.CreateDirectory(pathString);
            }
            var fileExtension = Path.GetExtension(filePath);
            var fileName = Path.GetFileNameWithoutExtension(filePath);
            var protectedFileName = fileName + "Protected" + fileExtension;
            var protectedFilePath = Path.Combine(pathString, protectedFileName);
            if (!string.IsNullOrEmpty(fileExtension))
            {
                if (fileExtension.ToLower() == ".pdf")
                {
                    using (var pdfDocument = new PdfDocument(filePath))
                    {
                        pdfDocument.OwnerPassword = "Polaris@HRMS";
                        pdfDocument.UserPassword = password;
                        pdfDocument.Encryption = PdfEncryptionAlgorithm.Aes128Bit;
                        pdfDocument.Permissions.CopyContents = false;
                        pdfDocument.Permissions.ExtractContents = false;
                        pdfDocument.Permissions.ModifyContents = false;
                        pdfDocument.Save(protectedFilePath);
                    }
                }
                else
                {
                    var protectedZipFileName = fileName + ".Zip";
                    protectedFilePath = Path.Combine(pathString, protectedZipFileName);
                    using (var zip = new ZipFile())
                    {
                        zip.Password = password;
                        zip.AddFile(filePath);
                        zip.Save(protectedFilePath);
                    }
                }
            }
            return protectedFilePath;
        }

        private void Send(MailMessage message, SmtpClient smtpClient)
        {
            var caller = new AsyncMethodCaller(SendMailInSeperateThread);
            var callbackHandler = new AsyncCallback(AsyncCallback);
            caller.BeginInvoke(message, smtpClient, callbackHandler, null);
        }

        #endregion

    }
}
