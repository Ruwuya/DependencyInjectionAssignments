using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentGateway
{
    public class CheckoutService : IPaymentProcessor
    {
        public void Process(decimal amount)
        {
            // Implementation for processing payment
            Console.WriteLine($"Processing payment of {amount:C} in CheckoutService.");
            // Here you can call the specific payment processor methods
            StripePaymentProcessor(amount);
            PayPalPaymentProcessor(amount);
        }
        public void StripePaymentProcessor(decimal amount)
        {
            // Implementation for processing payment using Stripe
            Console.WriteLine($"Processing payment of {amount:C} using Stripe in CheckoutService.");
        }
        public void PayPalPaymentProcessor(decimal amount)
        {
            // Implementation for processing payment using PayPal
            Console.WriteLine($"Processing payment of {amount:C} using PayPal in CheckoutService.");
        }
    }
}
