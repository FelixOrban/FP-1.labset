//Se dau 3 numere. Sa se afiseze in ordine crescatoare

using System;

class Program
{
    static void Main()
    {
        int[] n = new int[3];

        Console.WriteLine("type 3 numbers ");
        for (int i = 0; i < 3; ++i)
        {
            Console.Write($"Number {i + 1}: ");
            n[i] = int.Parse(Console.ReadLine());
        }

        Array.Sort(n);

        Console.WriteLine("Increase order ");
        foreach (int nr in n)
            Console.Write(nr + " ");
    }
}
