// MentalistEngine.cs
using System;
using System.Collections.Generic;
using System.Linq;

public abstract class Deck
{
    public abstract List<string> GetInitialItems();
    public abstract string GetThemeName();
    public abstract string GetItemDisplay(string item);
}

public class NumberDeck : Deck
{
    private readonly int _size;
    public NumberDeck(int n = 32) => _size = n;

    public override List<string> GetInitialItems()
        => Enumerable.Range(1, _size).Select(i => i.ToString()).ToList();

    public override string GetThemeName() => "Число";
    public override string GetItemDisplay(string item) => item;
}

public class CardDeck : Deck
{
    public override List<string> GetInitialItems()
    {
        var suits = new[] { "♥", "♦", "♣", "♠" };
        var ranks = new[] { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
        var cards = new List<string>();
        foreach (var s in suits)
            foreach (var r in ranks)
                cards.Add(r + s);
        return cards.Take(32).ToList();
    }

    public override string GetThemeName() => "Карта";
    public override string GetItemDisplay(string item) => item;
}

public class FactoryDeck
{
    public static Deck CreateDeck(string type)
    {
        return type.ToLower() == "cards" ? new CardDeck() : new NumberDeck();
    }
}

public class MentalistEngine
{
    private readonly Deck _deck;
    private List<string> _currentNumbers;
    private string _secretItem;
    private readonly Random _random = new Random();

    public List<string> CurrentNumbers => new List<string>(_currentNumbers);
    public string CurrentPhrase { get; private set; } = "";
    public string Theme => _deck.GetThemeName();

    public MentalistEngine(string deckType = "numbers")
    {
        _deck = FactoryDeck.CreateDeck(deckType);
        Reset();
    }

    public void Reset()
    {
        _currentNumbers = _deck.GetInitialItems();
        _secretItem = _currentNumbers[_random.Next(_currentNumbers.Count)];
        CurrentPhrase = $"Я загадал одну {Theme.ToLower()}. Начнём фокус!";
    }

    public bool Eliminate(List<string> chosenToKeep)
    {
        if (chosenToKeep.Count != _currentNumbers.Count / 2)
            return false;

        bool secretSurvives = chosenToKeep.Contains(_secretItem);

        if (secretSurvives)
        {
            CurrentPhrase = "Хорошо! Убираем остальные варианты.";
            _currentNumbers = chosenToKeep.ToList();
        }
        else
        {
            CurrentPhrase = "Отлично! Убираем выбранные тобой.";
            _currentNumbers = _currentNumbers.Except(chosenToKeep).ToList();
        }

        return true;
    }

    public bool IsFinished => _currentNumbers.Count == 1;
    public string GetFinalResult() => _currentNumbers.FirstOrDefault() ?? "Ошибка";
}