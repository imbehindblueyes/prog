using System;

namespace Lab5
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Прокси");

            Database user = new DatabaseProxy(false);
            Database admin = new DatabaseProxy(true);

            user.query("SELECT * FROM users");
            admin.query("SELECT * FROM users");

            Console.WriteLine();
            Console.WriteLine("Адаптер");

            ExternalLogger externalLogger = new ExternalLogger();
            Logger logger = new LoggerAdapter(externalLogger);

            logger.log("Привет!");

            Console.WriteLine();
            Console.WriteLine("Мост");

            Device monitor = new Monitor();
            Device printer = new Printer();

            Output textOnMonitor = new TextOutput(monitor);
            Output textOnPrinter = new TextOutput(printer);
            Output imageOnMonitor = new ImageOutput(monitor);

            textOnMonitor.render("Привет!");
            textOnPrinter.render("Привет!");
            imageOnMonitor.render("101010");
        }
    }
}