using System;
using System.Linq;
using static System.Console;

// Egész szám megfordítása
// Pozitív egész szám -> a megfordítottja, szintén egész számként.
// Példa: 1977 -> 7791; 12568 -> 86521
public static class Program
{
    // 1. megoldás: matematikailag (sztring nélkül)
    // Az utolsó számjegyet (n % 10) mindig "hozzáfűzzük" az eredményhez,
    // majd levágjuk az eredeti számról (n / 10).
    static int Fordit(int n)
    {
        int result = 0;
        while (n > 0)
        {
            result = result * 10 + n % 10;
            n /= 10;
        }
        return result;
    }

    // 2. megoldás (szorgalmi): sztringként megfordítva, LINQ-val
    static int Fordit2(int n) =>
        int.Parse(string.Concat(n.ToString().Reverse()));

    public static void Main()
    {
        int[] tesztek = { 1977, 12568 };

        foreach (int n in tesztek)
        {
            WriteLine($"{n} -> {Fordit(n)} (matek), {Fordit2(n)} (sztring)");
        }
    }
}
