#!/bin/env dotnet

string input = File.ReadAllText("../input.txt");

int floor = 0;
bool part2Done = false;
for (int i = 0; i < input.Length; i++)
{
    char c = input[i];
    floor += c switch
    {
        '(' => 1,
        ')' => -1,
        _ => throw new NotImplementedException(),
    };
    if (!part2Done && floor == -1)
    {
        Console.WriteLine($"Part 2: {i+1}");
        part2Done = true;
    }
}

Console.WriteLine($"Part 1: {floor}");