#!/bin/env dotnet
using System.Runtime.InteropServices;

var input = File.ReadAllText("../input.txt")
    .AsSpan()
    .Trim("[]");

List<Func<int, int>> buttons = [];
foreach (var range in input.Split("] ["))
{
    var label = input[range];
    buttons.Add(label switch
    {
       [char x] =>  Append(x - '0'),
       ['*', char x] =>  Mult(x - '0'),
       ['/', char x] =>  Div(x - '0'),
       [char x, '-', '>', char y] =>  Replace(x, y),
       "oct" =>  Oct,
       "bksp" =>  Bksp,
       _ => throw new InvalidOperationException($"unknown button {label}"),
    });
}

Func<int, int> Append(int num) 
    => (a) =>
    {
        if (a > 999) return a;
        return a * 10 + num;
    };

Func<int, int> Mult(int num) 
    => (a) =>
    {
        if (a * num > 9999) return a; 
        return a * num;
    };
Func<int, int> Div(int num) => (a) => a / num;
Func<int, int> Replace(char from, char to) => (a) => int.Parse(a.ToString().Replace(from, to));
int Oct(int dec)
{
    string oct = Convert.ToString(dec, 8);
    if (oct.Length > 4) return dec;
    return int.Parse(oct);
}

int Bksp(int num) => num / 10;



HashSet<int> numbers = [];

foreach (var first in buttons)
{
    int oneButton = first(0);
    numbers.Add(oneButton);

    foreach (var second in buttons)
    {
        int twoButtons = second(oneButton);
        numbers.Add(twoButtons);

        foreach (var third in buttons)
        {
            numbers.Add(third(twoButtons));
        }
    }
}

int total = numbers.Sum();
Console.WriteLine($"Part 1: {total}");

numbers.Clear();
Queue<int> toProcess = [];
toProcess.Enqueue(0);

while (toProcess.TryDequeue(out int current))
{
    foreach (var button in buttons)
    {
        int result = button(current);
        if (result != current && numbers.Add(result))
        {
            toProcess.Enqueue(result);
        }
    }
}

int total2 = numbers.Sum();
Console.WriteLine($"Part 2: {total2}");