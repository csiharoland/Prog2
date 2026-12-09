using System;
using static System.Console;

// "42".ToInt()
// Kiterjesztő metódus (extension method): a string típushoz
// "hozzáadunk" egy ToInt() metódust, így s.ToInt() is lefordul.
public static class StringExtensions
{
    // A "this string s" miatt hívható úgy, mintha a string saját metódusa lenne
    public static int ToInt(this string s)
    {
        return int.Parse(s);
    }
}

public static class Program
{
    public static void Main()
    {
        string s = "42";
        int i = s.ToInt();

        WriteLine(s);   // "42" (string)
        WriteLine(i);   // 42 (int)

        // Közvetlenül literálon is működik:
        WriteLine("42".ToInt() + 1);   // 43
    }
}
