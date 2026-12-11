Regex instructionR = new Regex(@"acc = (-?\w+) ([+-]) (-?\w+)( if acc ([<>]) (-?\d+))?");

long acc = 2026;
foreach (var line in input.Split('\n'))
{
    var match = instructionR.Match(line);
    var groups = match.Groups;
    var left = groups[1].ValueSpan.SequenceEqual("acc") 
        ? acc 
        : long.Parse(groups[1].ValueSpan);
    Func<long, long, long> operation = groups[2].ValueSpan switch {
        "+" => (a, b) => a + b,
        "-" => (a, b) => a - b,
    };

    var right = groups[3].ValueSpan.SequenceEqual("acc")
        ? acc
        : long.Parse(groups[3].ValueSpan);

    var condition = groups[4];
    if (condition.Success)
    {
        bool holds = groups[5].ValueSpan switch
        {
            "<" => acc < long.Parse(groups[6].ValueSpan),
            ">" => acc > long.Parse(groups[6].ValueSpan),
        };
        if (holds)
        {
            acc = operation(left, right);
        }
    }
    else
    {
        acc = operation(left, right);
    }
}

Console.WriteLine(acc);
