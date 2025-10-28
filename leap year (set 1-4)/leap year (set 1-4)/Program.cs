//Detreminati daca un an y este an bisect

class Program
{
    static void Main(string[] args)
    {
        Console.Write("year : ");
        int y = int.Parse(Console.ReadLine());

        if (y % 4 == 0 && (y % 100 != 0 || y % 400 == 0))
            Console.WriteLine("the year is leap");
        else
            Console.WriteLine("the year is not leap");
    }
}