using System;

class Program
{
    static int calls;

    static int Call() => calls = calls + 10;

    static void Main()
    {
        var size = Call();
        var extracted = size * 2;
        Check(extracted, 20);
        Call();
        for (var index = 0; index < 2; index++)
        {
            Call();
            Check(extracted, 20);
        }
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
