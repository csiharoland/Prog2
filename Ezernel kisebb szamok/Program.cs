using System;
using System.Linq;

// Ezernél kisebb pozitív egész számok (PE #1)
// Az 1000-nél kisebb, 3-nak vagy 5-nek többszörösei számok összege.
public static class Program
{
    public static void Main()
    {
        // Alap megoldás: ciklussal
        int sum = 0;
        for (int i = 1; i < 1000; i++)
        {
            if (i % 3 == 0 || i % 5 == 0)
                sum += i;
        }
        Console.WriteLine($"Ciklussal: {sum}");

        // Haladóknak: LINQ-val
        // Enumerable.Range(start, count) -> 1, 2, ..., 999
        int sumLinq = Enumerable.Range(1, 999)
            .Where(x => x % 3 == 0 || x % 5 == 0)
            .Sum();
        Console.WriteLine($"LINQ-val:  {sumLinq}");
    }
}
