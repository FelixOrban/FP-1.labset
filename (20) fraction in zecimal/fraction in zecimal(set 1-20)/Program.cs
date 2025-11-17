/*Afisati fractia m/n in format zecimal, cu perioada intre paranteze (daca e cazul). Exemplu: 13/30 = 0.4(3). (https://github.com/HoreaOros/ROSE2020/blob/master/2611/Program.cs)
O fractie este neperiodica daca numitorul este de forma 2^m*5^n unde m si n sunt mai mari sau egale decat 0
O fractie este periodica simpla daca numitorul nu se divide cu 2 si nici cu 5. 
O fractie este periodica mixta daca se divide cu 2 si/sau 5 SI se mai divide si cu alte numere prime diferite de 2 si 5. 
*/

using System;

class Program
{
    static void Main()
    {
        Console.Write("n  ->  ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine("-      -");

        Console.Write("m  ->  ");
        int m = int.Parse(Console.ReadLine());
        Console.WriteLine();

        int wholenum = n / m;
        int restnum = n % m;
        Console.Write($"{wholenum}.");

        int digit = 0;
        int nextrestnum = 0;

        List<int> Listrestnumbers = new List<int>();
        List<int> Listresultnumbers = new List<int>();
        Listrestnumbers.Add(restnum);//first rest number

        bool periodic = false;

        while (restnum != 0)// until we have rest
        {
            digit = (restnum * 10) / m;
            Listresultnumbers.Add(digit);

            nextrestnum = (restnum * 10) % m;
            if (Listrestnumbers.Contains(nextrestnum))
            {
                periodic = true;
                break;
            }
            else
                Listrestnumbers.Add(nextrestnum);

            restnum = nextrestnum;
        }

        if (!periodic)
        {
            foreach (int i in Listresultnumbers)
                Console.Write(i);
        }
        else
        {
            int startper = Listrestnumbers.IndexOf(nextrestnum); // here it starts the periodic
            for (int i = 0; i < Listresultnumbers.Count; i++)
            {
                if (i == startper)
                    Console.Write("(");

                Console.Write(Listresultnumbers[i]);
            }
            Console.WriteLine(")");
        }
    }
}
