using System;

class Program
{
    static int total = 1;

    static int calls;

    static void Add(bool isOpen)
    {
#if OTHER
        total = 5;
#endif
        Program.calls++;
        /*|*/if (isOpen)
        {
            var total = 2;
            Program.total += total;
        }
    }

    static int Run(bool isOpen)
    {
        Add(isOpen);
        return total;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "7";
#else
        const string Expected = "3";
#endif
        var actual = Run(true).ToString();
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
