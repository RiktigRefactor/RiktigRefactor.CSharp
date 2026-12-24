using System;

class Counter
{
    int _first = 1;
    int _second = 2;

    public string Show() => Pair(this._second, _first);

    public string ShowAndBump() => Pair(left: _first, right: Bump());

    int Bump() => _first += _second * 5;

    static string Pair(int right, int left) => $"{left} {right}";
}

class Program
{
    static void Main()
    {
        Check(new Counter().Show(), "1 2");
        Check(new Counter().ShowAndBump(), "1 11");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
