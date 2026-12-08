string seed = "abcde";
int start = 60;
int length = 8;
int target = start+length;

List<char> buffer = seed.ToCharArray().ToList();
for (int i = 0; ; i++)
{
    var copy = buffer.Slice(i, i+1);
    copy.Reverse();
    buffer.AddRange(copy);
    if (buffer.Count >= target)
    {
        Console.WriteLine(String.Concat(buffer.Slice(start-1, length)));
        break;
    }
}
