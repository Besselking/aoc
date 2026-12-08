#!/bin/env dotnet
#:include ./Microsoft.Z3.dll

using Microsoft.Z3;

ReadOnlySpan<char> input = File.ReadAllText("../input.txt");

List<(string, Instruction)> instructions = [];

foreach (var lineR in input.Split('\n'))
{
    var line = input[lineR];
    int endOfStart = line.IndexOf(' ');

    var start = line[..endOfStart];

    var instructionPart = line[(endOfStart + 4)..];

    if (instructionPart.StartsWith("at "))
    {
        int commaIndex = instructionPart.IndexOf(',');
        int atX = int.Parse(instructionPart[3..commaIndex]);
        int atY = int.Parse(instructionPart[(commaIndex+1)..]);

        instructions.Add((start.ToString(), new At(atX, atY)));
    }
    else if (instructionPart.Contains("from", StringComparison.Ordinal))
    {
        int firstSpace = instructionPart.IndexOf(' ');
        int commaIndex = instructionPart.IndexOf(',');
        int dX = int.Parse(instructionPart[..commaIndex]);
        int dY = int.Parse(instructionPart[(commaIndex+1)..firstSpace]);

        int lastSpace = instructionPart.LastIndexOf(' ');
        var from = instructionPart[(lastSpace + 1)..];

        instructions.Add((start.ToString(), new From(dX, dY, from.ToString())));
    }
    else if (instructionPart.StartsWith("between"))
    {
        int firstSpace = instructionPart.IndexOf(' ');
        int andIndex = instructionPart.IndexOf(" and ");
        int lastSpace = instructionPart.LastIndexOf(' ');

        var pA = instructionPart[(firstSpace+1)..andIndex];
        var pB = instructionPart[(lastSpace + 1)..];

        instructions.Add((start.ToString(), new Between(pA.ToString(), pB.ToString())));
    }
}


Dictionary<string, Instruction> simpleMap = instructions
    .GroupBy(i => i.Item1)
    .ToDictionary(i => i.Key, i => i.First().Item2);
(int sx, int sy) = Traverse("SHOVEL");
Console.WriteLine($"Part 1: {sx},{sy}");



using Context ctx = new();
var solver = ctx.MkSolver();

Dictionary<string, RealExpr> consts = [];

RealExpr goa(string key)
{
    if (!consts.TryGetValue(key, out var expr))
    {
        expr = ctx.MkRealConst(key);
        consts.Add(key, expr);
    }
    return expr;
}

foreach ((string key, Instruction instruction) in instructions)
{
    switch (instruction.Value)
    {
        case At(int x, int y):
            {
                solver.Add(
                    ctx.MkEq(
                        goa($"{key}x"),
                        ctx.MkReal(x)),
                   ctx.MkEq(
                        goa($"{key}y"),
                        ctx.MkReal(y)));
                break;
            }
        case From(int x, int y, string from):
            {
                solver.Add(
                    ctx.MkEq(
                        goa($"{key}x"),
                        ctx.MkAdd(goa($"{from}x"), ctx.MkReal(x))),
                   ctx.MkEq(
                        goa($"{key}y"),
                        ctx.MkAdd(goa($"{from}y"), ctx.MkReal(y))));
                break;
            }
        case Between(string pointA, string pointB):
            {
                solver.Add(
                    ctx.MkEq(
                        ctx.MkMul(ctx.MkReal(2), goa($"{key}x")),
                        ctx.MkAdd(goa($"{pointA}x"), goa($"{pointB}x"))),
                    ctx.MkEq(
                        ctx.MkMul(ctx.MkReal(2), goa($"{key}y")),
                        ctx.MkAdd(goa($"{pointA}y"), goa($"{pointB}y"))));
                break;
            }
    }
}
if (solver.Check() == Status.SATISFIABLE)
{
    var model = solver.Model;
    var x = model.Evaluate(goa("Xx"));
    var y = model.Evaluate(goa("Xy"));
    Console.WriteLine($"Part 2: {x},{y}");
}

(int x, int y) Traverse(string key, int depth = 0)
{
    var instruction = simpleMap[key];
    Console.Write(new string(' ', depth));
    Console.Write(key);
    Console.Write(": ");
    Console.WriteLine(instruction.Value);
    var resolved = instruction switch
    {
        At(int x, int y) => (x, y),
        From(int dx, int dy, string other) => 
            Traverse(other, depth + 1) is (int oX, int oY) ? (oX + dx, oY + dy) : (dx, dy),
        Between(string pointA, string pointB) =>
            Traverse(pointA, depth + 1) is (int ax, int ay)
            && Traverse(pointB, depth + 1) is (int bx, int by) 
                ? ((ax + bx) / 2, (ay + by) / 2) : (0, 0),
    };
    Console.Write(new string(' ', depth));
    Console.Write(key);
    Console.Write(": ");
    Console.WriteLine(resolved);
    return resolved;
}


readonly union Instruction(At, From, Between);
record At(int X, int Y);
record From(int DX, int DY, string Other);
record Between(string PointA, string PointB);