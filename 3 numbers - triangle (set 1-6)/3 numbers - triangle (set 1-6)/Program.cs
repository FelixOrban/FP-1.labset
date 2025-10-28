//Detreminati daca trei numere pozitive a, b si c pot fi lungimile laturilor unui triunghi.

class Program
{
    static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value))
            {
                if (value > 0)
                    return value;
                else
                    Console.WriteLine("number must be positive!");
            }
        }
    }

    static void Main()
    {
        int a = ReadPositiveInt("a = ");
        int b = ReadPositiveInt("b = ");
        int c = ReadPositiveInt("c = ");

        if (a + b > c && a + c > b && b + c > a)
            Console.WriteLine("The 3 numbers can form a triangle");
        else
            Console.WriteLine("The 3 numbers cant form a triangle");
    }
}