using System;

class Program
{
    static void Main()
    {
        var number = 0;
        while (number < 3)
        {
            /*|*/number = number + 1;
            if (number > 9)
            {
                break;
            }
        }

        Check(number, 3);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
