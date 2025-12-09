using System;
using System.Net;
using System.Net.Mail;

namespace eShopping_Web.Services
{
    public class EmailService
    {
        public static bool SendMail(string toEmail, string subject, string htmlBody)
        {
            try
            {
                string fromEmail = "lenhtuan.2005@gmail.com";
                string appPassword = "risllnolokjvoohg"; // mật khẩu ứng dụng

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromEmail, "eShopping");
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = htmlBody;
                mail.IsBodyHtml = true;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(fromEmail, appPassword);
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                smtp.Send(mail);

                return true;  // gửi thành công
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("EMAIL ERROR: " + ex.Message);
                return false; // gửi thất bại
            }
        }

    }
}
