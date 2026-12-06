#!/bin/env dotnet

using Microsoft.VisualBasic;

ReadOnlySpan<char> input = File.ReadAllText("../input.txt");

List<(int, int)> connections = [];
foreach (var lineR in input.Split('\n'))
{
    var line = input[lineR];
    
    var sepIndex = line.IndexOf('-');
    var left = int.Parse(line[..sepIndex]);

    var connectionsPart = line[(sepIndex+1)..];
    foreach (var connectionRange in connectionsPart.Split(','))
    {
        var connection = int.Parse(connectionsPart[connectionRange]);
        connections.Add((left, connection));
    }
}

ILookup<int, int> nodes = connections
    .Concat(connections.Select(tup => (tup.Item2, tup.Item1)))
    .ToLookup(tup => tup.Item1, tup => tup.Item2);

var N = nodes.Count;
var size = Math.Sqrt(N);

Console.WriteLine(new {size});

var firstCorner = nodes.Last(connections => connections.Count() == 2);

IGrouping<int, int>? last = null;
var current = firstCorner;
Console.WriteLine(new {iteratons = size/2});
for (int i = 1; i < size/2; i++)
{
    // Console.WriteLine(current.Key);
    
    var dir = last == null ? current : current.Except(last);

    var newNodeId = dir
        .Select(node => nodes[node])
        .Aggregate((node, agg) => node.Intersect(agg))
        .Single(node => node != current.Key);

    var newNode = nodes.Single(node => node.Key == newNodeId);

    // Console.WriteLine($"{current.Key} -> {newNode.Key}");
    last = current;
    current = newNode;
}
Console.WriteLine($"Part 1: {current.Key}");

Dictionary<int, (int x, int y)>[] positions = new Dictionary<int, (int x, int y)>[41];
positions[0] = [];
var currentId = firstCorner.Key;
positions[0].Add(currentId, (0, 0));
while (positions[0].Count < size)
{
    var nextNode = nodes[currentId]
        .Last(node => !positions[0].ContainsKey(node) && nodes[node].Count() <= 3);

    var (x, y) = positions[0][currentId];
    positions[0].Add(nextNode, (x + 1, y));
    currentId = nextNode;
}

// Console.WriteLine(new {currentId, pos = positions[0][currentId], positions[0].Count});

for (int i = 1; i < positions.Length; i++)
{
    positions[i] = [];
    foreach (var pos in positions[i-1])
    {
        var down = nodes[pos.Key].Single(node => !positions[0].ContainsKey(node));
        positions[i].Add(down, (pos.Value.x, pos.Value.y+1));
    }
    foreach (var pos in positions[i])
    {
        positions[0][pos.Key] = pos.Value;
    }
    // Console.WriteLine(positions[i].Count);
}

// Console.WriteLine(new {positions[0].Count});

(int x, int y) node1 = positions[0][1];
(int x, int y) node2 = positions[0][2];
(int x, int y) node3 = positions[0][3];

Console.WriteLine(node1);
Console.WriteLine(node2);
Console.WriteLine(node3);

Console.WriteLine(positions[0][2026]);

