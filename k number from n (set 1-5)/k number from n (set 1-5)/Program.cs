//Extrageti si afisati a k-a cifra de la sfarsitul unui numar. Cifrele se numara de la dreapta la stanga

class Program
{
    static void Main(string[] args)
    {
        Console.Write("n = ");
        long n = long.Parse(Console.ReadLine());
        Console.Write("k = ");
        int k = int.Parse(Console.ReadLine());

        int digits = Math.Abs(n).ToString().Length;
        if (k > digits)
            Console.WriteLine($"the number {n} has less than {k} digits");
        else if (k > 0)
        {
            for (int i = 1; i < k; i++)
            {
                n /= 10;
            }
            Console.WriteLine($"the {k} digit from the end is: {Math.Abs(n % 10)}");
        }
        else
            Console.WriteLine($"the 'k' number must be positiv");
    }
}