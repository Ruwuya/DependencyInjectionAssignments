namespace PaymentGateway
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            // Using the IPaymentProcessor interface and the Process method to switch between different payment processors
            IPaymentProcessor paymentProcessor;
            string paymentMethod = "CreditCard"; // This can be dynamically set based on user input or configuration
            if (paymentMethod == "CreditCard")
            {
                paymentProcessor = new CreditCardProcessor();
            }
            else if (paymentMethod == "PayPal")
            {
                paymentProcessor = new PayPalProcessor();
            }
            else
            {
                throw new NotSupportedException("Payment method not supported.");
            }
            // Process a payment of $100.00 using the selected payment processor
            decimal amount = 100.00m;
            paymentProcessor.Process(amount);
            // Example of using the CheckoutService
            CheckoutService checkoutService = new CheckoutService();
            checkoutService.Process(amount);
            // Example of using the StripePaymentProcessor method
            paymentProcessor.StripePaymentProcessor(amount);
            // Example of using the PayPalPaymentProcessor method
            paymentProcessor.PayPalPaymentProcessor(amount);

        }
    }

    internal class PayPalProcessor : IPaymentProcessor
    {
        public void Process(decimal amount)
        {
            // Implementation for processing payment using PayPal
            Console.WriteLine($"Processing payment of {amount:C} using PayPal.");
        }
    }

    internal class CreditCardProcessor : IPaymentProcessor
    {
        public void Process(decimal amount)
        {
            // Implementation for processing payment using a credit card
            Console.WriteLine($"Processing payment of {amount:C} using Credit Card.");
        }
    }
}
