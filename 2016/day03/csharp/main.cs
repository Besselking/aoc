ReadOnlySpan<char> input = File.ReadAllText("../input.txt");

HashSet<(int, int)> visited = [(0, 0)];

(int x, int y) = (0, 0);

foreach (char dir in input)
{
    (x, y) = dir switch
    {
        '^' => (x, y+1),
        '>' => (x+1, y),
        'v' => (x, y-1),
        '<' => (x-1, y),
    };

    visited.Add((x, y));
}

Console.WriteLine($"Part 1: {visited.Count}");

visited.Clear();
(x, y) = (0, 0);

for (int i = 0; i < input.Length; i += 2)
{
    char dir = input[i];
    (x, y) = dir switch
    {
        '^' => (x, y+1),
        '>' => (x+1, y),
        'v' => (x, y-1),
        '<' => (x-1, y),
    };

    visited.Add((x, y));
}

(x, y) = (0, 0);

for (int i = 1; i < input.Length; i+=2)
{
    char dir = input[i];
    (x, y) = dir switch
    {
        '^' => (x, y+1),
        '>' => (x+1, y),
        'v' => (x, y-1),
        '<' => (x-1, y),
    };

    visited.Add((x, y));
}

Console.WriteLine($"Part 2: {visited.Count}");