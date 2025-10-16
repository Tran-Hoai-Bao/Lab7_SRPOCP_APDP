using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPOCP.Payment
{
    public class PaymentGateway
    {
        private readonly IPaymentProcessor _paymentProcessor;
        public PaymentGateway(IPaymentProcessor paymentProcessor)
        {
            _paymentProcessor = paymentProcessor;
        }
        public void MakePayment(decimal amount)
        {
            Console.WriteLine($"Making payment of {amount:C} through Payment Gateway");
            _paymentProcessor.ProcessPayment(amount);
        }
    }
}