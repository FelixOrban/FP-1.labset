//Ghiciti un numar intre 1 si 1024 prin intrebari de forma "numarul este mai mare sau egal decat x?". 

namespace random1to1024;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Think about a number between 1 to 1024 :)\n");
        Console.WriteLine("When you have your number, press ENTER to continue...");
        Console.ReadLine();

        int min = 1;
        int max = 1024;

        while (min <= max) //binary search
        {
            int mid = (min + max) / 2;

            Console.Write($"Your number is {mid}? (yes/no) -> ");
            string response = Console.ReadLine().Trim().ToLower();

            if (response == "yes")
            {
                Console.WriteLine($"\n I found your number ;)");
                return;
            }
            else if (response == "no")
            {
                Console.Write($"Is it higher or lower your number? (higher/lower) -> ");
                string response2 = Console.ReadLine().Trim().ToLower();

                if (response2 == "higher")
                    min = mid + 1;
                else if (response2 == "lower")
                    max = mid - 1;
                else
                    Console.WriteLine("\nPlease respond with 'higher', or 'lower'.");
            }
            else
                Console.WriteLine("\nPlease respond with 'yes', or 'no'.");

            Console.WriteLine();
        }
    }
}