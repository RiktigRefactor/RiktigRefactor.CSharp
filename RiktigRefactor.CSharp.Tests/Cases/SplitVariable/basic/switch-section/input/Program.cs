using System;

class Program
{
    static void Main()
    {
        var number = 1;
        switch (number)
        {
            case 1:
                /*|*/number = 2;
                Check(number, 2);
                number = 3;
                break;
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
