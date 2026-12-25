using System;

class Program
{
    static void Main()
    {
        var number = 1;
        /*|*/number = 2;
        int.TryParse("7", out number);
        Check(number, 7);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
