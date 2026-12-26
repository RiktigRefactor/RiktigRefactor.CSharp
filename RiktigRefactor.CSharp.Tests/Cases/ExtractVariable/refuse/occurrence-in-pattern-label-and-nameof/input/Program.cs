using System;

class Program
{
    const int Limit = 3;

    static void Main()
    {
        var size = /*[*/Limit/*]*/;
        switch (size)
        {
            case Limit:
                size++;
                break;
        }

        Check(size is Limit, false);
        Check(nameof(Limit), "Limit");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
