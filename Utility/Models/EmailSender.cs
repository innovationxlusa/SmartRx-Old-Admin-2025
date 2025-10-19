using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Utility.Models
{
    public class EmailSender
    {
        private delegate void AsyncEmailSender(MailMessage message, SmtpClient smtp);

        public void SendEmails(IEnumerable<MailMessage> messages, SmtpClient smtp)
        {
            foreach (var message in messages)
            {
                Send(message, smtp);
            }
            smtp.Dispose();
        }

        private void Send(MailMessage message, SmtpClient smtp)
        {
            var caller = new AsyncEmailSender(SendEmailAsync);
            var callBackHandler = new AsyncCallback(AsyncCallBack);
            caller.BeginInvoke(message, smtp, callBackHandler, null);
        }

        private void SendEmailAsync(MailMessage message, SmtpClient smtp)
        {
            try
            {
                smtp.Send(message);
            }
            catch (Exception ex)
            {
            }
        }

        private void AsyncCallBack(IAsyncResult result)
        {
            try
            {
            }
            catch (Exception ex)
            {

            }
        }
    }
}
