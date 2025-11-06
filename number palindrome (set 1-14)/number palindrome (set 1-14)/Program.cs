//Determianti daca un numar n este palindrom. (un numar este palindrom daca citit invers obtinem un numar egal cu el, de ex. 121 sau 12321.

using System;

class Program
{
    static void Main()
    {
        Console.Write("n : ");
        int n = int.Parse(Console.ReadLine());

        int temp = n;
        int reverse = 0;
        while (n > 0)
        {
            reverse = reverse * 10 + (n%10);
            n /= 10;
        }
        if (temp == reverse)
            Console.WriteLine($"{temp} is palindrome");
        else
            Console.WriteLine($"{temp} is not palindrome");
    }
}