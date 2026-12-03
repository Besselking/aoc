using System.Collections.Frozen;

FrozenSet<(int y, int x)> trees;
int size;
{
    List<(int, int)> builder = [];
    var input = File.ReadAllText("../input.txt");
    int y = 0;
    int x = 0;
    foreach (char c in input)
    {
        if (c == '#')
        {
            builder.Add((y, x));
        }
        else if (c == '\n')
        {
            x = 0;
            y++;
            continue;
        }
        x++;
    }
    size = y + 1;
    trees = FrozenSet.Create(builder.ToArray());
}

Console.WriteLine($"Size = {size}");

int squareCount = 0;
foreach ((int y, int x) in trees)
{
    for (int d = 1; x + d < size && y + d < size; d++)
    {
        bool topRight = trees.Contains((y, d + x)) ;
        bool bottomRight = trees.Contains((d + y, d + x));
        bool bottomLeft = trees.Contains((d + y, x));
        if (topRight && bottomRight && bottomLeft)
        {
            squareCount++;
        }
    }
}
Console.WriteLine($"Part 1: {squareCount}");