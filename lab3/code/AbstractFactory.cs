using System;

namespace Lab3
{
    public interface Button
    {
        void paint();
    }

    public interface Checkbox
    {
        void paint();
    }

    public class WindowsButton : Button
    {
        public void paint()
        {
            Console.WriteLine("Кнопка Windows.");
        }
    }

    public class MacButton : Button
    {
        public void paint()
        {
            Console.WriteLine("Кнопка Mac.");
        }
    }

    public class WindowsCheckbox : Checkbox
    {
        public void paint()
        {
            Console.WriteLine("Флажок Windows.");
        }
    }

    public class MacCheckbox : Checkbox
    {
        public void paint()
        {
            Console.WriteLine("Флажок Mac.");
        }
    }

    public interface GUIFactory
    {
        Button createButton();
        Checkbox createCheckbox();
    }

    public class WindowsFactory : GUIFactory
    {
        public Button createButton()
        {
            return new WindowsButton();
        }

        public Checkbox createCheckbox()
        {
            return new WindowsCheckbox();
        }
    }

    public class MacFactory : GUIFactory
    {
        public Button createButton()
        {
            return new MacButton();
        }

        public Checkbox createCheckbox()
        {
            return new MacCheckbox();
        }
    }

    public class Application
    {
        private Button button;
        private Checkbox checkbox;

        public Application(GUIFactory factory)
        {
            button = factory.createButton();
            checkbox = factory.createCheckbox();
        }

        public void paint()
        {
            button.paint();
            checkbox.paint();
        }
    }
}