//Test de primalitate: determinati daca un numar n este prim.

class Program
{
    static void Main(string[] args)
    {
        Console.Write("n = ");
        int n = int.Parse(Console.ReadLine());
        int temp = 1;

        if (n < 2)
            Console.WriteLine($"{n} is not prime");
        else
        {
            for (int i = 2; i <= Math.Sqrt(n); ++i)
            {
                if (n % i == 0)
                {
                    Console.WriteLine($"{n} is not prime");
                    return;
                }
            }
        }
        Console.WriteLine($"{n} is prime");
    }
}