using System;
using System.Collections.Generic;
using System.Linq;

// ===================== PyUtils.Range() =====================
// Python range() megfelelője:
//   Range(stop)              -> 0, 1, ..., stop-1
//   Range(start, stop)       -> start, ..., stop-1
//   Range(start, stop, step) -> lépésközzel, negatív step is mehet
public static class PyUtils
{
    public static IEnumerable<int> Range(int stop) => Range(0, stop, 1);

    public static IEnumerable<int> Range(int start, int stop) => Range(start, stop, 1);

    public static IEnumerable<int> Range(int start, int stop, int step)
    {
        if (step == 0)
            throw new ArgumentException("A step nem lehet 0.", nameof(step));

        if (step > 0)
            for (int i = start; i < stop; i += step)
                yield return i;
        else
            for (int i = start; i > stop; i += step)
                yield return i;
    }
}

// ===================== LINQ feladatok =====================
public static class Program
{
    static void Print<T>(int n, IEnumerable<T> list) =>
        Console.WriteLine($"{n,2}. [{string.Join(", ", list)}]");

    public static void Main()
    {
        // 1. ['auto', 'villamos', 'metro'] -> ['AUTO!', 'VILLAMOS!', 'METRO!']
        var t1 = new[] { "auto", "villamos", "metro" }
            .Select(s => s.ToUpper() + "!")
            .ToList();
        Print(1, t1);

        // 2. ['aladar', 'bela', 'cecil'] -> ['Aladar', 'Bela', 'Cecil']
        var t2 = new[] { "aladar", "bela", "cecil" }
            .Select(s => char.ToUpper(s[0]) + s.Substring(1))
            .ToList();
        Print(2, t2);

        // 3. 10 elemű lista csupa 0-val
        var t3 = PyUtils.Range(10).Select(_ => 0).ToList();
        // alternatíva: Enumerable.Repeat(0, 10).ToList();
        Print(3, t3);

        // 4. [1..10] -> [2, 4, ..., 20]
        var t4 = PyUtils.Range(1, 11).Select(x => x * 2).ToList();
        Print(4, t4);

        // 5. ['1', ..., '10'] -> [1, ..., 10]
        var strings = new[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" };
        var t5 = strings.Select(int.Parse).ToList();
        Print(5, t5);

        // 6. "1234567" -> [1, 2, 3, 4, 5, 6, 7]
        var t6 = "1234567".Select(c => c - '0').ToList();
        // alternatíva: .Select(c => int.Parse(c.ToString()))
        Print(6, t6);

        // 7. szavak hossza
        string sentence = "The quick brown fox jumps over the lazy dog";
        var t7 = sentence.Split(' ').Select(w => w.Length).ToList();
        Print(7, t7);

        // 8. szavak kezdőbetűi
        var t8 = "python is an awesome language"
            .Split(' ')
            .Select(w => w[0])
            .ToList();
        Print(8, t8);

        // 9. (szó, szóhossz) tuple-ök
        var t9 = sentence.Split(' ')
            .Select(w => (w, w.Length))
            .ToList();
        Print(9, t9);

        // 10. 10-nél kisebb páros számok
        var t10 = PyUtils.Range(10).Where(x => x % 2 == 0).ToList();
        // alternatíva: PyUtils.Range(0, 10, 2)
        Print(10, t10);

        // 11. 20-nál kisebb számok négyzetei, csak a párosak
        var t11 = PyUtils.Range(20)
            .Select(x => x * x)
            .Where(x => x % 2 == 0)
            .ToList();
        Print(11, t11);

        // 12. 20-nál kisebb számok négyzetei, amik 4-re végződnek
        var t12 = PyUtils.Range(20)
            .Select(x => x * x)
            .Where(x => x % 10 == 4)
            .ToList();
        Print(12, t12);

        // 13. angol ábécé nagybetűi (chr megfelelője: (char)i), majd egy sztringbe
        var letters = PyUtils.Range('A', 'Z' + 1).Select(i => (char)i).ToList();
        string t13 = string.Concat(letters);
        Console.WriteLine($"13. {t13}");

        // 14. whitespace levágása a szavak elejéről/végéről
        var t14 = new[] { " apple ", " banana ", " kiwi" }
            .Select(s => s.Trim())
            .ToList();
        Print(14, t14);

        // 15. [1, 0, 1, 1, 0, 1, 0, 0] -> "10110100"
        var bits = new[] { 1, 0, 1, 1, 0, 1, 0, 0 };
        string t15 = string.Concat(bits.Select(b => b.ToString()));
        Console.WriteLine($"15. {t15}");

        // Range() teszt negatív lépéssel
        Console.WriteLine($"\nRange(10, 0, -2): [{string.Join(", ", PyUtils.Range(10, 0, -2))}]");
    }
}
