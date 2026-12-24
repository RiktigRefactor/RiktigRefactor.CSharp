using System;

interface ICounter { int Next(); int Count { get; } }

struct Counter : ICounter
{
    int _count;
    public int Next() => ++_count;
    public int Count => _count;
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

    static void Show<T>(T counter, int ticket) where T : ICounter
        => Expect("ticket 1, counter was copied at 1", $"ticket {ticket}, counter was copied at {counter.Count}");

    static void Take<T>(T counter) where T : ICounter
    {
        var /*|*/ticket = counter.Next();
        Show(counter, ticket);
    }

    static void Main() => Take(new Counter());
}
