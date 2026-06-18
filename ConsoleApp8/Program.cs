using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine(" математический фокус \n");
        Console.WriteLine("выбери режим игры:");
        Console.WriteLine("1 - числа");
        Console.WriteLine("2 - игральные карты");
        Console.Write("введи 1 или 2: ");

        string modeInput = Console.ReadLine()?.Trim() ?? "1";
        string deckType = modeInput == "2" ? "cards" : "numbers";

        var engine = new MentalistEngine(deckType);
        Console.WriteLine($"\n{engine.CurrentPhrase}");

        while (!engine.IsFinished)
        {
            Console.WriteLine($"\nТекущие варианты ({engine.CurrentNumbers.Count} шт):");
            DisplayItems(engine.CurrentNumbers);

            Console.WriteLine($"\nвыбери ровно половину элементов, которые хочешь ОСТАВИТЬ.");
            Console.WriteLine("введи номера через запятую (например: 1,3,5,7):");

            string input = Console.ReadLine() ?? "";

            var chosen = ParseInput(input, engine.CurrentNumbers);
            if (chosen == null || !engine.Eliminate(chosen))
            {
                Console.WriteLine(" неверный ввод. попробуй ещё раз.");
                continue;
            }

            Console.WriteLine($"\n{engine.CurrentPhrase}");
        }

        Console.WriteLine($"\n ура, загаданное {engine.Theme.ToLower()} — {engine.GetFinalResult()}");
        Console.WriteLine("нажми любую клавишу для выхода");
        Console.ReadKey();
    }

    static void DisplayItems(List<string> items)
    {
        for (int i = 0; i < items.Count; i++)
        {
            Console.Write($"{i + 1,2}. {items[i],-8}");
            if ((i + 1) % 4 == 0) Console.WriteLine();
        }
        if (items.Count % 4 != 0) Console.WriteLine();
    }

    static List<string>? ParseInput(string input, List<string> all)
    {
        try
        {
            var indices = input.Split(',')
                               .Select(s => int.Parse(s.Trim()) - 1)
                               .Distinct()
                               .ToList();

            if (indices.Count != all.Count / 2 || indices.Any(idx => idx < 0 || idx >= all.Count))
                return null;

            return indices.Select(i => all[i]).ToList();
        }
        catch
        {
            return null;
        }
    }
}