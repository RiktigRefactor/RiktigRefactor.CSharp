using System;

class Program
{
    static void Main()
    {
        var size = int.MaxValue;
        Check(/*[*/size + 1/*]*/, int.MinValue);
        var isTooBig = false;
        try
        {
            checked
            {
                Check(size + 1, 0);
            }
        }
        catch (OverflowException)
        {
            isTooBig = true;
        }

        Check(isTooBig, true);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
