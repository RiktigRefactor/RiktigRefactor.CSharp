using System;

class Program
{
    static bool IsLarge(int first, int second)
    {
        var extracted = first + second;
        Check(extracted, 3);
        return extracted is 3;
    }

    static void Main() => Check(IsLarge(1, 2), true);

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
