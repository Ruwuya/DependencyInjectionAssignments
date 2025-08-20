using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentGateway
{
    public interface IPaymentProcessor
    {
        void Process(decimal amount);

        public void StripePaymentProcessor(decimal amount)
        {
            // Implementation for processing payment using Stripe
            Console.WriteLine($"Processing payment of {amount:C} using Stripe.");
        }
        public void PayPalPaymentProcessor(decimal amount)
        {
            // Implementation for processing payment using PayPal
            Console.WriteLine($"Processing payment of {amount:C} using PayPal.");
        }
    }
}
