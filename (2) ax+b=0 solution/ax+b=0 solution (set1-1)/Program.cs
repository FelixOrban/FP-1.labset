//Rezolvati ecuatia de gradul 1 cu o necunoscuta: ax + b = 0, unde a si b sunt date de doublerare. 

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("ax + b = 0 ");

        Console.Write("a : ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("b : ");
        double b = Convert.ToDouble(Console.ReadLine());

        if (a == 0 && b == 0)
            Console.WriteLine("infinit solution");
        else if (a == 0 && b != 0)
            Console.WriteLine("no solution");
        else
        {
            double x = -b / a;
            Console.WriteLine($"x = {x}");
        }
    }
}