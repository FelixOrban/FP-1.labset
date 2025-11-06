//Determinati daca un numar e format doar cu 2 cifre care se pot repeta. De ex. 23222 sau 9009000 sunt astfel de numere, pe cand 593 si 4022 nu sunt. 

using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Number : ");
        string n = Console.ReadLine();

        if (twodifferentnum(n))
            Console.WriteLine($"{n} is made up by 2 type of numbers");
        else
            Console.WriteLine($"{n} is not made up by 2 type of numbers");
    }

    static bool twodifferentnum(string num)
    {

        if (!num.All(char.IsDigit))//check if every caracter is a digit
            return false;

        return num.Distinct().Count() == 2;//numbers without duplicates and only 2 types of numbers
    }
}