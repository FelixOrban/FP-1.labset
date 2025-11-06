//Determinati cate numere integi divizibile cu n se afla in intervalul [a, b]
using System;
class Program
{
    static void Main(string[] args)
    {
        Console.Write("n :");
        int n = int.Parse(Console.ReadLine());
        if (n == 0)
        {
            Console.WriteLine("n must not be 0");
            return;
        }

        Console.Write("a :");
        int a = int.Parse(Console.ReadLine());
        Console.Write("b :");
        int b = int.Parse(Console.ReadLine());
        if (a > b)
        {
            Console.WriteLine("a must be <= b.");
            return;
        }

        int count = 0;
        for (int i = a; i <= b; i++)
        {
            if (n % i == 0)
                count++;
        }
        Console.WriteLine($"{count} numbers divide the {n} number at {a} -> {b} interval");
    }
}