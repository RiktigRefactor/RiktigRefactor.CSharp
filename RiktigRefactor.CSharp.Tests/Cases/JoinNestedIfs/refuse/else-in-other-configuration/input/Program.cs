using System;

class Program
{
    static string Run(bool isOpen, bool isLast)
    {
        var result = "";
        /*|*/if (isOpen)
        {
            if (isLast)
            {
                result += "A";
            }
        }
#if OTHER
        else
        {
            result += "B";
        }
#endif

        return result;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "A";
#else
        const string Expected = "A";
#endif
        var actual = Run(true, true) + Run(true, false);
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
