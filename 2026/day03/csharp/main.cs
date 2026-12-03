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

int rotatedSquareCount = 0;

foreach ((int y, int x) in trees)
{
    foreach ((int yc, int xc) in trees)
    {
        if (y >= yc || x >= xc) continue;
        
        int dy = yc - y;
        int dx = xc - x;

        bool bottomCorner = trees.Contains((yc + dx, xc - dy));
        bool leftCorner = trees.Contains((y + dx, x - dy));
        if (bottomCorner && leftCorner)
        {
            rotatedSquareCount++;
        }
    }
}

Console.WriteLine($"Part 2: {rotatedSquareCount + squareCount}");
