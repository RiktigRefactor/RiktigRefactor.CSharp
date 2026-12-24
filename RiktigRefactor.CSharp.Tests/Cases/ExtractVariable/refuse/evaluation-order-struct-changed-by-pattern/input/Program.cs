using System;

struct Reader
{
    int _position;
    public int Position => _position;
    public int Next => ++_position;
}

static class Program
{
    static void Expect(string expected, string actual)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected}, but got {actual}.");
        }
    }

    static void Show(Reader reader, bool hasMore) => Expect("reader copied at position 0, has more: True", $"reader copied at position {reader.Position}, has more: {hasMore}");

    static void Main()
    {
        var reader = new Reader();
        Show(reader, /*[*/reader is { Next: < 3 }/*]*/);
    }
}
