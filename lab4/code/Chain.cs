namespace Lab4
{
    public enum RequestType
    {
        TYPE_A,
        TYPE_B
    }

    public class Request
    {
        private RequestType type;

        public Request(RequestType type)
        {
            this.type = type;
        }

        public RequestType getType()
        {
            return type;
        }
    }

    public interface Handler
    {
        void handleRequest(Request request);
        void setNextHandler(Handler nextHandler);
    }

    public class ConcreteHandlerA : Handler
    {
        private Handler? nextHandler;

        public void setNextHandler(Handler nextHandler)
        {
            this.nextHandler = nextHandler;
        }

        public void handleRequest(Request request)
        {
            if (request.getType() == RequestType.TYPE_A)
            {
                System.Console.WriteLine("Обработчик A обработал запрос.");
            }
            else if (nextHandler != null)
            {
                nextHandler.handleRequest(request);
            }
        }
    }

    public class ConcreteHandlerB : Handler
    {
        private Handler? nextHandler;

        public void setNextHandler(Handler nextHandler)
        {
            this.nextHandler = nextHandler;
        }

        public void handleRequest(Request request)
        {
            if (request.getType() == RequestType.TYPE_B)
            {
                System.Console.WriteLine("Обработчик B обработал запрос.");
            }
            else if (nextHandler != null)
            {
                nextHandler.handleRequest(request);
            }
        }
    }
}