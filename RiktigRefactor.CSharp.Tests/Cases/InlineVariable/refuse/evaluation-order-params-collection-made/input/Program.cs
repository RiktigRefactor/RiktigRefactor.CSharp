using System;
using System.Collections;
using System.Collections.Generic;

class Batch : IEnumerable<int>
{
    readonly List<int> _items = new();
    public readonly int Number = Program.NextNumber();
    public void Add(int item) => _items.Add(item);
    public IEnumerator<int> GetEnumerator() => _items.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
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

    static int _number;
    public static int NextNumber() => ++_number;

    static void Send(params Batch items) => Expect("batch 2 holds ticket 1", $"batch {items.Number} holds ticket {string.Join(",", items)}");

    static void Main()
    {
        var /*|*/ticket = NextNumber();
        Send(ticket);
    }
}
