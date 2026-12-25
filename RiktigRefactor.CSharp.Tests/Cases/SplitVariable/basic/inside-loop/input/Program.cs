using System;

class Program
{
    static void Main()
    {
        var total = 0;
        for (var round = 0; round < 3; round++)
        {
            var number = round;
            total += number;
            /*|*/number = round * 10;
            total += number;
        }

        Check(total, 33);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
