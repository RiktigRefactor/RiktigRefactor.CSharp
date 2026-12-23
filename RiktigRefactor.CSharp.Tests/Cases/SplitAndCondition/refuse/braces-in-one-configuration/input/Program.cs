using System;

class Program
{
    static int size = 5;

    static bool Measure(out int size)
    {
        size = 7;
        return true;
    }

    static int Run(bool isOpen)
    {
        var result = 0;
#if !OTHER
        {
#endif
            /*|*/if (isOpen && Measure(out var size))
            {
                result = size;
            }
#if !OTHER
        }
#endif
        size = 3;
        return result;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "7 5";
#else
        const string Expected = "7 3";
#endif
        var actual = $"{Run(true)} {size}";
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
