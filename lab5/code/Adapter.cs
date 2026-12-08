using System;

namespace Lab5
{
    public class ExternalLogger
    {
        public void logMessage(string message)
        {
            Console.WriteLine("Внешний лог: " + message);
        }
    }

    public interface Logger
    {
        void log(string message);
    }

    public class LoggerAdapter : Logger
    {
        private ExternalLogger logger;

        public LoggerAdapter(ExternalLogger logger)
        {
            this.logger = logger;
        }

        public void log(string message)
        {
            logger.logMessage(message);
        }
    }
}