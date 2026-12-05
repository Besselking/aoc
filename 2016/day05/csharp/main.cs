#!/bin/env dotnet

using System.Buffers;
using System.Text.RegularExpressions;

string[] input = File.ReadAllLines("../input.txt");

SearchValues<char> vowels = SearchValues.Create("aeoui");
SearchValues<string> illegal = SearchValues.Create(["ab", "cd", "pq", "xy"], StringComparison.Ordinal);

int total = 0;
foreach (var word in input)
{
    if (word.Count(vowels.Contains) >= 3
        && DoubleRegex.IsMatch(word)
        && !word.ContainsAny(illegal))
    {
        total++;
    }
}

Console.WriteLine($"Part 1: {total}");


int total2 = 0;
foreach (var word in input)
{
    if (RepeatRegex.IsMatch(word) && BetweenRegex.IsMatch(word))
    {
        total2++;
    }
}

Console.WriteLine($"Part 1: {total2}");

partial class Program
{
    [GeneratedRegex(@"(\w)\1")]
    private static partial Regex DoubleRegex { get; }

    [GeneratedRegex(@"(..).*\1")]
    private static partial Regex RepeatRegex { get; }

    [GeneratedRegex(@"(.).\1")]
    private static partial Regex BetweenRegex { get; }
}