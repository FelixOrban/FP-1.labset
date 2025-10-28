//Determinati daca n se divide cu k, unde n si k sunt date de intrare. 

class Program
{
    static void Main(string[] args)
    {
        Console.Write("n :");
        int n = int.Parse(Console.ReadLine());
        Console.Write("k :");
        int k = int.Parse(Console.ReadLine());

        if (k == 0)
            Console.WriteLine("Cant divide by 0");
        else if (n % k == 0)
            Console.WriteLine($"{k} divides {n}");
        else
            Console.WriteLine($"{k} does not divide {n}");

    }
}