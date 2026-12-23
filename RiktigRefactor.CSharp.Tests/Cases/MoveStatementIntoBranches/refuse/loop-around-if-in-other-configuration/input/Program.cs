using System;

class Program
{
    static string Run(bool isOpen)
    {
        var result = "";
#if OTHER
        for (var count = 0; count < 2; count++)
#endif
        if (isOpen)
        {
            result += "A";
        }
        else
        {
            result += "B";
        }

        /*|*/result += "C";
        return result;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "AAC";
#else
        const string Expected = "AC";
#endif
        var actual = Run(true);
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
