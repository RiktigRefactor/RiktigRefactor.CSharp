using System;

class Program
{
    static string result = "";

    static void Add(bool isOpen)
    {
        /*|*/if (isOpen)
        {
            result += "A";
        }
#if OTHER
        result += "B";
#endif
    }

    static string Run(bool isOpen)
    {
        Add(isOpen);
        return result;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "B";
#else
        const string Expected = "";
#endif
        var actual = Run(false);
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
