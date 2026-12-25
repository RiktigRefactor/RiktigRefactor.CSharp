using System;

class Program
{
    static void Main()
    {
        var number = () =>
        {
            /*|*/if (false)
            {
                return 1L;
            }

            return 1;
        };

        Check(number().GetType(), typeof(long));
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
