using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmailSender
{
    public interface IEmailSender
    {
        void SendEmail(string email, string subject, string body);

        public void SmtpEmailSender(string email, string subject, string body)
        {
            // Implementation for sending email using SMTP
            Console.WriteLine($"Sending email via SMTP to {email} with subject '{subject}' and body '{body}'");
        }

        public void ConsoleEmailSender(string email, string subject, string body)
        {
            // Implementation for sending email via console output
            Console.WriteLine($"Sending email via Console to {email} with subject '{subject}' and body '{body}'");
        }
    }
}
