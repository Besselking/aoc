#!/bin/env dotnet

using System.Security.Cryptography;
using System.Text;

string input = File.ReadAllText("../input.txt");
byte[] inputBytes = Encoding.ASCII.GetBytes(input);

bool part1Found = false;
for (int i = 0; ; i++)
{
    byte[] seed = Encoding.ASCII.GetBytes(i.ToString());
    var hashBytes = MD5.HashData([.. inputBytes, .. seed]);
    var hash = Convert.ToHexString(hashBytes);

    if (!part1Found && hash.StartsWith("00000"))
    {
        Console.WriteLine($"Part 1: {i}");
        part1Found = true;
    }
    else if (hash.StartsWith("000000"))
    {
        Console.WriteLine($"Part 2: {i}");
        break;
    }
}