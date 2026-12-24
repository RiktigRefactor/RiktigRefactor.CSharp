using System;

class Program
{
    struct Numbers
    {
        int _last;

        public int Current => this._last;

        public static Numbers Create() => default;

        public Numbers GetEnumerator() => this;

        public bool MoveNext() => ++this._last < 3;
    }

    static void Main()
    {
        var total = 0;
        foreach (var number in /*[*/Numbers.Create()/*]*/)
        {
            total += number;
        }

        if (total != 3)
        {
            throw new Exception("Expected 1 + 2.");
        }
    }
}
