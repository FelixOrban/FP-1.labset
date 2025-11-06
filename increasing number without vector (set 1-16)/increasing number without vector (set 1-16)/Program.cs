//Se dau 5 numere. Sa se afiseze in ordine crescatoare. (nu folositi tablouri)

using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("5 Numbers");
        int a = int.Parse(Console.ReadLine());
        int b = int.Parse(Console.ReadLine());
        int c = int.Parse(Console.ReadLine());
        int d = int.Parse(Console.ReadLine());
        int e = int.Parse(Console.ReadLine());

        for (int i = 0; i < 5; i++)
        {
            int min = Math.Min(a, Math.Min(b, Math.Min(c, Math.Min(d, e))));//smalest number
            Console.Write(min + " ");

            //min -> max
            if (min == a) a = int.MaxValue;
            else if (min == b) b = int.MaxValue;
            else if (min == c) c = int.MaxValue;
            else if (min == d) d = int.MaxValue;
            else if (min == e) e = int.MaxValue;
        }

        Console.WriteLine();
    }
}
