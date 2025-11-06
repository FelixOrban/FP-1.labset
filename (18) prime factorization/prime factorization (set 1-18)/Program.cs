//Afisati descompunerea in factori primi ai unui numar n.  De ex. pentru n = 1176 afisati 2^3 x 3^1 x 7^2.

using System;

class Program
{
    static void Main()
    {
        Console.Write("n : ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine("Prime factorization");
        primefactor(n);
    }
    static void primefactor(int n)
    {
        for (int i = 2; i <= n; i++)
        {
            int temp = 0;
            while (n % i == 0)
            {
                n /= i;
                temp++;
            }
            if (temp > 0)
            {
                Console.Write($"{i}^{temp} ");
                if (n > 1)
                    Console.Write("x ");
            }
        }
        Console.WriteLine();
    }
}