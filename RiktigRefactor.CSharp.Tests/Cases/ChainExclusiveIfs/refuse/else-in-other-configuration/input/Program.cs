using System;

class Program
{
    static string Run(int points)
    {
        var result = "";
        /*|*/if (points == 0)
        {
            result += "A";
        }
        if (points == 1)
        {
            result += "B";
        }
#if OTHER
        else
        {
            result += "C";
        }
#endif

        return result;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "ACB";
#else
        const string Expected = "AB";
#endif
        var actual = Run(0) + Run(1);
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
