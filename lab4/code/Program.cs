using System;

namespace Lab4
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Стратегия");

            int[] a = { 5, 3, 8, 4, 2 };
            int[] b = { 5, 3, 8, 4, 2 };

            Sorter sorter = new Sorter(new BubbleSortStrategy());
            sorter.sortArray(a);

            Console.WriteLine("Пузырьком: " + string.Join(" ", a));

            sorter.setStrategy(new SelectionSortStrategy());
            sorter.sortArray(b);

            Console.WriteLine("Выбором: " + string.Join(" ", b));

            Console.WriteLine();
            Console.WriteLine("Цепочка обязанностей");

            Handler handlerA = new ConcreteHandlerA();
            Handler handlerB = new ConcreteHandlerB();

            handlerA.setNextHandler(handlerB);

            handlerA.handleRequest(new Request(RequestType.TYPE_A));
            handlerA.handleRequest(new Request(RequestType.TYPE_B));

            Console.WriteLine();
            Console.WriteLine("Итератор");

            int[] numbers = { 10, 20, 30 };
            Iterator iterator = new ArrayIterator(numbers);

            while (iterator.hasNext())
            {
                Console.WriteLine(iterator.next());
            }
        }
    }
}