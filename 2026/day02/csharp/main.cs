using System;
using System.Linq;

const string input = "roygbv";
const string waypoints = "roygbv";

int CalcDistance(string program)
{
    int position = 0;
    int distance = 0;
    foreach (char c in program)
    {
        int index = waypoints.IndexOf(c);
        // Console.WriteLine(new { index, position, distance});
        if (position >= index)
        {
            distance += index - position + waypoints.Length;
        }
        else
        {
            distance += index - position;
        }
        position = index;
        // Console.WriteLine(new { index, position, distance});
        // Console.WriteLine();
    }
    return distance;
}

Console.WriteLine();
Console.WriteLine($"Part1: {CalcDistance(input)}");

string OptimizeProgram(string program)
{
    const string optimal = "rvbgyo"; 
    return String.Concat(program.OrderBy(optimal.IndexOf));
}


Console.WriteLine();
Console.WriteLine($"Part2: {CalcDistance(OptimizeProgram(input))}");
