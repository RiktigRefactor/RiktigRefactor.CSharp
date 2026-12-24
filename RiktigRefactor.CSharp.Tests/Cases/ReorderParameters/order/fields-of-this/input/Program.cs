using System;

class Counter
{
    int _first = 1;
    int _second = 2;

    public string Show() => Pair(_first, this._second);

    public string ShowAndBump() => Pair(_first, Bump());

    int Bump() => _first += _second * 5;

    static string /*|*/Pair(int left, int right) => $"{left} {right}";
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
