//Afisati in ordine inversa cifrele unui numar n.

class Program
{
    static void Main(string[] args)
    {
        Console.Write("n : ");
        int n = int.Parse(Console.ReadLine());

        int invers = 0;
        while (n > 0)
        {
            invers = invers * 10 + n % 10;
            n /= 10;
        }
        Console.WriteLine($"{invers}");
    }
}   