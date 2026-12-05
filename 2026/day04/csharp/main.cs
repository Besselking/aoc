#!/bin/env dotnet
var input = File.ReadLines("../input.txt");

bool GoodPattern(ReadOnlySpan<char> barcode, ReadOnlySpan<char> pattern)
{
    Span<char> test = stackalloc char[pattern.Length];
    pattern.CopyTo(test);

    for (int i = 0; i < barcode.Length; i++)
    {
        ref char current = ref test[i % test.Length];
        if (current == '?')
        {
            current = barcode[i];
        }
        if (ColorEquals(barcode[i], current))
        {
            continue;
        }
        return false;
    }
    return true;
}

bool ColorEquals(char left, char right)
{
    return left == '?' || right == '?' || left == right;
}

int MinInstructions(ReadOnlySpan<char> barcode)
{
    if (barcode.Length == 1)
    {
        return 1;
    }

    if (barcode[0] == '?')
    {
        return MinInstructions(barcode[1..]);
    }

    for (int i = 1; i < barcode.Length; i++)
    {
        if (GoodPattern(barcode, barcode[..i]))
        {
            return i;
        }
    }

    return barcode.Length;
}

int total = 0;
foreach (var barcode in input)
{
    total += MinInstructions(barcode);
}
Console.WriteLine($"Part 1: {total}");

int part2 = MinInstructions(string.Concat(input));
Console.WriteLine($"Part 2: {part2}");
