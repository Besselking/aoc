using System;

const string program = "vrvbg";
const string waypoints = "roygbv";

int position = 0;
int distance = 0;
foreach (char c in program)
{
    int index = waypoints.IndexOf(c);
    Console.WriteLine(new { index, position, distance});
    if (position >= index)
    {
        distance += index - position + waypoints.Length;
    }
    else
    {
        distance += index - position;
    }
    position = index;
    Console.WriteLine(new { index, position, distance});
    Console.WriteLine();
}

Console.WriteLine();
Console.WriteLine($"Part1: {distance}");
