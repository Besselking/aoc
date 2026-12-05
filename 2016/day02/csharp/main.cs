#!/bin/env dotnet

ReadOnlySpan<char> input = File.ReadAllText("../input.txt");

int total = 0;
int ribbon = 0;
foreach (Range lineR in input.Split('\n'))
{
    var line = input[lineR];

    var parts = line.Split('x');
    parts.MoveNext();

    int l = int.Parse(line[parts.Current]);
    parts.MoveNext();
    int w = int.Parse(line[parts.Current]);
    parts.MoveNext();
    int h = int.Parse(line[parts.Current]);

    int side1 = l * w;
    int side2 = w * h;
    int side3 = h * l;

    int smallest = int.Min(int.Min(side1, side2), side3);

    int box = side1 + side1 + side2 + side2 + side3 + side3 + smallest;
    total += box;

    int face1 = l + l + w + w;
    int face2 = w + w + h + h;
    int face3 = h + h + l + l;

    int smallestFace = int.Min(int.Min(face1, face2), face3);
    int volume = l * w * h;
    int boxRibbon = smallestFace + volume;

    ribbon += boxRibbon;
}

Console.WriteLine($"Part 1: {total}");
Console.WriteLine($"Part 2: {ribbon}");