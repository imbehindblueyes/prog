using System;

namespace Lab2
{
    internal class Program
    {
        static void Main()
        {
            Archer character = new Archer(1, "Лучник", 0, 0, 100f);

            Console.WriteLine(
                $"{character.getId()}. {character.getName()}: " +
                $"координаты ({character.getX()}, {character.getY()}), " +
                $"здоровье {character.getHp()}, жив: {character.isAlive()}");
        }
    }
}