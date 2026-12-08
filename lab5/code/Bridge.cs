using System;

namespace Lab5
{
    public interface Device
    {
        void print(string data);
    }

    public class Monitor : Device
    {
        public void print(string data)
        {
            Console.WriteLine("На мониторе: " + data);
        }
    }

    public class Printer : Device
    {
        public void print(string data)
        {
            Console.WriteLine("На принтере: " + data);
        }
    }

    public abstract class Output
    {
        protected Device device;

        public Output(Device device)
        {
            this.device = device;
        }

        public abstract void render(string data);
    }

    public class TextOutput : Output
    {
        public TextOutput(Device device) : base(device)
        {
        }

        public override void render(string data)
        {
            device.print("Текст: " + data);
        }
    }

    public class ImageOutput : Output
    {
        public ImageOutput(Device device) : base(device)
        {
        }

        public override void render(string data)
        {
            device.print("Изображение: " + data);
        }
    }
}