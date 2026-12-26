using System;
using System.Collections.Generic;

class Program
{
    static int total = 100;

    static int Run(int kind, bool isOpen)
    {
        switch (kind)
        {
            case 1:
                /*|*/if (isOpen)
                {
                    int total = 1;
                    Console.WriteLine(total);
                }

                break;
            case 2:
#if OTHER
                total = 5;
#endif
                break;
        }

        return total;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "5";
#else
        const string Expected = "100";
#endif
        var actual = Run(2, true).ToString();
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}
