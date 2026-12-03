using System.Collections.Generic;

class Bag : IEnumerable<int>
{
    readonly List<int> _items = new();

    public void /*|*/Add(int first, int second)
    {
        _items.Add(first + second);
    }

    public IEnumerator<int> GetEnumerator() => _items.GetEnumerator();

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();
}

class Program
{
    static void Main()
    {
        var bag = new Bag { { 1, 2 }, { 3, 4 } };
        var total = 0;
        foreach (var item in bag)
        {
            total += item;
        }

        Check(total, 10);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}
