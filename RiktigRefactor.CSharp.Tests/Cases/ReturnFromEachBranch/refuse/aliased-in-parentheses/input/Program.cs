using System;

class Program
{
    static unsafe int Run(bool isFirst, int** kept)
    {
        int number;
        *kept = &(number);
        if (isFirst)
        {
            number = 1;
        }
        else
        {
            number = 2;
        }
        return /*|*/number;
    }

    static unsafe void Main()
    {
        int* kept;
        Check(Run(true, &kept).ToString(), "1");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}
