namespace Lab3
{
    public class Pizza
    {
        private string dough = "";
        private string sauce = "";
        private string topping = "";

        public void setDough(string dough)
        {
            this.dough = dough;
        }

        public void setSauce(string sauce)
        {
            this.sauce = sauce;
        }

        public void setTopping(string topping)
        {
            this.topping = topping;
        }

        public override string ToString()
        {
            return "Пицца: тесто - " + dough +
                ", соус - " + sauce +
                ", начинка - " + topping;
        }
    }

    public interface PizzaBuilder
    {
        void buildDough();
        void buildSauce();
        void buildTopping();
        Pizza getResult();
    }

    public class HawaiianPizzaBuilder : PizzaBuilder
    {
        private Pizza pizza;

        public HawaiianPizzaBuilder()
        {
            pizza = new Pizza();
        }

        public void buildDough()
        {
            pizza.setDough("хрустящее");
        }

        public void buildSauce()
        {
            pizza.setSauce("мягкий");
        }

        public void buildTopping()
        {
            pizza.setTopping("ветчина и ананас");
        }

        public Pizza getResult()
        {
            return pizza;
        }
    }

    public class PizzaDirector
    {
        private PizzaBuilder builder;

        public PizzaDirector(PizzaBuilder builder)
        {
            this.builder = builder;
        }

        public void constructPizza()
        {
            builder.buildDough();
            builder.buildSauce();
            builder.buildTopping();
        }
    }
}