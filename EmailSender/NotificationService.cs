using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmailSender
{
    public class NotificationService : IEmailSender, ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine("Made imaginary txt file in bin");
        }

        public void SendEmail(string email, string subject, string body)
        {
            Console.WriteLine("Email was send");
        }
    }
}
