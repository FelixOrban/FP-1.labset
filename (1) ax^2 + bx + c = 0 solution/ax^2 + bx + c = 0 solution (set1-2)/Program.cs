//Rezolvati ecuatia de gradul 2 cu o necunoscuta: ax^2 + bx + c = 0, unde a, b si c sunt date de intrare. Tratati toate cazurile posibile. 

using System;
using System.Globalization;

class Program
{
    static void Main()
    {
        Console.WriteLine("Solve ax^2 + bx + c = 0");

        Console.Write("a : ");
        double a = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        Console.Write("b : ");
        double b = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
        Console.Write("c : ");
        double c = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        if (a == 0)
        {
            if (b == 0)
            {
                if (c == 0)
                    Console.WriteLine("Infinite solutions (0 = 0).");
                else
                    Console.WriteLine("No solution.");
            }
            else
            {
                double x = -c / b;
                Console.WriteLine($"x = {x}");
            }
            return;
        }

        double delta = b * b - 4 * a * c;

        if (delta > 0)
        {
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
            Console.WriteLine($"x1 = {x1}, x2 = {x2}");
        }
        else if (delta == 0)
        {
            double x = -b / (2 * a);
            Console.WriteLine($"x1 = {x} , x2 = {x}");
        }
        else
            Console.WriteLine("no solution");
    }


}