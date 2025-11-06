//Determianti cati ani bisecti sunt intre anii y1 si y2

using System;

class Program
{
    static void Main()
    {
        Console.Write("year 1 :");
        int y1 = int.Parse(Console.ReadLine());
        Console.Write("year 2:");
        int y2 = int.Parse(Console.ReadLine());


        int count=0;
        for(int i=y1; i<=y2; i++)
        {
            if(i% 4 == 0 && (i % 100 != 0 || i % 400 == 0))
                count++;
        }

        Console.WriteLine($"{count} leap years is between {y1} and {y2}");
    }
}