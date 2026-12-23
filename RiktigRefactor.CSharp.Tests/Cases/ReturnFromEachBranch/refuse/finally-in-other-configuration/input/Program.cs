using System;

class Program
{
    static int last;

    static int Pick(bool isOpen)
    {
        int result = 0;
#if OTHER
        try
        {
#endif
        if (isOpen)
        {
            result = 1;
        }
        else
        {
            result = 2;
        }
        return /*|*/result;
#if OTHER
        }
        finally
        {
            last = result;
        }
#endif
    }

    static void Main()
    {
#if OTHER
        const string Expected = "1 1";
#else
        const string Expected = "1 0";
#endif
        var actual = $"{Pick(true)} {last}";
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
