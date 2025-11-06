//Determianti cel mai mare divizor comun si cel mai mic multiplu comun a doua numere. Folositi algoritmul lui Euclid

class Program
    {
    static void Main(string[] args)
    {
        Console.Write("a : ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("b : ");
        int b = int.Parse(Console.ReadLine());

        int gcd = GCD(a, b);
        int lcm = LCM(a, b, gcd);
        Console.WriteLine($"biggest common divisor : {gcd}");
        Console.WriteLine($"least comon multiple : {lcm}");
    }
    static int GCD(int a, int b)//greatest common divisor euchlid
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }
    static int LCM(int a, int b, int gcd)//least common multiple 
    {
        return (a * b) / gcd;
    }
}