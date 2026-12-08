using System;

namespace Lab3
{
    public interface Logger
    {
        void log(string message);
    }

    public class FileLogger : Logger
    {
        public void log(string message)
        {
            Console.WriteLine("Запись в файл: " + message);
        }
    }

    public class ConsoleLogger : Logger
    {
        public void log(string message)
        {
            Console.WriteLine("Запись в консоль: " + message);
        }
    }

    public abstract class LoggerFactory
    {
        public abstract Logger createLogger();

        public void logMessage(string message)
        {
            Logger logger = createLogger();
            logger.log(message);
        }
    }

    public class FileLoggerFactory : LoggerFactory
    {
        public override Logger createLogger()
        {
            return new FileLogger();
        }
    }

    public class ConsoleLoggerFactory : LoggerFactory
    {
        public override Logger createLogger()
        {
            return new ConsoleLogger();
        }
    }
}