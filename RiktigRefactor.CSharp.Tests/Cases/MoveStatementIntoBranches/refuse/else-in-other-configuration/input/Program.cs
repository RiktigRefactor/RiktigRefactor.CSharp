using System;

class Program
{
    static string Run(bool isOpen, bool isLast)
    {
        var result = "";
        if (isOpen)
        {
            result += "A";
        }
        else
        {
            result += "B";
        }

        /*|*/if (isLast)
        {
            result += "C";
        }
#if OTHER
        else
        {
            result += "D";
        }
#endif

        return result;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "AD";
#else
        const string Expected = "A";
#endif
        var actual = Run(true, false);
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
