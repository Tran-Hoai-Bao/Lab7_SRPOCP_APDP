using SRPOCP.Log;
using SRPOCP.Payment;
using SRPOCP.Shape;

namespace SRPOCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IShape shape = new Circle(5);
            Console.WriteLine($"Area of Circle with radius {5} is {shape.Area()}");
            IShape Square = new Square(4);
            Console.WriteLine($"Area of Square with side {4} is {shape.Area()}");
            Console.WriteLine($"Area of Triangle with base {3} and height {6} is {shape.Area()}");
            Console.WriteLine("-----------");

            ILogger filelogger = new Log.FileLogger();
            Logger logger = new Logger(filelogger);
            logger.Log("This is a log message to file.");
            ILogger databaselogger = new Log.DatabaseLogger();
            Logger dbLogger = new Logger(databaselogger);
            dbLogger.Log("This is a log message to database.");
            Console.WriteLine("Logging completed.");
            Console.WriteLine(

                "Check log.txt for file log and console for database log."
            );
            Console.ReadLine();
            // Payment processing
            PayPalPayment paypayPayment = new PayPalPayment();
            MomoPayment momoPayment = new MomoPayment();
            PaymentGateway paymentGateway1 = new PaymentGateway(paypayPayment);
            paymentGateway1.MakePayment(100.00m);
            PaymentGateway paymentGateway2 = new PaymentGateway(momoPayment);
            paymentGateway2.MakePayment(200.00m);
            Console.WriteLine("-------------------");

        }
    }
}