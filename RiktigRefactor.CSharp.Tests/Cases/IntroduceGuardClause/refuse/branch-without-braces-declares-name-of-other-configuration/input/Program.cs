using System;
using System.Collections.Generic;

class Program
{
    static int number = 100;

    static int Read(string text, bool isClosed)
    {
        /*|*/if (isClosed)
            return -1;
        else
            int.TryParse(text, out var number);
#if OTHER
        return number;
#else
        return 0;
#endif
    }

    static void Main()
    {
#if OTHER
        const string Expected = "100";
#else
        const string Expected = "0";
#endif
        var actual = Read("5", false).ToString();
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
