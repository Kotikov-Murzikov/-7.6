
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        double h = 0;
        for (int i = 1; i <= n; i++)
        {
            Console.Write($"Введите soprotivlenie {i}: ");
            h += double.Parse(Console.ReadLine());
        }

        Console.WriteLine($"{h}");
    }
}