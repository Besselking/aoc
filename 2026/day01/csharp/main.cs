#!/bin/env dotnet

var input = File.ReadAllLines("../test.txt");

Console.Write("Part 1: ");
Console.WriteLine(
    input.CountBy(int.Parse)
        .OrderByDescending(x => x.Value)
        .Take(3)
        .Aggregate(1, (acc, x) => x.Key * acc));

Console.Write("Part 2: ");
Console.WriteLine(
    input.CountBy(int.Parse)
        .OrderBy(x => x.Value)
        .Take(3)
        .Aggregate(1, (acc, x) => x.Key * acc));