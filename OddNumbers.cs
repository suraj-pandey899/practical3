using System;
using System.Collections.Generic;

class OddNumbers
{
    static void Main()
    {
        List<int> odds = new List<int>();

        for (int i = 1; i <= 100; i++)
        {
            if (i % 2 != 0)
                odds.Add(i);
        }

        Console.WriteLine("Odd Numbers:");
        foreach (var n in odds)
            Console.Write(n + " ");

        Console.WriteLine("\nMin: " + odds[0]);
        Console.WriteLine("Max: " + odds[odds.Count - 1]);
        Console.WriteLine("Sum: " + Sum(odds));
    }

    static int Sum(List<int> list)
    {
        int s = 0;
        foreach (var n in list)
            s += n;
        return s;
    }
}
