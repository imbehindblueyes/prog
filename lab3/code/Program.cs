using System;

namespace Lab3
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Singleton");

            Singleton a = Singleton.getInstance();
            Singleton b = Singleton.getInstance();

            Console.WriteLine(a == b);
            a.someMethod();

            Console.WriteLine();
            Console.WriteLine("Factory Method");

            LoggerFactory factory = new ConsoleLoggerFactory();
            factory.logMessage("Привет!");

            factory = new FileLoggerFactory();
            factory.logMessage("Привет!");

            Console.WriteLine();
            Console.WriteLine("Abstract Factory");

            Application app = new Application(new WindowsFactory());
            app.paint();

            app = new Application(new MacFactory());
            app.paint();

            Console.WriteLine();
            Console.WriteLine("Builder");

            PizzaBuilder builder = new HawaiianPizzaBuilder();
            PizzaDirector director = new PizzaDirector(builder);

            director.constructPizza();

            Pizza pizza = builder.getResult();
            Console.WriteLine(pizza);
        }
    }
}