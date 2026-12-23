using System;

class Program
{
    static string Run(bool isOpen, bool isLast)
    {
        var result = "";
#if OTHER
        result += "B";
#endif
        if (isOpen)
        {
            if (isLast)
            {
                result += "A";
            }
        }
#if OTHER
        if (isOpen)
        {
            result += "C";
        }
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
        const string Expected = "BAC";
#else
        const string Expected = "A";
#endif
        var actual = Run(true, true);
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
