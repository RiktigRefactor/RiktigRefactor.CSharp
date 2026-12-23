using System;

class Program
{
    static string result = "";

    static int calls;

    static void Add(bool isOpen)
    {
#if OTHER
        result += "B";
#endif
        Program.calls++;
        /*|*/if (isOpen)
        {
#if OTHER
            result += "C";
#endif
            result += "A";
        }
    }

    static string Run(bool isOpen)
    {
        Add(isOpen);
        return result;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "BCA";
#else
        const string Expected = "A";
#endif
        var actual = Run(true);
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
