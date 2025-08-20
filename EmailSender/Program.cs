namespace EmailSender
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Create an instance of IEmailSender
            IEmailSender emailSender = new NotificationService();
            // Send an email using the SMTP method
            emailSender.SmtpEmailSender("Herro", "Test Subject", "This is a test email body.");
        }
    }
}
