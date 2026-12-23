using System;

class Program
{
    static string Run(bool isOpen)
    {
        var result = "";
#if OTHER
        while (result.Length < 4)
#endif
        /*|*/if (isOpen)
        {
            result += "A";
            result += "C";
        }
        else
        {
            result += "B";
            result += "C";
        }

        return result;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "ACAC";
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
