//Afisati toti divizorii numarului n

using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("n = ");
        int n = int.Parse(Console.ReadLine());

        if (n > 0)
            for (int i = 1; i <= n; ++i)
            {
                if (n % i == 0)
                    Console.Write($"{i} ");
            }
        else
            for (int i = 1; i <= Math.Abs(n); ++i)
            {
                if (Math.Abs(n) % i == 0)
                    Console.Write($"{i} {-i} ");
            }

    }

}